using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HPCakes.pattern
{
    public interface ICommand
    {
        void Execute(); 
        void Undo();    
        void Redo();    
    }
}
