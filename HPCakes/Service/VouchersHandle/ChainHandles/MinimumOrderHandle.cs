using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public class MinimumOrderHandle : AVoucherHandle
    {
        public override async Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent)
        {
            if (onCartCurrent < Decimal.ToDouble(voucher.minimum_order_value ?? 0))
            {
                return new HandleResults
                {
                    success = false,
                    messages = $"Giá trị đơn hàng chưa đạt mức tối thiểu {voucher.minimum_order_value:C} để sử dụng voucher",
                    discountAmount = onCartCurrent
                };
            }
            return await base.handleNext(voucher, onCartCurrent);
        }
    }
}