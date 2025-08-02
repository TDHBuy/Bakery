using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Decorators
{
	public abstract class ProductDecorator : IProductDecorator
	{
		protected readonly IProductDecorator _product;

		protected ProductDecorator(IProductDecorator product)
		{
			_product = product;
		}

		public virtual string GetName() => _product.GetName();
		public virtual double GetPrice() => _product.GetPrice();
		public virtual string GetDescription() => _product.GetDescription();
	}

}