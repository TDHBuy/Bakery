using HPCakes.Service.PaymentProcessing.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.PaymentProcessing
{
	public class PaymentContext
	{
		private IPaymentStrategy _iPayment;
        public void setPayment(IPaymentStrategy iPayment) => _iPayment = iPayment;

		public async Task<PaymentResult> payment(PaymentDetails details)
		{
			return await _iPayment.payment(details);
		}
    }
}