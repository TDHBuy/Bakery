using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Decorators
{
	public interface IProductDecorator
	{
		string GetName();
		double GetPrice();
		string GetDescription();
	}

}