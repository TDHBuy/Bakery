using HPCakes.Models;
using HPCakes.Repositories;
using HPCakes.Service.VourchersHandle.DTO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace HPCakes.Controllers
{
    /// <summary>
    /// API để quản lý các giá trị
    /// </summary>
    [RoutePrefix("api/v1/voucher")]
    public class VoucherController : ApiController
    {
        private readonly cakeshopEntities _shop = new cakeshopEntities();
        public static List<VoucherDTO> LoadVoucherDataFromJson(string jsonPath)
        {
            try
            {
                string jsonContent = File.ReadAllText(jsonPath);
                List<VoucherDTO> vouchers = JsonConvert.DeserializeObject<List<VoucherDTO>>(jsonContent);

                // Kiểm tra dữ liệu sau khi đọc
                if (vouchers == null)
                {
                    throw new Exception("Không thể đọc dữ liệu voucher từ file JSON.");
                }

                return vouchers;
            }
            catch (Exception ex)
            {
                // Log lỗi
                Console.WriteLine($"Lỗi khi đọc file JSON: {ex.Message}");
                throw;
            }
        }

        public static my_vouchers convertFromDTO(VoucherDTO dto)
        {
            my_vouchers vouchers = new my_vouchers();
            vouchers.code = dto.Code;
            vouchers.title = dto.Title;
            vouchers.description = dto.Description;
            vouchers.voucher_type = dto.VoucherType;
            vouchers.discount_value = dto.DiscountValue;
            vouchers.start_date = dto.StartDate;
            vouchers.end_date = dto.EndDate;
            vouchers.max_discount_amount = dto.MaxDiscountAmount;
            vouchers.minimum_order_value = dto.MinimumOrderValue;
            vouchers.total_usage_limit = dto.TotalUsageLimit;
            vouchers.is_active = dto.IsActive;
            vouchers.is_combinable = dto.IsCombinable;
            vouchers.created_at = DateTime.Now;
            vouchers.updated_at = DateTime.Now;
            return vouchers;
        }
        /// <summary>
        /// Lấy tất cả các giá trị
        /// </summary>
        /// <returns>Danh sách các giá trị</returns>
        /// <response code="200">Trả về danh sách các giá trị</response>
        /// <response code="500">Lỗi server</response>
        [HttpGet]
        public IHttpActionResult GetAll()
        {
            try
            {
                // Đường dẫn tới file JSON
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MyVouchers.json");

                // Đọc dữ liệu từ file JSON
                List<VoucherDTO> vouchers = LoadVoucherDataFromJson(jsonPath);

                // Trả về kết quả
                return Ok(vouchers);
            }
            catch (Exception ex)
            {
                // Log lỗi
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Lấy giá trị theo ID
        /// </summary>
        /// <param name="id">ID của giá trị cần lấy</param>
        /// <returns>Giá trị tương ứng với ID</returns>
        /// <response code="200">Trả về giá trị tìm thấy</response>
        /// <response code="404">Không tìm thấy giá trị</response>
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            if (id > 10)
                return NotFound();

            return Ok($"value{id}");
        }

        /// <summary>
        /// Tạo Voucher mới
        /// </summary>
        [HttpPost]
        public IHttpActionResult Post([FromBody] string value)
        {
            if (string.IsNullOrEmpty(value))
                return BadRequest("Value cannot be null or empty");

            return Created($"api/values/{value}", value);
        }

        /// <summary>
        /// Tạo Voucher mới data từ Json
        /// </summary>
        //[HttpPost]
        //[Route("batch")]
        //public async Task<IHttpActionResult> PostFromJson()
        //{
        //    try
        //    {
        //        // Đường dẫn tới file JSON
        //        string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MyVouchers.json");

        //        // Đọc dữ liệu từ file JSON
        //        List<VoucherDTO> vouchersList = LoadVoucherDataFromJson(jsonPath);
        //        // Kiểm tra dữ liệu đầu vào
        //        if (vouchersList == null || !vouchersList.Any())
        //        {
        //            return BadRequest("Danh sách voucher không được để trống");
        //        }

        //        // Kiểm tra dữ liệu hợp lệ
        //        foreach (var voucher in vouchersList)
        //        {
        //            if (string.IsNullOrEmpty(voucher.Code))
        //            {
        //                return BadRequest("Mã voucher không được để trống");
        //            }

        //            // Thêm các kiểm tra hợp lệ khác nếu cần
        //        }

        //        // Thêm từng voucher vào repository
        //        foreach (var voucher in vouchersList)
        //        {
        //            my_vouchers myVoucher = convertFromDTO(voucher);
        //            _shop.my_vouchers.Add(myVoucher);

        //        }

        //        await _shop.SaveChangesAsync();
        //        // Trả về kết quả thành công với danh sách voucher đã thêm
        //        return Ok(new
        //        {
        //            Success = true,
        //            Message = $"Đã thêm thành công {vouchersList.Count} voucher",
        //            Data = vouchersList
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log lỗi
        //        return InternalServerError(ex);
        //    }
        //}
        [HttpPost]
        [Route("batch")]
        public async Task<IHttpActionResult> PostFromJson()
        {
            try
            {
                // Đường dẫn tới file JSON
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MyVouchers.json");

                // Đọc dữ liệu từ file JSON
                List<VoucherDTO> vouchersList = LoadVoucherDataFromJson(jsonPath);

                // Kiểm tra dữ liệu đầu vào
                if (vouchersList == null || !vouchersList.Any())
                {
                    return BadRequest("Danh sách voucher không được để trống");
                }

                // Lấy danh sách mã voucher đã tồn tại trong cơ sở dữ liệu
                var existingCodes = await _shop.my_vouchers.Select(v => v.code).ToListAsync();

                // Danh sách voucher sẽ được thêm mới
                List<my_vouchers> vouchersToAdd = new List<my_vouchers>();
                // Danh sách voucher bị bỏ qua do trùng mã
                List<string> duplicateCodes = new List<string>();

                // Kiểm tra và thêm các voucher hợp lệ
                foreach (var voucher in vouchersList)
                {
                    if (string.IsNullOrEmpty(voucher.Code))
                    {
                        return BadRequest("Mã voucher không được để trống");
                    }

                    // Kiểm tra xem mã voucher đã tồn tại chưa
                    if (existingCodes.Contains(voucher.Code))
                    {
                        // Thêm vào danh sách mã trùng lặp
                        duplicateCodes.Add(voucher.Code);
                        continue;
                    }

                    // Thêm vào danh sách mã đã tồn tại để kiểm tra các voucher tiếp theo
                    existingCodes.Add(voucher.Code);

                    // Thêm voucher vào danh sách cần thêm mới
                    my_vouchers myVoucher = convertFromDTO(voucher);
                    vouchersToAdd.Add(myVoucher);
                }

                // Thêm các voucher hợp lệ vào cơ sở dữ liệu
                _shop.my_vouchers.AddRange(vouchersToAdd);
                await _shop.SaveChangesAsync();

                // Trả về kết quả
                return Ok(new
                {
                    Success = true,
                    Message = $"Đã thêm thành công {vouchersToAdd.Count} voucher",
                    Data = vouchersToAdd.Select(v => v.code).ToList(),
                    Skipped = duplicateCodes.Count > 0 ? $"Đã bỏ qua {duplicateCodes.Count} voucher do trùng mã: {string.Join(", ", duplicateCodes)}" : null
                });
            }
            catch (Exception ex)
            {
                // Log lỗi
                return InternalServerError(ex);
            }
        }

    }
}
