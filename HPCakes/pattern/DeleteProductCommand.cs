using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HPCakes.Models;

namespace HPCakes.pattern
{
    public class DeleteProductCommand : ICommand
    {
        private readonly cakeshopEntities _db;
        private int _productId;
        private product _deletedProduct;

        public DeleteProductCommand(cakeshopEntities db, int productId)
        {
            _db = db;
            _productId = productId;
        }

        public void Execute()
        {
            using (var dbContext = new cakeshopEntities()) // Luôn dùng DbContext mới
            {
                var product = dbContext.products.Find(_productId);
                if (product == null)
                    throw new Exception("Sản phẩm không tồn tại.");

                _deletedProduct = new product
                {
                    id = product.id,
                    name = product.name,
                    price = product.price,
                    img = product.img,
                    description = product.description,
                    meta = product.meta,
                    size = product.size,
                    hide = product.hide,
                    order = product.order,
                    categoryid = product.categoryid
                };

                dbContext.products.Remove(product);
                dbContext.SaveChanges();
            }
        }


        public void Undo()
        {
            if (_deletedProduct == null)
                throw new Exception("Không có sản phẩm để khôi phục.");

            using (var dbContext = new cakeshopEntities()) // Tạo mới DbContext
            {
                dbContext.products.Add(_deletedProduct);
                dbContext.SaveChanges();
                _productId = _deletedProduct.id;
            }
        }


        public void Redo()
        {
            Execute(); // Thực hiện lại thao tác xóa sản phẩm
        }
    }


}
