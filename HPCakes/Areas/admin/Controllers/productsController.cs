using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HPCakes.Models;
using HPCakes.Help;
using HPCakes.pattern;
using HPCakes.Repositories;

namespace HPCakes.Areas.admin.Controllers
{
    public class productsController : Controller
    {
		private readonly IToppingRepository _toppingRepository;
		private readonly cakeshopEntities db = new cakeshopEntities();


		// Constructor Injection
		public productsController(cakeshopEntities _db, IToppingRepository toppingRepository)
		{
			_db = db ?? throw new ArgumentNullException(nameof(db));
			_toppingRepository = toppingRepository ?? throw new ArgumentNullException(nameof(toppingRepository));
		}

		// GET: admin/products
		public ActionResult Index(long? id = null)
        {
            loadCategory(id);
            ViewBag.SelectedCategory = id;
            return View();
        }

        private void loadCategory(long? selectedId = null)
        {
            ViewBag.Category = new SelectList(db.categories.Where(x => x.hide == true)
                .OrderBy(x => x.order), "id", "name", selectedId);
        }

        public ActionResult getProduct(long? id)
        {
            var products = id == null
                ? db.products.OrderBy(x => x.order).ToList()
                : db.products.Where(x => x.categoryid == id).OrderBy(x => x.order).ToList();
            return PartialView(products);
        }

		// GET: admin/products/Create
		//     public ActionResult Create()
		//     {
		//         loadCategory();
		//LoadToppings(); // Load danh sách topping

		////var product = new product(); // Khởi tạo product để tránh null
		////product.SelectedToppings = new List<long>(); // Đảm bảo danh sách không bị null
		//var product = new product
		//{
		//	SelectedToppings = new List<long>()
		//};

		//// Truyền danh sách topping xuống ViewBag để hiển thị
		//ViewBag.ToppingsData = _toppingRepository.GetAll()
		//	.Select(t => new SelectListItem
		//	{
		//		Value = t.Id.ToString(),
		//		Text = t.Name
		//	}).ToList();

		//return View(product);
		//     }

		public ActionResult Create()
		{
			loadCategory();
			LoadToppings(); // Load danh sách topping

			// Gán danh sách toppings vào ViewBag.ToppingsData
			ViewBag.ToppingsData = _toppingRepository.GetAll().Select(t => new SelectListItem
			{
				Value = t.Id.ToString(),
				Text = t.Name
			}).ToList();

			//var product = new product(); // Khởi tạo product để tránh null
			var product = new ProductBuilder().Build();
			product.SelectedToppings = new List<long>(); // Đảm bảo danh sách không bị null

			return View(product);
		}


