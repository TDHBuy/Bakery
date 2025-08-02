using HPCakes.Service.PaymentProcessing.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.PaymentProcessing.Strategies
{
    public class OnlinePaymentStrategy : IPaymentStrategy
    {
        public async Task<PaymentResult> payment(PaymentDetails details)
        {
            return new PaymentResult
            {
                success = true,
                redirectUrl = $"/thanh-toan/online?total={details.Total}&name={details.Name}&phone={details.Phone}",
            };
        }
    }
}