using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public class FreeShippingVoucherHandle : AVoucherHandle
    {
        public override async Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent)
        {
            if (voucher.voucher_type == "FREE_SHIPPING")
                onCartCurrent = onCartCurrent - Decimal.ToDouble(voucher.discount_value);
            return await base.handleNext(voucher, onCartCurrent);
        }
    }
}