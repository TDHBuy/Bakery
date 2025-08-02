using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HPCakes.Service.VourchersHandle.VoucherList
{
    public class VouchersListSingleton
    {
        private static readonly Lazy<VouchersListSingleton> _instance =
        new Lazy<VouchersListSingleton>(() => new VouchersListSingleton());
        public static VouchersListSingleton instance => _instance.Value;
        public List<my_vouchers> VouchersList { get; private set; }
        public List<double> DiscountList { get; private set; }
        private readonly object _lock = new object();
        private VouchersListSingleton()
        {
            VouchersList = new List<my_vouchers>();
            DiscountList = new List<double>();
        }

        // Thêm voucher và giá trị giảm giá tương ứng
        public void AddVoucher(my_vouchers voucher, double amountDiscount)
        {
            try
            {
                if (voucher == null)
                    return;

                lock (_lock)
                {
                    if (!VouchersList.Any(v => v.code == voucher.code))
                    {
                        System.Diagnostics.Debug.WriteLine($"Added new voucher {voucher.code} with discount: {amountDiscount}");
                        VouchersList.Add(voucher);
                        DiscountList.Add(amountDiscount);
                    }
                }
            }catch(Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception in AddVoucher: {ex.Message}\nStackTrace: {ex.StackTrace}");
            }
            
        }

        //public void AddVoucher(my_vouchers voucher, double amountDiscount)
        //{
        //    try
        //    {
        //        if (voucher == null)
        //        {
        //            System.Diagnostics.Debug.WriteLine("AddVoucher: voucher is null");
        //            return;
        //        }

        //        lock (_lock)
        //        {
        //            System.Diagnostics.Debug.WriteLine($"Before adding: VouchersList.Count={VouchersList?.Count ?? 0}, DiscountList.Count={DiscountList?.Count ?? 0}");

        //            if (VouchersList == null)
        //            {
        //                System.Diagnostics.Debug.WriteLine("VouchersList is null, initializing new list");
        //                VouchersList = new List<my_vouchers>();
        //            }

        //            if (DiscountList == null)
        //            {
        //                System.Diagnostics.Debug.WriteLine("DiscountList is null, initializing new list");
        //                DiscountList = new List<double>();
        //            }

        //            if (!VouchersList.Any(v => v.code == voucher.code))
        //            {
        //                System.Diagnostics.Debug.WriteLine($"Adding voucher {voucher.code} with discount: {amountDiscount}");

        //                // Thêm voucher
        //                VouchersList.Add(voucher);
        //                System.Diagnostics.Debug.WriteLine($"After adding voucher: VouchersList.Count={VouchersList.Count}");

        //                // Thêm discount
        //                DiscountList.Add(amountDiscount);
        //                System.Diagnostics.Debug.WriteLine($"After adding discount: DiscountList.Count={DiscountList.Count}");
        //            }
        //            else
        //            {
        //                System.Diagnostics.Debug.WriteLine($"Voucher {voucher.code} already exists, not adding");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"Exception in AddVoucher: {ex.Message}\nStackTrace: {ex.StackTrace}");
        //        // Có thể xử lý ngoại lệ ở đây hoặc ném lại ngoại lệ
        //    }
        //}


        // Xóa voucher và giá trị giảm giá tương ứng
        public void RemoveVoucher(string voucherCode)
        {
            if (string.IsNullOrEmpty(voucherCode))
                return;

            lock (_lock)
            {
                int index = VouchersList.FindIndex(v => v.code == voucherCode);
                if (index != -1)
                {
                    VouchersList.RemoveAt(index);
                    // Đảm bảo index nằm trong phạm vi của DiscountList
                    if (index < DiscountList.Count)
                    {
                        DiscountList.RemoveAt(index);
                    }
                }
            }
        }

        // Lấy voucher theo mã
        public my_vouchers GetVoucher(string voucherCode)
        {
            lock (_lock)
            {
                return VouchersList.FirstOrDefault(v => v.code == voucherCode);
            }
        }

        // Lấy giá trị giảm giá theo mã voucher
        public double GetDiscountAmount(string voucherCode)
        {
            lock (_lock)
            {
                int index = VouchersList.FindIndex(v => v.code == voucherCode);
                if (index != -1 && index < DiscountList.Count)
                {
                    return DiscountList[index];
                }
                return 0;
            }
        }

        // Lấy tất cả voucher
        public List<my_vouchers> GetAllVouchers()
        {
            lock (_lock)
            {
                return VouchersList.ToList();
            }
        }

        // Lấy tất cả giá trị giảm giá
        public List<double> GetAllDiscountAmounts()
        {
            lock (_lock)
            {
                return DiscountList.ToList();
            }
        }

        // Lấy danh sách voucher kèm giá trị giảm giá
        public Dictionary<my_vouchers, double> GetVouchersWithDiscounts()
        {
            lock (_lock)
            {
                var result = new Dictionary<my_vouchers, double>();
                for (int i = 0; i < VouchersList.Count; i++)
                {
                    if (i < DiscountList.Count)
                    {
                        result.Add(VouchersList[i], DiscountList[i]);
                    }
                    else
                    {
                        result.Add(VouchersList[i], 0);
                    }
                }
                return result;
            }
        }

        // Cập nhật giá trị giảm giá cho voucher
        public void UpdateDiscountAmount(string voucherCode, double newAmount)
        {
            if (string.IsNullOrEmpty(voucherCode))
                return;

            lock (_lock)
            {
                int index = VouchersList.FindIndex(v => v.code == voucherCode);
                if (index != -1 && index < DiscountList.Count)
                {
                    DiscountList[index] = newAmount;
                }
            }
        }

        // Xóa tất cả voucher và giá trị giảm giá
        public void ClearVouchers()
        {
            lock (_lock)
            {
                VouchersList.Clear();
                DiscountList.Clear();
            }
        }
    }
}
