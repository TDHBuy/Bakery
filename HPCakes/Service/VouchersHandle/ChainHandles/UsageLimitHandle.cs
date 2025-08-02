using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public class UsageLimitHandle : AVoucherHandle
    {
        private readonly DbContext _dbContext;
        public UsageLimitHandle(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public override async Task<HandleResults> handle(my_vouchers voucher, double onCartCurrent)
        {
            if (voucher.total_usage_limit.HasValue && voucher.total_usage_limit.Value > 0)
            {
                int totalUsage = await _dbContext.Set<my_voucher_usages>().CountAsync(
                    v => v.voucher_id == voucher.id);
                if(totalUsage >= voucher.total_usage_limit.Value)
                {
                    return new HandleResults
                    {
                        success = false,
                        messages = "Voucher đã hết lượt sử dụng",
                        discountAmount = onCartCurrent
                    };
                }
            }
            return await base.handleNext(voucher, onCartCurrent);
        }
    }
}