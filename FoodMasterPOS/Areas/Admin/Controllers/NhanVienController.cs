using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NhanVienController : Controller
    {
        private readonly FoodMasterContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public NhanVienController(FoodMasterContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Admin/NhanVien
        public async Task<IActionResult> Index()
        {
            var nhanViens = await _context.NhanViens
                .Include(n => n.NguoiDung)
                .ToListAsync();
            return View(nhanViens);
        }

        // GET: Admin/NhanVien/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.DanhSachQuanLy = await _context.NhanViens
                .Where(nv => nv.NguoiDung!.VaiTro == "QuanLy" || nv.NguoiDung!.VaiTro == "Admin")
                .Select(nv => new SelectListItem
                {
                    Value = nv.MaNhanVien,
                    Text = nv.HoTen + " - " + nv.NguoiDung!.VaiTro
                })
                .ToListAsync();

            ViewData["Title"] = "Thêm nhân viên mới";
            return View();
        }

        // POST: Admin/NhanVien/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string HoTen,string Email,string MatKhau,string? SDT,DateTime? NgaySinh,string? GioiTinh,string? DiaChi,string VaiTro,string? MaQuanLy,IFormFile? Avatar)
        {
            // Tạo nhân viên mới
            var nhanVien = new NhanVien
            {
                HoTen = HoTen,
                SDT = SDT,
                NgaySinh = NgaySinh,
                GioiTinh = GioiTinh,
                DiaChi = DiaChi,
                MaQuanLy = MaQuanLy // có thể null
            };

            // === VALIDATE THỦ CÔNG ===
            if (string.IsNullOrWhiteSpace(HoTen))
                ModelState.AddModelError("HoTen", "Vui lòng nhập họ tên!");

            if (string.IsNullOrWhiteSpace(Email))
                ModelState.AddModelError("Email", "Vui lòng nhập email!");
            else if (!new EmailAddressAttribute().IsValid(Email))
                ModelState.AddModelError("Email", "Email không hợp lệ!");
            else if (await _context.NguoiDungs.AnyAsync(x => x.Email == Email.Trim()))
                ModelState.AddModelError("Email", "Email này đã được sử dụng!");

            if (string.IsNullOrWhiteSpace(MatKhau) || MatKhau.Length < 6)
                ModelState.AddModelError("MatKhau", "Mật khẩu phải từ 6 ký tự trở lên!");

            if (Avatar != null && Avatar.Length > 5 * 1024 * 1024)
                ModelState.AddModelError("Avatar", "Ảnh không được quá 5MB!");

            if (!ModelState.IsValid)
            {
                // Trả lại danh sách quản lý để hiển thị lại form
                ViewBag.DanhSachQuanLy = await _context.NhanViens
                    .Where(nv => nv.NguoiDung!.VaiTro == "QuanLy" || nv.NguoiDung!.VaiTro == "Admin")
                    .Select(nv => new SelectListItem
                    {
                        Value = nv.MaNhanVien,
                        Text = nv.HoTen + " (" + nv.NguoiDung!.VaiTro + ")"
                    })
                    .ToListAsync();

                return View();
            }

            try
            {
                // Upload avatar
                if (Avatar != null && Avatar.Length > 0)
                {
                    var folder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "nhanvien");
                    Directory.CreateDirectory(folder);
                    var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(Avatar.FileName);
                    var path = Path.Combine(folder, fileName);
                    using var stream = new FileStream(path, FileMode.Create);
                    await Avatar.CopyToAsync(stream);
                    nhanVien.HinhAnh = fileName;
                }
                else
                {
                    nhanVien.HinhAnh = "default-avatar.png";
                }

                // Tạo tài khoản đăng nhập
                var nguoiDung = new NguoiDung
                {
                    MaNguoiDung = "ND" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    Email = Email.Trim(),
                    MatKhauHash = BCrypt.Net.BCrypt.HashPassword(MatKhau),
                    VaiTro = string.IsNullOrWhiteSpace(VaiTro) ? "NhanVien" : VaiTro.Trim(),
                    TrangThai = true
                };

                // Gán mã
                nhanVien.MaNhanVien = "NV" + DateTime.Now.ToString("yyyyMMddHHmmss");
                nhanVien.MaNguoiDung = nguoiDung.MaNguoiDung;

                _context.NguoiDungs.Add(nguoiDung);
                _context.NhanViens.Add(nhanVien);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Thêm nhân viên \"{HoTen}\" thành công với vai trò {VaiTro}!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                ViewBag.DanhSachQuanLy = await _context.NhanViens
                    .Where(nv => nv.NguoiDung!.VaiTro == "QuanLy" || nv.NguoiDung!.VaiTro == "Admin")
                    .Select(nv => new SelectListItem
                    {
                        Value = nv.MaNhanVien,
                        Text = nv.HoTen
                    }).ToListAsync();
                return View();
            }
        }

        // GET: Admin/NhanVien/Edit/5
        public async Task<IActionResult> Edit(string? id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var nhanVien = await _context.NhanViens
                .Include(n => n.NguoiDung)
                .Include(n => n.QuanLy)
                .FirstOrDefaultAsync(n => n.MaNhanVien == id);

            if (nhanVien == null) return NotFound();

            await LoadDanhSachQuanLy(id);
            return View(nhanVien);
        }

        // HÀM HỖ TRỢ
        private async Task LoadDanhSachQuanLy(string? currentId = null)
        {
            var query = _context.NhanViens
                .Include(n => n.NguoiDung)
                .AsQueryable();

            if (!string.IsNullOrEmpty(currentId))
                query = query.Where(n => n.MaNhanVien != currentId);

            ViewBag.DanhSachQuanLy = await query
                .Where(n => n.NguoiDung!.VaiTro == "QuanLy" || n.NguoiDung!.VaiTro == "Admin")
                .Select(n => new SelectListItem
                {
                    Value = n.MaNhanVien,
                    Text = n.HoTen + " (" + n.NguoiDung!.VaiTro + ")"
                })
                .ToListAsync();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id,string HoTen,string Email,string MatKhau,string? SDT,DateTime? NgaySinh,string? GioiTinh,string? DiaChi,string VaiTro,bool TrangThai, string? MaQuanLy,IFormFile? Avatar)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var nhanVienDb = await _context.NhanViens
                .Include(n => n.NguoiDung)
                .Include(n => n.QuanLy)
                .FirstOrDefaultAsync(n => n.MaNhanVien == id);

            if (nhanVienDb == null || nhanVienDb.NguoiDung == null)
                return NotFound();

            try
            {
                // === 1. CẬP NHẬT AVATAR ===
                if (Avatar != null && Avatar.Length > 0)
                {
                    var folder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "nhanvien");
                    Directory.CreateDirectory(folder);
                    var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(Avatar.FileName);
                    var path = Path.Combine(folder, fileName);
                    using var stream = new FileStream(path, FileMode.Create);
                    await Avatar.CopyToAsync(stream);

                    // Xóa ảnh cũ
                    if (!string.IsNullOrEmpty(nhanVienDb.HinhAnh) && nhanVienDb.HinhAnh != "default-avatar.png")
                    {
                        var oldPath = Path.Combine(folder, nhanVienDb.HinhAnh);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }
                    nhanVienDb.HinhAnh = fileName;
                }

                // === 2. CẬP NHẬT EMAIL ===
                if (!string.IsNullOrWhiteSpace(Email) && Email.Trim() != nhanVienDb.NguoiDung.Email)
                {
                    if (!new EmailAddressAttribute().IsValid(Email))
                    {
                        ModelState.AddModelError("Email", "Email không hợp lệ!");
                    }
                    else if (await _context.NguoiDungs.AnyAsync(u => u.Email == Email.Trim() && u.MaNguoiDung != nhanVienDb.MaNguoiDung))
                    {
                        ModelState.AddModelError("Email", "Email này đã được sử dụng bởi tài khoản khác!");
                    }
                    else
                    {
                        nhanVienDb.NguoiDung.Email = Email.Trim();
                    }
                }

                // === 3. CẬP NHẬT MẬT KHẨU ===
                if (!string.IsNullOrWhiteSpace(MatKhau))
                {
                    if (MatKhau.Length < 6)
                        ModelState.AddModelError("MatKhau", "Mật khẩu phải từ 6 ký tự trở lên!");
                    else
                        nhanVienDb.NguoiDung.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(MatKhau);
                }

                // === 4. CẬP NHẬT CÁC TRƯỜNG KHÁC ===
                if (!string.IsNullOrWhiteSpace(HoTen))
                    nhanVienDb.HoTen = HoTen.Trim();

                if (SDT != null)
                    nhanVienDb.SDT = SDT.Trim();

                if (NgaySinh.HasValue)
                    nhanVienDb.NgaySinh = NgaySinh.Value;

                if (!string.IsNullOrWhiteSpace(GioiTinh))
                    nhanVienDb.GioiTinh = GioiTinh;

                if (DiaChi != null)
                    nhanVienDb.DiaChi = DiaChi.Trim();

                nhanVienDb.MaQuanLy = string.IsNullOrWhiteSpace(MaQuanLy) ? null : MaQuanLy;

                nhanVienDb.NguoiDung.VaiTro = VaiTro;
                nhanVienDb.NguoiDung.TrangThai = TrangThai;

                // === KIỂM TRA LỖI TRƯỚC KHI LƯU ===
                if (!ModelState.IsValid)
                {
                    await LoadDanhSachQuanLy(id);
                    return View(nhanVienDb);
                }

                // === LƯU VÀO DATABASE – ĐOẠN NÀY BOSS THIẾU ===
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Cập nhật nhân viên \"{nhanVienDb.HoTen}\" thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi hệ thống: " + ex.GetBaseException().Message);

                await LoadDanhSachQuanLy(id);
                return View(nhanVienDb);
            }
        }

        // Hàm hỗ trợ
        private async Task<List<SelectListItem>> LayDanhSachQuanLy(string currentId)
        {
            return await _context.NhanViens
                .Where(n => n.MaNhanVien != currentId && (n.NguoiDung!.VaiTro == "QuanLy" || n.NguoiDung!.VaiTro == "Admin"))
                .Select(n => new SelectListItem
                {
                    Value = n.MaNhanVien,
                    Text = n.HoTen + " (" + n.NguoiDung!.VaiTro + ")"
                })
                .ToListAsync();
        }

        // GET: Admin/NhanVien/Delete/5
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();

            var nhanVien = await _context.NhanViens
                .Include(n => n.NguoiDung)
                .FirstOrDefaultAsync(n => n.MaNhanVien == id);

            if (nhanVien == null) return NotFound();

            return View(nhanVien);
        }

        // POST: Admin/NhanVien/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var nhanVien = await _context.NhanViens.FindAsync(id);
            if (nhanVien != null)
            {
                // Xóa NguoiDung liên quan
                var nguoiDung = await _context.NguoiDungs.FindAsync(nhanVien.MaNguoiDung);
                if (nguoiDung != null)
                    _context.NguoiDungs.Remove(nguoiDung);

                _context.NhanViens.Remove(nhanVien);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool NhanVienExists(string id)
        {
            return _context.NhanViens.Any(e => e.MaNhanVien == id);
        }
    }
}
