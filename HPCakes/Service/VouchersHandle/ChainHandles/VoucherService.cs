using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.Service.VourchersHandle.ChainHandles
{
    public class VoucherService : IVoucherService
    {
       
        private readonly DbContext _dbContext;
        protected double onCartCurrent;
        private List<my_vouchers> vouchersList;
        public VoucherService(DbContext dbContext,
                                double onCartCurrent,
                                List<my_vouchers> vouchersList)
        {
            _dbContext = dbContext;
            this.onCartCurrent = onCartCurrent;
            this.vouchersList = vouchersList;
        }

        public async Task<HandleResults> ApplyVoucher(my_vouchers voucherUsing)
        {
            IVoucherHandle voucherCount = new VoucherCountHandle(vouchersList);
            IVoucherHandle voucherExists = new VourcherExistHandle();
            IVoucherHandle voucherDate = new VoucherDateHandle();
            IVoucherHandle minimumOrder = new MinimumOrderHandle();
            IVoucherHandle usageLimitHandle = new UsageLimitHandle(_dbContext);
            IVoucherHandle combinabilityHandle = new CombinabilityHandle(vouchersList);
            IVoucherHandle calculateVoucher = new CalculateVoucherHandle(vouchersList);
            // Set chain of voucher handles
            // Full?? --> Exists --> Date --> Minimum-amount --> Usaged --> Combined --> Calculate.
            voucherCount.setNext(voucherExists)
                .setNext(voucherDate)
                .setNext(minimumOrder)
                .setNext(usageLimitHandle)
                .setNext(combinabilityHandle)
                .setNext(calculateVoucher);
            // Excute chain
            var result =await voucherCount.handle(voucherUsing, onCartCurrent);
            return result;
        }
    }
}