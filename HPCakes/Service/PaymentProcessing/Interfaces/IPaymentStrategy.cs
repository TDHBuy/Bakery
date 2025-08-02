using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HPCakes.Service.PaymentProcessing.Interfaces
{
    public interface IPaymentStrategy
    {
        Task<PaymentResult> payment(PaymentDetails details);
    }
}
