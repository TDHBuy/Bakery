using HPCakes.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Service.ProductsPagination
{
    public class ProxyProductPagination : IProductService
    {
        private readonly RealProductPagination _real;
        //Create cache (load data from cache)
        private Dictionary<int, IPagedList<product>> _cache;

        public ProxyProductPagination(RealProductPagination real)
        {
            _real = real;
        }

        public IPagedList<product> GetProducts(int pageNumber, int pageSize)
        {
            if (_cache == null)
            {
                System.Diagnostics.Debug.WriteLine("Initializing cache...");
                _cache = new Dictionary<int, IPagedList<product>>();
            }
            if (_cache.ContainsKey(pageNumber))
            {
                System.Diagnostics.Debug.WriteLine($"Loading page {pageNumber} from cache ...");
                return _cache[pageNumber];
            }
            System.Diagnostics.Debug.WriteLine($"Loading page {pageNumber} from db ...");
            //Get data from database
            var products = _real.GetProducts(pageNumber, pageSize);
            //Save data to cache
            _cache[pageNumber] = products;
            return products;
        }
    }
}