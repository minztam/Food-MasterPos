using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BanController : Controller
    {
        private readonly FoodMasterContext _context;
        public BanController(FoodMasterContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var bans = await _context.Bans.ToListAsync();

            ViewBag.Vouchers = await _context.Vouchers
                .Where(v => v.SoLuong > 0 && v.HanSuDung >= DateTime.Now)
                .ToListAsync();

            return View(bans);
        }

        // GET: CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string maBan, string tenBan, string? viTri, string trangThai)
        {
            if (string.IsNullOrWhiteSpace(maBan) || string.IsNullOrWhiteSpace(tenBan))
            {
                ModelState.AddModelError("", "Mã bàn và Tên bàn là bắt buộc.");
                return View();
            }

            // Tạo đối tượng Ban mới từ các tham số
            var ban = new Ban
            {
                MaBan = maBan,
                TenBan = tenBan,
                ViTri = viTri,
                TrangThai = trangThai
            };

            // Kiểm tra ModelState
            if (!ModelState.IsValid)
            {
                return View(ban);
            }

            _context.Bans.Add(ban);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public IActionResult PhucVu(string maBan)
        {
            var ban = _context.Bans.FirstOrDefault(b => b.MaBan == maBan);
            ViewBag.Ban = ban;

            // Lấy hoặc tạo hóa đơn
            var hoaDon = _context.HoaDons
                .FirstOrDefault(h => h.MaBan == maBan && h.TrangThai == "DangPhucVu");

            if (hoaDon == null)
            {
                string newMaHD = "HD" + (_context.HoaDons.Count() + 1).ToString("D3");

                hoaDon = new HoaDon
                {
                    MaHoaDon = newMaHD,
                    MaBan = maBan,
                    NgayLap = DateTime.Now,
                    TrangThai = "DangPhucVu"
                };

                _context.HoaDons.Add(hoaDon);
                _context.SaveChanges();
            }

            ViewBag.MaHD = hoaDon.MaHoaDon;

            // Danh mục + Món ăn
            ViewBag.DanhMucs = _context.DanhMucMonAns.ToList();
            var monan = _context.MonAns.ToList();

            // Chi tiết hóa đơn (Món đã order)
            ViewBag.OrderItems = _context.ChiTietHDs
                .Where(x => x.MaHoaDon == hoaDon.MaHoaDon)
                .Select(x => new
                {
                    id = x.MaMonAn,
                    ten = x.MonAn.TenMonAn,
                    gia = x.MonAn.GiaBan,
                    sl = x.SoLuong,
                    tong = x.ThanhTien
                }).ToList();

            // ===== LOAD VOUCHER (BẮT BUỘC) =====
            ViewBag.Vouchers = _context.Vouchers
                .Where(v =>
                    v.SoLuong > 0 &&
                    v.HanSuDung >= DateTime.Now   // còn hạn
                )
                .ToList();

            return View(monan);
        }

        [HttpPost]
        public async Task<IActionResult> ThemMon(string maHoaDon, string maMonAn)
        {
            // 1. Kiểm tra món ăn
            var mon = await _context.MonAns.FindAsync(maMonAn);
            if (mon == null)
                return Json(new { success = false, message = "Món không tồn tại" });

            // 2. Kiểm tra hóa đơn
            var hoaDon = await _context.HoaDons.FindAsync(maHoaDon);
            if (hoaDon == null)
                return Json(new { success = false, message = "Hóa đơn không tồn tại" });

            // 3. Lấy order tạm theo bàn + món
            var orderTam = await _context.OrderTam
                .FirstOrDefaultAsync(x =>
                    x.MaBan == hoaDon.MaBan &&
                    x.MaMonAn == maMonAn);

            if (orderTam != null)
            {
                // 4. Đã có → tăng số lượng
                orderTam.SoLuong += 1;
            }
            else
            {
                // 5. Chưa có → thêm mới
                var newOrderTam = new OrderTam
                {
                    MaBan = hoaDon.MaBan!,
                    MaMonAn = mon.MaMonAn,
                    TenMonAn = mon.TenMonAn,
                    Gia = mon.GiaBan,
                    SoLuong = 1
                };

                _context.OrderTam.Add(newOrderTam);
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        public async Task<IActionResult> GetOrder(string maHoaDon)
        {
            var data = await _context.ChiTietHDs
                .Where(x => x.MaHoaDon == maHoaDon)
                .Select(x => new
                {
                    id = x.MaMonAn,
                    ten = x.MonAn.TenMonAn,
                    gia = x.ThanhTien / x.SoLuong,
                    sl = x.SoLuong,
                    tong = x.ThanhTien
                }).ToListAsync();

            return Json(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TangSoLuong(string maBan, string maMonAn)
        {
            var ct = _context.OrderTam.FirstOrDefault(x => x.MaBan == maBan && x.MaMonAn == maMonAn);

            if (ct == null)
                return BadRequest(new { success = false, message = "Món không tồn tại trong order tạm" });

            ct.SoLuong++;
            _context.SaveChanges();

            return Ok(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GiamSoLuong(string maBan, string maMonAn)
        {
            var ct = _context.OrderTam.FirstOrDefault(x => x.MaBan == maBan && x.MaMonAn == maMonAn);

            if (ct == null)
                return BadRequest(new { success = false, message = "Món không tồn tại trong order tạm" });

            ct.SoLuong--;
            if (ct.SoLuong <= 0)
                _context.OrderTam.Remove(ct);

            _context.SaveChanges();
            return Ok(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaMon(string maBan, string maMonAn)
        {
            var ct = _context.OrderTam.FirstOrDefault(x => x.MaBan == maBan && x.MaMonAn == maMonAn);

            if (ct != null)
            {
                _context.OrderTam.Remove(ct);
                _context.SaveChanges();
            }

            return Ok(new { success = true });
        }
        // Lấy order tạm khi mở bàn
        [HttpGet]
        public IActionResult GetOrderTam(string maBan)
        {
            var data = _context.OrderTam
                .Where(x => x.MaBan == maBan)
                .Select(x => new {
                    maMon = x.MaMonAn,
                    tenMon = x.TenMonAn,
                    gia = x.Gia,
                    soLuong = x.SoLuong
                })
                .ToList();

            return Json(data);
        }

        public class OrderTamRequest
        {
            public string MaBan { get; set; } = null!;
            public List<OrderTam> Items { get; set; } = new List<OrderTam>();
        }

        [HttpPost]
        public IActionResult LuuOrderTam([FromBody] OrderTamRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.MaBan) || request.Items == null)
                return BadRequest("Request hoặc dữ liệu rỗng");

            // Xóa order cũ
            var oldItems = _context.OrderTam.Where(x => x.MaBan == request.MaBan).ToList();
            _context.OrderTam.RemoveRange(oldItems);

            // Thêm mới
            foreach (var i in request.Items)
            {
                _context.OrderTam.Add(new OrderTam
                {
                    MaBan = request.MaBan,
                    MaMonAn = i.MaMonAn,
                    TenMonAn = i.TenMonAn,
                    Gia = i.Gia,
                    SoLuong = i.SoLuong
                });
            }

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "Lưu order tạm thành công",
                data = new { maBan = request.MaBan, itemCount = request.Items.Count }
            });
        }

        [HttpPost]
        public async Task<IActionResult> MoBan(string maBan)
        {
            if (string.IsNullOrEmpty(maBan))
                return Json(new { success = false, message = "Mã bàn không hợp lệ" });

            var ban = await _context.Bans.FirstOrDefaultAsync(b => b.MaBan == maBan);
            if (ban == null)
                return Json(new { success = false, message = "Bàn không tồn tại" });

            if (ban.TrangThai == "DangPhucVu")
                return Json(new { success = false, message = "Bàn đang được phục vụ" });

            // Đổi trạng thái bàn
            ban.TrangThai = "DangPhucVu";

            // Tạo hóa đơn mới
            string maHD = "HD" + DateTime.Now.Ticks;
            var hoaDon = new HoaDon
            {
                MaHoaDon = maHD,
                MaBan = maBan,
                NgayLap = DateTime.Now,
                TrangThai = "DangPhucVu"
            };

            _context.HoaDons.Add(hoaDon);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = $"Đã mở bàn {ban.TenBan}",
                redirectUrl = Url.Action("PhucVu", "Ban",
                    new { area = "Admin", maBan = maBan })
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanOrder(string maHoaDon, string maBan)
        {
            using var tran = await _context.Database.BeginTransactionAsync();

            var hoaDon = await _context.HoaDons
                .FirstOrDefaultAsync(x => x.MaHoaDon == maHoaDon);

            if (hoaDon == null)
                return Json(new { success = false, message = "Hóa đơn không tồn tại" });

            var orderTam = await _context.OrderTam
                .Where(x => x.MaBan == maBan)
                .ToListAsync();

            if (!orderTam.Any())
                return Json(new { success = false, message = "Không có món để xác nhận" });

            decimal tongTienCongThem = 0;

            foreach (var item in orderTam)
            {
                var ct = await _context.ChiTietHDs.FirstOrDefaultAsync(x =>
                    x.MaHoaDon == maHoaDon && x.MaMonAn == item.MaMonAn);

                if (ct != null)
                {
                    ct.SoLuong += item.SoLuong;
                    ct.ThanhTien = ct.SoLuong * item.Gia;
                }
                else
                {
                    _context.ChiTietHDs.Add(new ChiTietHD
                    {
                        MaHoaDon = maHoaDon,
                        MaMonAn = item.MaMonAn,
                        SoLuong = item.SoLuong,
                        ThanhTien = item.SoLuong * item.Gia
                    });
                }

                tongTienCongThem += item.SoLuong * item.Gia;
            }

            hoaDon.TongTien += tongTienCongThem;

            _context.OrderTam.RemoveRange(orderTam);
            await _context.SaveChangesAsync();
            await tran.CommitAsync();

            return Json(new { success = true, message = "Đã xác nhận order" });
        }

        [HttpGet]
        public async Task<IActionResult> GetChiTietHoaDon(string maHoaDon)
        {
            var data = await _context.ChiTietHDs
                .Where(x => x.MaHoaDon == maHoaDon)
                .Select(x => new
                {
                    ten = x.MonAn.TenMonAn,
                    sl = x.SoLuong,
                    gia = x.ThanhTien,
                    img = x.MonAn.HinhAnh
                })
                .ToListAsync();

            return Json(data);
        }

        [HttpPost]
        public IActionResult ThanhToan(string maHoaDon, string? maKhachHang, string? maVoucher)
        {
            using var tran = _context.Database.BeginTransaction();

            try
            {
                var hoaDon = _context.HoaDons
                    .Include(x => x.ChiTietHDs)
                    .FirstOrDefault(x => x.MaHoaDon == maHoaDon);

                if (hoaDon == null)
                    return Json(new { success = false });

                // 1. Tính tổng tiền
                hoaDon.TongTien = hoaDon.ChiTietHDs.Sum(x => x.ThanhTien);

                // 2. Áp dụng voucher
                if (!string.IsNullOrEmpty(maVoucher))
                {
                    var voucher = _context.Vouchers
                        .FirstOrDefault(v =>
                            v.MaVoucher == maVoucher &&
                            v.SoLuong > 0 &&
                            v.HanSuDung <= DateTime.Now);

                    if (voucher != null)
                    {
                        var giam = hoaDon.TongTien * voucher.PhanTramGiam / 100;
                        hoaDon.TongTien -= giam;

                        voucher.SoLuong--;
                        hoaDon.MaVoucher = maVoucher;
                    }
                }

                // 3. ===== CỘNG ĐIỂM TÍCH LŨY =====
                if (!string.IsNullOrEmpty(maKhachHang))
                {
                    var khachHang = _context.KhachHangs
                        .FirstOrDefault(k => k.MaKhachHang == maKhachHang);

                    if (khachHang != null)
                    {
                        khachHang.DiemTichLuy += (int)hoaDon.TongTien;
                        hoaDon.MaKhachHang = maKhachHang;
                    }
                }

                // 4. Hoàn tất hóa đơn
                hoaDon.TrangThai = "DaThanhToan";

                var ban = _context.Bans.FirstOrDefault(x => x.MaBan == hoaDon.MaBan);
                if (ban != null)
                    ban.TrangThai = "Trong";

                _context.SaveChanges();
                tran.Commit();

                return Json(new { success = true, message = "Thanh toán thành công" });
            }
            catch
            {
                tran.Rollback();
                return Json(new { success = false });
            }
        }

        [HttpGet]
        public IActionResult GetKhachHangBySDT(string sdt)
        {
            if (string.IsNullOrWhiteSpace(sdt))
                return Json(new { success = false });

            var kh = _context.KhachHangs
                .FirstOrDefault(x => x.SDT == sdt);

            if (kh == null)
                return Json(new { success = false });

            return Json(new
            {
                success = true,
                maKhachHang = kh.MaKhachHang,
                tenKhachHang = kh.TenKhachHang,
                diem = kh.DiemTichLuy
            });
        }

    }
}
