using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HPCakes.Help;
using HPCakes.Models;
using System.Web;

namespace HPCakes.pattern
{
    public class CreateProductCommand : ICommand
    {
        private readonly cakeshopEntities _db;
        private readonly product _product;
        private readonly HttpPostedFileBase _img;
        private readonly HttpServerUtilityBase _server;
        private int _savedProductId;

        public CreateProductCommand(cakeshopEntities db, product product, HttpPostedFileBase img, HttpServerUtilityBase server)
        {
            _db = db;
            _product = product;
            _img = img;
            _server = server;
        }

        public void Execute()
        {
            using (var dbContext = new cakeshopEntities()) // Tạo DbContext mới để tránh lỗi disposed
            {
                // Xử lý ảnh sản phẩm
                var filename = "logo.png"; // Giá trị mặc định
                if (_img != null)
                {
                    filename = DateTime.Now.ToString("dd-MM-yy-hh-mm-ss-") + _img.FileName;
                    var path = Path.Combine(_server.MapPath("~/Content/upload/img/product"), filename);
                    _img.SaveAs(path);
                }
                _product.img = filename;

                // Gán các giá trị mặc định khác
                _product.datebegin = DateTime.Now;
                _product.meta = Functions.ConvertToUnSign(_product.meta);
                _product.order = 1;

                // Lưu vào database
                dbContext.products.Add(_product);
                dbContext.SaveChanges();

                // Lưu ID sản phẩm để Undo
                _savedProductId = _product.id;
            }
        }


        public void Undo()
        {
            using (var dbContext = new cakeshopEntities()) // Dùng DbContext mới để tránh lỗi disposed
            {
                var product = dbContext.products.Find(_savedProductId);
                if (product != null)
                {
                    dbContext.products.Remove(product);
                    dbContext.SaveChanges();
                }
            }
        }


        public void Redo()
        {
            Execute(); // Thực hiện lại thêm sản phẩm
        }

        //private int getMaxOrder(long? categoryId)
        //{
        //    if (categoryId == null) return 1;
        //    return _db.products.Where(x => x.categoryid == categoryId).Count();
        //}
    }

}
