using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HPCakes.Repositories
{
	public interface IToppingRepository
	{
		IEnumerable<Topping> GetAll();
	}


}
