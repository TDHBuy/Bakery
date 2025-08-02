using HPCakes.Models;
using System;
using System.Collections.Generic;

namespace HPCakes.pattern
{
    public class OrderSubject : ISubject
    {
        private readonly List<IObserver> observers = new List<IObserver>();
        private readonly order _order;

        public OrderSubject(order order)
        {
            _order = order;
        }

        public void Attach(IObserver observer)
        {
            observers.Add(observer);
            System.Diagnostics.Debug.WriteLine($"Observer attached. Total observers: {observers.Count}");
        }

        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
            System.Diagnostics.Debug.WriteLine($"Observer detached. Total observers: {observers.Count}");
        }

        public void Notify()
        {
            System.Diagnostics.Debug.WriteLine($"Notifying {observers.Count} observers for order {_order.id} - Customer: {_order.customerName}");

            foreach (var observer in observers)
            {
                try
                {
                    observer.Update(_order);
                    System.Diagnostics.Debug.WriteLine($"Observer updated successfully for order {_order.id}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Observer update failed: {ex.Message}");
                }
            }
        }
    }

}