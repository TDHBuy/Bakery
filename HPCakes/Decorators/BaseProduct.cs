using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Decorators
{
	public class BaseProduct : IProductDecorator
	{
		private readonly product _product;

		public BaseProduct(product product)
		{
			_product = product;
		}

		public string GetName() => _product.name;
		public double GetPrice() => _product.price ?? 0;
		public string GetDescription() => _product.description;
	}
}