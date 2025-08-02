using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using HPCakes.Decorators;
using HPCakes.Models;
using HPCakes.Service.PaymentProcessing;
using HPCakes.Service.PaymentProcessing.Strategies;
using HPCakes.Service.VourchersHandle.ChainHandles;
using HPCakes.Service.VourchersHandle.VoucherList;
using HPCakes.Service.VourchersHandle;
using Microsoft.Ajax.Utilities;
using static HPCakes.Controllers.CartController;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;

namespace HPCakes.Controllers
{
    public class CartController : Controller
    {
        cakeshopEntities _db = new cakeshopEntities();

		// GET: Cart
		public ActionResult Index()
		{
			var sessionId = Session.SessionID;

			// Xóa các bills cũ
			var bills = _db.bills.Where(b => b.session_id == sessionId).ToList();
			if (bills != null)
			{
				_db.bills.RemoveRange(bills);
				_db.SaveChanges();
			}

			// Truy cập cart từ session
			var cartItems = Session["CartItems"] as List<CartItem> ?? new List<CartItem>();

			// Gửi topping để render tên topping (dùng ViewBag)
			ViewBag.AllToppings = _db.Toppings.ToList();

			return View(cartItems);
		}


		[HttpPost]
        public ActionResult CheckOut(List<CartItem> cartItems)
        {
            if (cartItems == null || !cartItems.Any())
            {
                return Json(new { success = false, message = "Giỏ hàng trống." });
            }

            var sessionId = Session.SessionID;
			List<CartItem> sessionCartItems = Session["CartItems"] as List<CartItem>;


			if (sessionCartItems == null || !sessionCartItems.Any())
            {
                return Json(new { success = false, message = "Giỏ hàng trong session trống." });
            }

			foreach (var item in cartItems)
			{
				var sessionProduct = sessionCartItems.FirstOrDefault(p => p.ProductId == item.ProductId);
				if (sessionProduct != null)
				{
					bill newCart = new bill
					{
						session_id = sessionId,
						product_id = sessionProduct.ProductId,
						name = sessionProduct.DisplayName,
						price = sessionProduct.UnitPrice,
						quantity = item.Quantity,
						voucher = item.Voucher,
						subtotal = item.Subtotal,
						total = item.Total
					};
					_db.bills.Add(newCart);
				}
			}


			_db.SaveChanges();

            return Json(new { success = true, message = "Thanh toán thành công." });
        }

        [HttpPost]
        public async Task<ActionResult> CheckVoucherChain(string voucher_code, double onCartAmount)
        {
            try
            {
                var voucherUsing = _db.my_vouchers.FirstOrDefault(v => v.code == voucher_code);
                double onCartCurrent = onCartAmount;
                List<my_vouchers> voucherList = VouchersListSingleton.instance.VouchersList;
                IVoucherService voucherService = new VoucherService(_db, onCartCurrent, voucherList);
                HandleResults voucherResult = await voucherService.ApplyVoucher(voucherUsing);
                if (voucherResult.success)
                    VouchersListSingleton.instance.AddVoucher(voucherUsing, onCartCurrent - voucherResult.discountAmount);
                System.Diagnostics.Debug.WriteLine($"On cartCurrent: {onCartCurrent}, DiscountAmount: {voucherResult.discountAmount}");
                return Json(new
                {
                    status = voucherResult.success,
                    message = voucherResult.messages,
                    onCartAmount = voucherResult.discountAmount
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    status = false,
                    message = "Xảy ra lỗi: " + e.Message
                });
            }
        }

        public ActionResult Bill()
        {
            var sessionId = Session.SessionID;
            var v = from t in _db.bills
                    where t.session_id == sessionId
                    select t;
            return PartialView(v.ToList());
        }

		[HttpPost]
		public ActionResult AddToCart(int productId, List<long> selectedToppings, int quantity)
		{
			var product = _db.products.Find(productId);
			if (product == null)
				return Json(new { success = false, message = "Sản phẩm không tồn tại." });

			IProductDecorator decorated = new BaseProduct(product);

			var toppingNames = new List<string>();
			double toppingTotal = 0;

			if (selectedToppings != null)
			{
				var toppings = _db.Toppings.Where(t => selectedToppings.Contains(t.Id)).ToList();
				foreach (var topping in toppings)
				{
					decorated = new ToppingDecorator(decorated, topping);
					toppingNames.Add(topping.Name);
					toppingTotal += topping.Price ?? 0;
				}
			}

			// Tạo item cho cart
			var cartItem = new CartItem
			{
				ProductId = product.id,
				Quantity = quantity,
				SelectedToppingIds = selectedToppings,
				DisplayName = decorated.GetName(), // Gồm tên + topping
				UnitPrice = decorated.GetPrice(),
				ImagePath = product.img,
				Subtotal = (int)(decorated.GetPrice() * quantity),
				Total = (int)(decorated.GetPrice() * quantity)
			};

			// Lưu vào session
			List<CartItem> cart = Session["CartItems"] as List<CartItem> ?? new List<CartItem>();
			cart.Add(cartItem);
			Session["CartItems"] = cart;

			return Json(new { success = true, message = "Đã thêm vào giỏ hàng." });
		}




		private product GetProductFromDatabase(int productId)
        {
            // Khởi tạo đối tượng DbContext (hoặc bất kỳ cơ chế nào để kết nối đến cơ sở dữ liệu)
            using (var dbContext = new cakeshopEntities())
            {
                // Thực hiện truy vấn để lấy thông tin sản phẩm từ cơ sở dữ liệu
                var product = dbContext.products.FirstOrDefault(p => p.id == productId);

                // Kiểm tra xem sản phẩm có tồn tại không
                if (product != null)
                {
                    // Trả về sản phẩm nếu tồn tại
                    return product;
                }
                else
                {
                    // Nếu sản phẩm không tồn tại, bạn có thể trả về một giá trị mặc định hoặc xử lý theo cách khác
                    return null;
                }
            }
        }

