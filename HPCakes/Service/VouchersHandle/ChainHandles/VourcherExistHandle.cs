    using HPCakes.Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Web;

    namespace HPCakes.Service.VourchersHandle.ChainHandles
    {
        public class VourcherExistHandle : AVoucherHandle
        {
            public override async Task<HandleResults> handle(my_vouchers voucher,double onCartCurrent)
            {
                if (voucher == null || voucher.is_active != true)
                {
                    return new HandleResults
                    {
                        success = false,
                        messages = "Không tồn tại voucher",
                        discountAmount = onCartCurrent
                    };
                }
                return await base.handleNext(voucher, onCartCurrent);
            }
        }
    }