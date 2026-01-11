using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VoucherController : Controller
    {
        private readonly FoodMasterContext _context;
        public VoucherController(FoodMasterContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var vouchers = await _context.Vouchers.ToListAsync();
            return View(vouchers);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            string maVoucher,
            string moTa,
            decimal phanTramGiam,
            int soLuong,
            DateTime hanSuDung,
            int diemCanDoi)
        {
            // Tạo object Voucher từ các tham số
            var voucher = new Voucher
            {
                MaVoucher = maVoucher,
                MoTa = moTa,
                PhanTramGiam = phanTramGiam,
                SoLuong = soLuong,
                HanSuDung = hanSuDung,
                DiemCanDoi = diemCanDoi
            };

            // Validate thủ công (vì không dùng Voucher voucher)
            if (string.IsNullOrWhiteSpace(maVoucher))
                ModelState.AddModelError("MaVoucher", "Mã voucher không được để trống");

            if (string.IsNullOrWhiteSpace(moTa))
                ModelState.AddModelError("MoTa", "Mô tả không được để trống");

            if (!ModelState.IsValid)
                return View(voucher);

            // Kiểm tra trùng mã
            bool exists = await _context.Vouchers
                .AnyAsync(v => v.MaVoucher == maVoucher);

            if (exists)
            {
                ModelState.AddModelError("MaVoucher", "Mã voucher đã tồn tại.");
                return View(voucher);
            }

            _context.Vouchers.Add(voucher);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
                return NotFound();

            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null)
                return NotFound();

            return View(voucher);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
             string id,
             string maVoucher,
             string moTa,
             decimal phanTramGiam,
             int soLuong,
             DateTime hanSuDung,
             int diemCanDoi)
        {
            if (id != maVoucher)
                return NotFound();

            var voucher = new Voucher
            {
                MaVoucher = maVoucher,
                MoTa = moTa,
                PhanTramGiam = phanTramGiam,
                SoLuong = soLuong,
                HanSuDung = hanSuDung,
                DiemCanDoi = diemCanDoi
            };

            // Validate thủ công
            if (string.IsNullOrWhiteSpace(maVoucher))
                ModelState.AddModelError("MaVoucher", "Mã voucher không được để trống");

            if (string.IsNullOrWhiteSpace(moTa))
                ModelState.AddModelError("MoTa", "Mô tả không được để trống");

            if (!ModelState.IsValid)
                return View(voucher);

            try
            {
                _context.Vouchers.Update(voucher);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Vouchers.Any(v => v.MaVoucher == maVoucher))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new
                {
                    success = false,
                    message = "Mã voucher không hợp lệ."
                });
            }

            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Voucher không tồn tại."
                });
            }

            _context.Vouchers.Remove(voucher);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = $"Đã xóa voucher {id} thành công."
            });
        }

        [HttpGet]
        public IActionResult GetVoucherHopLe(int diemKhachHang)
        {
            var vouchers = _context.Vouchers
                .Where(v =>
                    v.SoLuong > 0 &&
                    v.HanSuDung >= DateTime.Now &&
                    v.DiemCanDoi <= diemKhachHang
                )
                .Select(v => new
                {
                    v.MaVoucher,
                    v.MoTa,
                    v.PhanTramGiam
                })
                .ToList();

            return Json(vouchers);
        }
    }
}