		[HttpPost]
		public ActionResult RemoveFromCart(int productId)
		{
			CartSingleton.Instance.RemoveFromCart(productId);
			return Json(new { success = true, message = "Đã xóa khỏi giỏ hàng." });
		}


		[HttpPost]
        public ActionResult CheckVoucher(string voucher)
        {
            // Kiểm tra xem voucher có tồn tại trong cơ sở dữ liệu không
            var existingVoucher = _db.vouchers.FirstOrDefault(v => v.name == voucher);

            if (existingVoucher != null)
            {
                // Trả về giá trị của voucher nếu voucher hợp lệ
                return Json(new { success = true, voucherValue = existingVoucher.value });
            }

            // Trả về kết quả nếu voucher không hợp lệ
            return Json(new { success = false });
        }
        public ActionResult GetVouchersList()
        {
            try
            {
                // Lấy danh sách voucher và discount amount từ singleton
                List<my_vouchers> voucherList = VouchersListSingleton.instance.VouchersList;
                List<double> discountList = VouchersListSingleton.instance.DiscountList;
                // Tạo danh sách đối tượng kết hợp
                var combinedList = new List<object>();

                for (int i = 0; i < voucherList.Count; i++)
                {
                    var voucherItem = voucherList[i];
                    var discount = i < discountList.Count ? discountList[i] : 0;

                    // Tạo đối tượng mới chứa đối tượng voucher gốc và discountAmount
                    var voucherData = new
                    {
                        voucher = voucherItem,  // Giữ nguyên đối tượng voucher
                        disCountAmount = discount  // Thêm giá trị giảm giá thực tế
                    };

                    combinedList.Add(voucherData);
                }

                var jsonSettings = new JsonSerializerSettings
                {
                    ContractResolver = new DefaultContractResolver(), // Giữ nguyên tên thuộc tính
                    DateFormatString = "yyyy-MM-dd HH:mm:ss", // Đảm bảo định dạng ngày tháng nhất quán
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore // Xử lý tham chiếu vòng lặp nếu có
                };

                return Content(JsonConvert.SerializeObject(combinedList, jsonSettings), "application/json");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception in GetVouchersList: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return Json(new { error = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult RemoveVoucher(string voucherCode)
        {
            try
            {
                VouchersListSingleton.instance.RemoveVoucher(voucherCode);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        [HttpPost]
        public ActionResult ClearVouchers()
        {
            try
            {
                VouchersListSingleton.instance.ClearVouchers();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }
        // Action để lấy Session ID
        public ActionResult SessionInfo()
        {
            var sessionId = Session.SessionID;
            return Content($"Session ID: {sessionId}");
        }

        public class CartItem
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public int Voucher { get; set; }
            public int Subtotal { get; set; }
            public int Total { get; set; }

			public List<long> SelectedToppingIds { get; set; } // ⭐ NEW
			public string DisplayName { get; set; } // Tên sản phẩm + topping
			public double UnitPrice { get; set; } // Giá sau khi decorate
			public string ImagePath { get; set; }
		}

        //     public ActionResult Orders(string Name, string Phone, string Address, int Total)
        //     {
        //         var sessionId = Session.SessionID;

        //         order newOrders = new order
        //         {
        //             customerName = Name,
        //             totalAmount = Total,
        //             address = Address,
        //         };
        //         _db.orders.Add(newOrders);

        //         _db.SaveChanges();

        //         var orders_id = _db.orders.OrderByDescending(o => o.id).FirstOrDefault().id;

        //         var bills = _db.bills.Where(b => b.session_id == sessionId).ToList();
        //         if (bills == null || !bills.Any())
        //         {
        //             return Json(new { success = false, message = "Không có hóa đơn nào cho session này." }, JsonRequestBehavior.AllowGet);
        //         }

        //         foreach (var b in bills)
        //         {
        //             orders_detail newOrders_detail = new orders_detail
        //             {
        //                 order_id = orders_id,
        //                 product_id = b.product_id,
        //                 quantity = b.quantity,
        //                 price = b.price
        //             };
        //             _db.orders_detail.Add(newOrders_detail);
        //         }

        //         _db.SaveChanges();

        //         List<product> cartItems = Session["CartItems"] as List<product>;
        //         if(cartItems != null) {
        //             cartItems = null;
        //         }

        //// Cập nhật lại giỏ hàng trong Session
        //CartSingleton.Instance.ClearCart();


        //return Json(new { success = true, message = "Thanh toán thành công." });
        //     }
        [HttpPost]
        public async Task<JsonResult> Orders(string Name, string Phone, string Address, int Total,string TypePayment)
        {
            PaymentContext context = new PaymentContext();
            var details = new PaymentDetails
            {
                doo = DateTime.Now,
                Name = Name,
                Phone = Phone,
                Address = Address,
                Total = Total,
                SessionId = Session.SessionID,
                Status = PaymentStatus.PROCESSING,
            };
            if (TypePayment.Equals("direct"))
            {
                context.setPayment(new DirectPaymentStrategy());
            }
            else
            {
                context.setPayment(new OnlinePaymentStrategy());
            }
            var result = await context.payment(details);
            if (result.success)
            {
                CartSingleton.Instance.ClearCart();
                Session["CartItems"] = null;
            }
            return Json(result);
        }

        [HttpGet]
        public ActionResult QrPayment(string total, string name, string phone)
        {
            ViewBag.Total = total;
            ViewBag.CustomerName = name;
            ViewBag.Phone = phone;
            return View();
        }
    }
}