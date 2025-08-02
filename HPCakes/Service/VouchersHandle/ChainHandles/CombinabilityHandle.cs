using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public class CombinabilityHandle : AVoucherHandle
    {
        private List<my_vouchers> vouchersExist;
        public CombinabilityHandle(List<my_vouchers> vouchersExist)
        {
            this.vouchersExist = vouchersExist;
        }

        public override async Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent)
        {
            int items = vouchersExist.Count;
            if(items > 0)
            {
                if (vouchersExist[0].is_combinable != true)
                {
                    return new HandleResults
                    {
                        success = false,
                        messages = "Voucher đã áp dụng không thể kết hợp với voucher khác",
                        discountAmount = onCartCurrent
                    };
                }
                if (voucher.is_combinable != true)
                {
                    return new HandleResults
                    {
                        success = false,
                        messages = "Voucher này không thể áp dụng chung với voucher khác",
                        discountAmount = onCartCurrent
                    };
                }
                if (vouchersExist.Any(v=>v.voucher_type == voucher.voucher_type))
                {
                    return new HandleResults
                    {
                        success = false,
                        messages = "Loại vorcher này đã được sử dụng",
                        discountAmount = onCartCurrent
                    };
                }
            }
            return await base.handleNext(voucher, onCartCurrent);
        }
    }
}