using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HPCakes.Models;

namespace HPCakes.pattern
{
    public interface IObserver
    {
        void Update(order order);
    }
}
