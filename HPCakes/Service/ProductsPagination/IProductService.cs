using HPCakes.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HPCakes.Service.ProductsPagination
{
    public interface IProductService
    {
        IPagedList<product> GetProducts(int pageNumber, int pageSize);
    }
}
