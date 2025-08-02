using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HPCakes.Help;
using HPCakes.Models;
using System.Web;

namespace HPCakes.pattern
{
    public class UpdateProductCommand : ICommand
    {
        private readonly cakeshopEntities _db;
        private product _newProduct;
        private product _oldProduct;

        public UpdateProductCommand(cakeshopEntities db, product newProduct)
        {
            _db = db;
            _newProduct = newProduct;
        }

        public void Execute()
        {
            using (var dbContext = new cakeshopEntities()) 
            {
                var temp = dbContext.products.Find(_newProduct.id);
                if (temp == null)
                    throw new Exception("Sản phẩm không tồn tại.");

                // Lưu trạng thái cũ để có thể Undo
                _oldProduct = new product
                {
                    id = temp.id,
                    name = temp.name,
                    price = temp.price,
                    img = temp.img,
                    description = temp.description,
                    meta = temp.meta,
                    size = temp.size,
                    hide = temp.hide,
                    order = temp.order
                };

                // Cập nhật thông tin mới
                temp.name = _newProduct.name;
                temp.price = _newProduct.price;
                temp.description = _newProduct.description;
                temp.meta = Functions.ConvertToUnSign(_newProduct.meta);
                temp.size = _newProduct.size;
                temp.hide = _newProduct.hide;
                temp.order = _newProduct.order;

                dbContext.Entry(temp).State = EntityState.Modified;
                dbContext.SaveChanges();
            }
        }


        public void Undo()
        {
            if (_oldProduct == null)
                throw new Exception("Không có dữ liệu để hoàn tác.");

            using (var dbContext = new cakeshopEntities()) // Tạo DbContext mới
            {
                var temp = dbContext.products.Find(_oldProduct.id);
                if (temp != null)
                {
                    // Khôi phục dữ liệu cũ
                    temp.name = _oldProduct.name;
                    temp.price = _oldProduct.price;
                    temp.description = _oldProduct.description;
                    temp.meta = _oldProduct.meta;
                    temp.size = _oldProduct.size;
                    temp.hide = _oldProduct.hide;
                    temp.order = _oldProduct.order;
                    temp.img = _oldProduct.img;

                    dbContext.Entry(temp).State = EntityState.Modified;
                    dbContext.SaveChanges();
                    _newProduct.id = _oldProduct.id;
                }
                else
                {
                    throw new Exception("Sản phẩm không tồn tại trong hệ thống.");
                }
            }
        }


        public void Redo()
        {
            Execute(); // Thực hiện lại thao tác cập nhật sản phẩm
        }
    }


}
