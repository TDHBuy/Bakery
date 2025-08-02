using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Repositories
{
	public class ToppingRepository : IToppingRepository
	{
		private readonly cakeshopEntities _context;

		public ToppingRepository(cakeshopEntities context)
		{
			_context = context;
		}

		public IEnumerable<Topping> GetAll()
		{
			return _context.Toppings.ToList();
		}
	}


}