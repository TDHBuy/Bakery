using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Decorators
{
	public class ToppingDecorator : ProductDecorator
	{
		private readonly Topping _topping;

		public ToppingDecorator(IProductDecorator product, Topping topping) : base(product)
		{
			_topping = topping;
		}

		public override string GetName() => _product.GetName() + $" + {_topping.Name}";
		public override double GetPrice() => _product.GetPrice() + (_topping.Price ?? 0);
	}
}