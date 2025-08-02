using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Service
{
	public class PaymentResult
	{
        public bool success { get; set; }
        public string message { get; set; }
        public string redirectUrl { get; set; }
    }
}