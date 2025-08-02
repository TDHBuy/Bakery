using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public interface IVoucherHandle
    {
        IVoucherHandle setNext(IVoucherHandle handle);
        Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent);
    }
}