		// POST: admin/products/Create
		[HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create([Bind(Include = "id,categoryid,name,price,img,description,meta,size,hide,order,datebegin,SelectedToppings")] product product, HttpPostedFileBase img)

		{
            try
            {
                if (ModelState.IsValid)
                {
					var builder = new ProductBuilder()
						.WithBasicInfo(product.name, product.price, product.size)
						.WithCategory(product.categoryid)
						.WithDescription(product.description, product.meta)
						.WithSelectedToppings(product.SelectedToppings)
						.WithHide(product.hide ?? false)
						.WithOrder(product.order ?? 0);

					if (img != null)
					{
						// upload ảnh và lấy đường dẫn
						var imagePath = UploadImage(img);
						builder.WithImage(imagePath);
					}

					var finalProduct = builder.Build();

					var command = new CreateProductCommand(db, product, img, Server);
                    command.Execute();

					// Lưu topping đã chọn vào bảng ProductTopping
					if (finalProduct.SelectedToppings != null && finalProduct.SelectedToppings.Any())
					{
						foreach (var toppingId in finalProduct.SelectedToppings)
						{
							db.ProductToppings.Add(new ProductTopping
							{
								ProductId = finalProduct.id,
								ToppingId = toppingId
							});
						}
						db.SaveChanges();
					}


					// Lưu Command vào Stack để hỗ trợ Undo/Redo
					PushToUndoStack(command);

                    return RedirectToAction("Index", new { id = product.categoryid });
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            loadCategory();
			//LoadToppings(product.SelectedToppings);
			LoadToppingsAndData(product.SelectedToppings);

			return View(product);
        }

        // GET: admin/products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

			//var product = db.products.Find(id);
			var product = db.products.Include(p => p.ProductToppings).FirstOrDefault(p => p.id == id);
			if (product == null)
                return HttpNotFound();

			product.SelectedToppings = product.ProductToppings?.Select(pt => pt.ToppingId).ToList() ?? new List<long>();
			loadCategory(product.categoryid);
			//LoadToppings(product.SelectedToppings);
			LoadToppingsAndData(product.SelectedToppings);
			return View(product);
        }

		// POST: admin/products/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		[ValidateInput(false)]
		public ActionResult Edit([Bind(Include = "id,categoryid,name,price,img,description,meta,size,hide,order,datebegin,SelectedToppings")] product product, HttpPostedFileBase img)
		{
			try
			{
				if (ModelState.IsValid)
				{
					var command = new UpdateProductCommand(db, product);
					command.Execute();

					// Xóa topping cũ
					var existingToppings = db.ProductToppings.Where(pt => pt.ProductId == product.id).ToList();
					if (existingToppings.Any())
					{
						db.ProductToppings.RemoveRange(existingToppings);
						db.SaveChanges();
					}

					// Thêm topping mới
					if (product.SelectedToppings != null && product.SelectedToppings.Any())
					{
						foreach (var toppingId in product.SelectedToppings)
						{
							db.ProductToppings.Add(new ProductTopping
							{
								ProductId = product.id,
								ToppingId = toppingId
							});
						}
						db.SaveChanges();
					}

					PushToUndoStack(command);
					return RedirectToAction("Index", new { id = product.categoryid });
				}
			}
			catch (Exception ex)
			{
				ModelState.AddModelError("", ex.Message);
			}

			loadCategory(product.categoryid);
			LoadToppingsAndData(product.SelectedToppings); // ✅ Load lại khi ModelState lỗi

			return View(product);
		}


		// GET: admin/products/Delete/5
		public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var product = db.products.Find(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: admin/products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var product = db.products.Find(id);
                var command = new DeleteProductCommand(db, id);
                command.Execute();
                PushToUndoStack(command);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return RedirectToAction("Index");
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            product product = db.products.Find(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // UNDO & REDO MULTIPLE ACTIONS
        [HttpPost]
        public ActionResult Undo()
        {
            var undoStack = Session["undoStack"] as Stack<ICommand> ?? new Stack<ICommand>();
            var redoStack = Session["redoStack"] as Stack<ICommand> ?? new Stack<ICommand>();

            if (undoStack.Count > 0)
            {
                var command = undoStack.Pop();
                command.Undo();
                redoStack.Push(command);
                Session["undoStack"] = undoStack;
                Session["redoStack"] = redoStack;
                return new HttpStatusCodeResult(200);
            }
            return new HttpStatusCodeResult(400, "Không có hành động nào để undo.");
        }

        [HttpPost]
        public ActionResult Redo()
        {
            var undoStack = Session["undoStack"] as Stack<ICommand> ?? new Stack<ICommand>();
            var redoStack = Session["redoStack"] as Stack<ICommand> ?? new Stack<ICommand>();

            if (redoStack.Count > 0)
            {
                var command = redoStack.Pop();
                command.Redo();
                undoStack.Push(command);
                Session["undoStack"] = undoStack;
                Session["redoStack"] = redoStack;
                return new HttpStatusCodeResult(200);
            }
            return new HttpStatusCodeResult(400, "Không có hành động nào để redo.");
        }

        private void PushToUndoStack(ICommand command)
        {
            var undoStack = Session["undoStack"] as Stack<ICommand>;
            var redoStack = new Stack<ICommand>(); // Reset redoStack

            if (undoStack == null)
            {
                undoStack = new Stack<ICommand>();
                Session["undoStack"] = undoStack;
            }

            undoStack.Push(command);
            Session["undoStack"] = undoStack;
            Session["redoStack"] = redoStack;  // Reset redoStack
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
		private void LoadToppings(List<long> selectedIds = null)
		{
			var toppings = _toppingRepository.GetAll().ToList();

			if (toppings == null || !toppings.Any())
			{
				ViewBag.Toppings = new MultiSelectList(new List<Topping>(), "Id", "Name", selectedIds);
			}
			else
			{
				ViewBag.Toppings = new MultiSelectList(toppings, "Id", "Name", selectedIds);
			}
		}

		private void LoadToppingsAndData(List<long> selectedIds = null)
		{
			var toppings = _toppingRepository.GetAll().ToList();

			ViewBag.Toppings = new MultiSelectList(toppings, "Id", "Name", selectedIds);
			ViewBag.ToppingsData = toppings.Select(t => new SelectListItem
			{
				Value = t.Id.ToString(),
				Text = t.Name
			}).ToList();
		}

		private string UploadImage(HttpPostedFileBase img)
		{
			if (img == null || img.ContentLength == 0)
				return null;

			// Tạo tên file mới để tránh trùng
			var fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(img.FileName);

			// Đường dẫn lưu file (trong thư mục ~/Content/Images/Product)
			var path = Server.MapPath("~/Assets/Admin/img/product");

			// Đảm bảo folder tồn tại
			if (!System.IO.Directory.Exists(path))
			{
				System.IO.Directory.CreateDirectory(path);
			}

			// Lưu file vào server
			var fullPath = System.IO.Path.Combine(path, fileName);
			img.SaveAs(fullPath);

			// Trả về relative path để lưu DB
			return "/Assets/Admin/img/product/" + fileName;
		}


	}
}
