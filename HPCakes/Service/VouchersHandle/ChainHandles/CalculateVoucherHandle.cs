using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public class CalculateVoucherHandle : AVoucherHandle
    {
        private List<my_vouchers> vouchersExist = new List<my_vouchers>();
        public CalculateVoucherHandle(List<my_vouchers> vouchesExist)
        {
            this.vouchersExist = new List<my_vouchers>(vouchesExist);
        }

        public override async Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent)
        {
            //var tempVouchersList = new List<my_vouchers>(vouchersExist);
            //tempVouchersList.Add(voucher);
            //List<my_vouchers> percentageVouchers = tempVouchersList.FindAll(v => v.voucher_type == "PERCENTAGE");
            //List<my_vouchers> freeShipVouchers = tempVouchersList.FindAll(v => v.voucher_type == "FREE_SHIPPING");
            //percentageVouchers.ForEach(v => onCartCurrent *= (1 - Decimal.ToDouble(v.discount_value) / 100));
            //freeShipVouchers.ForEach(v => onCartCurrent -= Decimal.ToDouble(v.discount_value));
            if (voucher.voucher_type == "PERCENTAGE")
                onCartCurrent *= (1 - Decimal.ToDouble(voucher.discount_value) / 100);
            else if (voucher.voucher_type == "FREE_SHIPPING")
                onCartCurrent -= Decimal.ToDouble(voucher.discount_value);
            return await base.handleNext(voucher, onCartCurrent);
        }
    }
}