using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public class VoucherCountHandle : AVoucherHandle
    {
        private List<my_vouchers> vouchersExist;
        private int LIMIT = 2;
        public VoucherCountHandle(List<my_vouchers> vouchersExist)
        {
            this.vouchersExist = vouchersExist;
        }

        public override async Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent)
        {
            int count = vouchersExist.Count();
            if(count < 2)
            {
                return await base.handleNext(voucher, onCartCurrent);
            }
            return new HandleResults
            {
                success = false,
                messages = "Số lượng voucher đạt tới giới hạn",
                discountAmount = onCartCurrent
            };
        }
    }
}