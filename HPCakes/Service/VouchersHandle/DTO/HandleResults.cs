using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Service.VourchersHandle
{
	public class HandleResults
	{
		public bool success { get; set; }
		public string messages { get; set; }
		public double discountAmount { get; set; }
	}
}