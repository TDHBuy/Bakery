using HPCakes.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public abstract class AVoucherHandle : IVoucherHandle
    {
        private IVoucherHandle _nextHandle;
        protected double onCartDiscount = 0;
        public IVoucherHandle setNext(IVoucherHandle handle)
        {
            _nextHandle = handle;
            return _nextHandle;
        }
        public abstract Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent);
        public virtual async Task<HandleResults> handleNext(my_vouchers voucher, double onCartCurrent)
        {
            onCartDiscount = onCartCurrent;
            if (_nextHandle != null)
            {
                return await _nextHandle.handle(voucher, onCartDiscount);
            }
            return new HandleResults
            {
                success = true,
                messages = "Áp dụng voucher thành công",
                discountAmount = onCartDiscount
            };
        }

        //protected virtual double calCulateDiscountAmount(my_vouchers voucher,double onCartCurrent)
        //{
        //    double discountAmount = 0;
        //    if(onCartCurrent > 0)
        //    {
        //        if (voucher.voucher_type == "PERCENTAGE")
        //        {
        //            discountAmount = discountAmount + onCartCurrent * Decimal.ToDouble(voucher.discount_value) / 100;
        //        }
        //        if (voucher.voucher_type=="FREE_SHIPPING")
        //        {
        //            discountAmount = discountAmount + Decimal.ToDouble(voucher.discount_value);
        //        }
        //    }
        //    return discountAmount;
        //}
    }
}