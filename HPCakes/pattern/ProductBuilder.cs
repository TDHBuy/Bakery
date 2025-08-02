using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.pattern
{
	public class ProductBuilder
	{
		private readonly product _product;

		public ProductBuilder()
		{
			_product = new product
			{
				SelectedToppings = new List<long>()
			};
		}

		public ProductBuilder WithBasicInfo(string name, double? price, string size)
		{
			_product.name = name;
			_product.price = price;
			_product.size = size;
			return this;
		}

		public ProductBuilder WithCategory(int categoryId)
		{
			_product.categoryid = categoryId;
			return this;
		}

		public ProductBuilder WithDescription(string description, string meta)
		{
			_product.description = description;
			_product.meta = meta;
			return this;
		}

		public ProductBuilder WithImage(string imagePath)
		{
			_product.img = imagePath;
			return this;
		}

		public ProductBuilder WithHide(bool hide)
		{
			_product.hide = hide;
			return this;
		}

		public ProductBuilder WithOrder(int order)
		{
			_product.order = order;
			return this;
		}

		public ProductBuilder WithSelectedToppings(List<long> selectedToppings)
		{
			_product.SelectedToppings = selectedToppings ?? new List<long>();
			return this;
		}

		public product Build()
		{
			return _product;
		}
	}
}