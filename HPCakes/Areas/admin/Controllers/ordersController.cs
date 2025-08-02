using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HPCakes.Models;
using HPCakes.pattern;

namespace HPCakes.Areas.admin.Controllers
{
    public class ordersController : Controller
    {
        private cakeshopEntities db = new cakeshopEntities();

        // GET: admin/orders
        public ActionResult Index()
        {
            return View(db.orders.ToList());
        }

        // GET: admin/orders/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            order order = db.orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // GET: admin/orders/Create
        // GET: admin/orders/Create
        public ActionResult Create()
        {
            var newOrder = new order(); 
            return View(newOrder);      
        }


        // POST: admin/orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create([Bind(Include = "id,oderDate,customerName,productName,address,totalAmount,payment,lastUpdateDate,orderStatus")] order order)
        {
            if (ModelState.IsValid)
            {
                order.oderDate = DateTime.Now;
                order.orderStatus = "PROCESSING"; 
                db.orders.Add(order);
                db.SaveChanges();

                HttpContext.Session["Notifications"] = null;
                var subject = new OrderSubject(order);
                subject.Attach(new AdminNotificationObserver());
                subject.Notify();
                TempData["Notification"] = $"Đã thêm đơn hàng mới: {order.customerName}";
                return RedirectToAction("Index");
            }

            return View(order);
        }

        // GET: admin/orders/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            order order = db.orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // POST: admin/orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit([Bind(Include = "id,oderDate,customerName,productName,address,totalAmount,payment,lastUpdateDate,orderStatus")] order order)
        {
            if (ModelState.IsValid)
            {
                db.Entry(order).State = EntityState.Modified;
                db.SaveChanges();

                
                var subject = new OrderSubject(order);
                subject.Attach(new AdminNotificationObserver());
                subject.Notify();
                TempData["Notification"] = $"Đã chỉnh sửa đơn hàng: {order.customerName}";
                return RedirectToAction("Index");
            }
            return View(order);
        }


        // GET: admin/orders/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            order order = db.orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // POST: admin/orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            order order = db.orders.Find(id);
            db.orders.Remove(order);
            db.SaveChanges();

            var subject = new OrderSubject(order);
            subject.Attach(new AdminNotificationObserver());
            subject.Notify();

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
