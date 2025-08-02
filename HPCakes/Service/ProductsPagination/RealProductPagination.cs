using HPCakes.Models;
using HPCakes.Repositories;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace HPCakes.Service.ProductsPagination
{
    public class RealProductPagination : IProductService
    {
        private readonly DbContext _context;
        public RealProductPagination(DbContext context)
        {
            _context = context;
        }

        public IPagedList<product> GetProducts(int pageNumber, int pageSize)
        {
            //Query to database, sorted by id, dont load all.
            //Get products from start=(pageNumber - 1)*pageSize to end=start+pageSize.
            //var products = _context.Set<product>().OrderBy(p => p.id).ToPagedList(pageNumber, pageSize);
            var products = _context.Set<product>()
                .Where(p => p.hide == true)
                .OrderBy(p => p.order)
                .ToList();

            // Chuyển đổi thành PagedList
            return products.ToPagedList(pageNumber, pageSize);
        }
    }
}