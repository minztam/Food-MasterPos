using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HoaDonController : Controller
    {
        private readonly FoodMasterContext _context;
        public HoaDonController(FoodMasterContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var dsHoaDon = _context.HoaDons
                .Include(x => x.Ban)
                .OrderByDescending(x => x.NgayLap)
                .ToList();
            return View(dsHoaDon);
        }
        public IActionResult ChiTiet(string maHoaDon)
        {
            var hoaDon = _context.HoaDons
                .Include(x => x.Ban)
                .Include(x => x.KhachHang)
                .Include(x => x.ChiTietHDs)
                    .ThenInclude(ct => ct.MonAn)
                .FirstOrDefault(x => x.MaHoaDon == maHoaDon);

            if (hoaDon == null)
                return NotFound();

            ViewBag.MonAns = _context.MonAns.ToList();

            return View(hoaDon);
        }

        [HttpGet]
        public IActionResult TaoHoaDon()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TaoHoaDon(string loaiHoaDon, string? maBan)
        {
            bool isMangVe = loaiHoaDon == "mangve";

            // Nếu tại bàn mà không có mã bàn → lỗi
            if (!isMangVe && string.IsNullOrWhiteSpace(maBan))
                return BadRequest("Chưa chọn bàn");

            // Tạo mã hóa đơn
            string maHoaDon = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");

            var hoaDon = new HoaDon
            {
                MaHoaDon = maHoaDon,
                MaBan = isMangVe ? null : maBan,
                NgayLap = DateTime.Now,
                TrangThai = "Đang order",
                TongTien = 0,
                TienGiam = 0
            };

            _context.HoaDons.Add(hoaDon);
            _context.SaveChanges();

            // Sau khi tạo xong → chuyển qua màn hình thêm món
            return RedirectToAction("ChiTiet", new { maHoaDon });
        }

        [HttpPost]
        public IActionResult ThemMon(string maHoaDon, string maMonAn, decimal soLuong)
        {
            var hoaDon = _context.HoaDons
                .Include(x => x.ChiTietHDs)
                .FirstOrDefault(x => x.MaHoaDon == maHoaDon);

            if (hoaDon == null || hoaDon.TrangThai != "Đang order")
                return BadRequest();

            var monAn = _context.MonAns.Find(maMonAn);
            if (monAn == null)
                return BadRequest();

            var chiTiet = hoaDon.ChiTietHDs
                .FirstOrDefault(x => x.MaMonAn == maMonAn);

            if (chiTiet == null)
            {
                chiTiet = new ChiTietHD
                {
                    MaHoaDon = maHoaDon,
                    MaMonAn = maMonAn,
                    SoLuong = soLuong,
                    ThanhTien = soLuong * monAn.GiaBan
                };

                _context.ChiTietHDs.Add(chiTiet);
            }
            else
            {
                chiTiet.SoLuong += soLuong;
                chiTiet.ThanhTien = chiTiet.SoLuong * monAn.GiaBan;
            }

            // Cập nhật tổng tiền
            hoaDon.TongTien = hoaDon.ChiTietHDs.Sum(x => x.ThanhTien);

            _context.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult GiamMon(string maHoaDon, string maMonAn)
        {
            var ct = _context.ChiTietHDs
                .Include(x => x.HoaDon)
                .FirstOrDefault(x => x.MaHoaDon == maHoaDon && x.MaMonAn == maMonAn);

            if (ct == null || ct.HoaDon.TrangThai != "Đang order")
                return BadRequest();

            ct.SoLuong--;

            if (ct.SoLuong <= 0)
                _context.ChiTietHDs.Remove(ct);
            else
                ct.ThanhTien = ct.SoLuong * ct.MonAn.GiaBan;

            ct.HoaDon.TongTien = _context.ChiTietHDs
                .Where(x => x.MaHoaDon == maHoaDon)
                .Sum(x => x.ThanhTien);

            _context.SaveChanges();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThanhToan(string maHoaDon, string hinhThuc)
        {
            var hoaDon = _context.HoaDons
                .Include(x => x.ChiTietHDs)
                .FirstOrDefault(x => x.MaHoaDon == maHoaDon);

            if (hoaDon == null)
                return NotFound("Không tìm thấy hóa đơn");

            if (!hoaDon.ChiTietHDs.Any())
                return BadRequest("Hóa đơn chưa có món");

            if (hoaDon.TrangThai == "DaThanhToan")
                return BadRequest("Hóa đơn đã thanh toán");

            // Ở đây KHÔNG lưu hinhThuc
            // Chỉ dùng để xác nhận thao tác thanh toán

            hoaDon.TrangThai = "DaThanhToan";
            hoaDon.NgayLap = DateTime.Now; // nếu có

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ApDungVoucher(string maHoaDon, string maVoucher)
        {
            var hoaDon = _context.HoaDons
                .Include(x => x.ChiTietHDs)
                .FirstOrDefault(x => x.MaHoaDon == maHoaDon);

            if (hoaDon == null || hoaDon.TrangThai != "Đang order")
                return BadRequest("Hóa đơn không hợp lệ");

            if (!hoaDon.ChiTietHDs.Any())
                return BadRequest("Hóa đơn chưa có món");

            var voucher = _context.Vouchers
                .FirstOrDefault(v => v.MaVoucher == maVoucher);

            if (voucher == null)
                return BadRequest("Voucher không tồn tại");

            if (voucher.SoLuong <= 0)
                return BadRequest("Voucher đã hết lượt sử dụng");

            if (voucher.HanSuDung < DateTime.Now.Date)
                return BadRequest("Voucher đã hết hạn");

            // Tính tiền giảm
            decimal tienGiam = hoaDon.TongTien * voucher.PhanTramGiam / 100;

            // Giới hạn không giảm quá tổng tiền
            tienGiam = Math.Min(tienGiam, hoaDon.TongTien);

            // Gán vào hóa đơn
            hoaDon.TienGiam = tienGiam;

            // Trừ số lượng voucher
            voucher.SoLuong--;

            _context.SaveChanges();

            return Ok();
        }

    }
}
