using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public class VoucherDateHandle : AVoucherHandle
    {
        public override async Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent)
        {
            var now = DateTime.Now;
            if(now < voucher.start_date)
            {
                return new HandleResults
                {
                    success = false,
                    messages = "Voucher chưa bắt đầu",
                    discountAmount = onCartCurrent
                };
            }
            if(now > voucher.end_date)
            {
                return new HandleResults
                {
                    success = false,
                    messages = "Vourcher đã hết hạn",
                    discountAmount = onCartCurrent
                };
            }
            return await base.handleNext(voucher, onCartCurrent);
        }
    }
}