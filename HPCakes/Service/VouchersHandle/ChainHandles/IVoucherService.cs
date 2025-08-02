using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public interface IVoucherService
    {
        Task<HandleResults> ApplyVoucher(my_vouchers voucherUsing);
    }

}
