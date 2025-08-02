using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Service.PaymentProcessing
{
	public class PaymentDetails
	{
		public string Name { get; set; }
		public string Phone { get; set; }
        public string Address { get; set; }
        public int Total { get; set; }
        public string SessionId { get; set; }

        public DateTime doo { get; set; }

        public PaymentStatus Status { get; set; }
    }
}