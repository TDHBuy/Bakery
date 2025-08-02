using System;
using System.Collections.Generic;
using System.Web;
using HPCakes.Models;

namespace HPCakes.pattern
{
    public static class NotificationService
    {
        private static List<string> _notifications
        {
            get
            {
                if (HttpContext.Current.Session["Notifications"] == null)
                {
                    HttpContext.Current.Session["Notifications"] = new List<string>();
                }
                return (List<string>)HttpContext.Current.Session["Notifications"];
            }
            set
            {
                HttpContext.Current.Session["Notifications"] = value;
            }
        }

        public static void PushNotification(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var fullMessage = message.Contains("||") ? message : $"{message}||{timestamp}";

            var list = _notifications;
            list.Add(fullMessage);
            _notifications = list;

            Console.WriteLine("Thông báo mới: " + fullMessage);
        }



        public static List<string> GetNotifications()
        {
            return _notifications;
        }
    }
}
