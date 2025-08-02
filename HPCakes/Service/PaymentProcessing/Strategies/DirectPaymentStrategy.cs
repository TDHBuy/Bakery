using HPCakes.Models;
using HPCakes.pattern;
using HPCakes.Service.PaymentProcessing.Interfaces;
using HPCakes.Service.VourchersHandle.VoucherList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace HPCakes.Service.PaymentProcessing.Strategies
{
    public class DirectPaymentStrategy : IPaymentStrategy
    {
        private readonly cakeshopEntities _db = new cakeshopEntities();
        public async Task<PaymentResult> payment(PaymentDetails details)
        {
            using (var transaction = _db.Database.BeginTransaction())
            {
                try
                {
                    order newOrders = new order
                    {
                        oderDate = details.doo,
                        customerName = details.Name,
                        totalAmount = details.Total,
                        address = details.Address,
                        payment = "Offline",
                        orderStatus = details.Status.ToString(),
                    };
                    _db.orders.Add(newOrders);
                    await _db.SaveChangesAsync();

                    //Observer
                    var subject = new OrderSubject(newOrders);
                    subject.Attach(new AdminNotificationObserver());
                    subject.Notify();

                    var orders_id = _db.orders.OrderByDescending(o => o.id).FirstOrDefault().id;
                    var bills = _db.bills.Where(b => b.session_id == details.SessionId).ToList();
                    foreach (var b in bills)
                    {
                        orders_detail newOrders_detail = new orders_detail
                        {
                            order_id = orders_id,
                            product_id = b.product_id,
                            quantity = b.quantity,
                            price = b.price
                        };
                        _db.orders_detail.Add(newOrders_detail);
                    }
                    List<my_vouchers> voucherUsing = VouchersListSingleton.instance.VouchersList;
                    foreach(var v in voucherUsing)
                    {
                        var voucher_id = _db.my_vouchers.Where(mv => mv.id == v.id).FirstOrDefault().id;
                        my_voucher_usages voucherUsages = new my_voucher_usages
                        {
                            voucher_id = voucher_id,
                            order_id = orders_id,
                            used_at = DateTime.Now,
                            discount_amount = 0
                        };
                        _db.my_voucher_usages.Add(voucherUsages);
                    }

                    await _db.SaveChangesAsync();
                    transaction.Commit();
                    return new PaymentResult
                    {
                        success = true,
                        message = "Đặt hàng thành công",
                    };
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return new PaymentResult
                    {
                        success = false,
                        message = "Xử lý đơn hàng không thành công: " + ex.Message
                    };
                }
            }

        }
    }
}