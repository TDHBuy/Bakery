using System;
using HPCakes.Models;

namespace HPCakes.pattern
{
    public class AdminNotificationObserver : IObserver
    {
        public void Update(order order)
        {
            if (order.orderStatus == "Pending" || order.orderStatus == "PROCESSING")
            {
                NotificationService.PushNotification($"Đơn hàng mới từ {order.customerName} - {order.totalAmount:#,##0}đ");
                System.Diagnostics.Debug.WriteLine("Push Notification: Đơn hàng mới từ " + order.customerName);
            }
            else if (order.orderStatus == "Confirmed")
            {
                NotificationService.PushNotification($"Đơn hàng #{order.id} đã được xác nhận.");
            }
        }


    }
}