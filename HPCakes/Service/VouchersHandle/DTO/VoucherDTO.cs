using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Service.VourchersHandle.DTO
{
	public class VoucherDTO
	{
        public long Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string VoucherType { get; set; }
        public decimal DiscountValue { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MinimumOrderValue { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public int? TotalUsageLimit { get; set; }
        public int UserUsageLimit { get; set; }
        public bool IsActive { get; set; }
        public bool IsCombinable { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}