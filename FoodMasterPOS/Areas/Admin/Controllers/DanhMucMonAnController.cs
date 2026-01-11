using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DanhMucMonAnController : Controller
    {
        private readonly FoodMasterContext _context;
        public DanhMucMonAnController(FoodMasterContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var danhMucMonAns = await _context.DanhMucMonAns
                .Include(d => d.MonAns)
                .ToListAsync();
            return View(danhMucMonAns);
        }

        // GET: Admin/DanhMucMonAn
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/DanhMucMonAn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(string tenDanhMuc)
        {
            if (string.IsNullOrWhiteSpace(tenDanhMuc))
                return Json(new { success = false, message = "Tên danh mục không được để trống!" });

            bool exists = await _context.DanhMucMonAns
                .AnyAsync(dm => dm.TenDanhMuc.ToLower() == tenDanhMuc.Trim().ToLower());

            if (exists)
                return Json(new { success = false, message = "Tên danh mục đã tồn tại." });

            var dm = new DanhMucMonAn
            {
                TenDanhMuc = tenDanhMuc,
                TrangThai = true,
                MaDanhMuc = "DM00" + (await _context.DanhMucMonAns.CountAsync() + 1),
            };
            _context.DanhMucMonAns.Add(dm);
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                maDanhMuc = dm.MaDanhMuc,
                tenDanhMuc = dm.TenDanhMuc
            });
        }

        // GET: Admin/DanhMucMonAn/Edit/{maDanhMuc}
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var dm = await _context.DanhMucMonAns.FindAsync(id);
            if (dm == null)
                return NotFound();

            return View(dm);
        }

        // POST: Admin/DanhMucMonAn/Edit/{maDanhMuc}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string maDanhMuc, string tenDanhMuc, bool trangThai)
        {
            if (string.IsNullOrWhiteSpace(tenDanhMuc))
                return Json(new { success = false, message = "Tên danh mục không được để trống!" });

            var dm = await _context.DanhMucMonAns.FirstOrDefaultAsync(d => d.MaDanhMuc == maDanhMuc);
            if (dm == null)
                return Json(new { success = false, message = "Danh mục không tồn tại!" });

            bool exists = await _context.DanhMucMonAns
                .AnyAsync(d => d.TenDanhMuc.ToLower() == tenDanhMuc.Trim().ToLower()
                            && d.MaDanhMuc != maDanhMuc);

            if (exists)
                return Json(new { success = false, message = "Tên danh mục đã tồn tại." });

            // ⬅⬅⬅ CẬP NHẬT TRẠNG THÁI
            dm.TenDanhMuc = tenDanhMuc.Trim();
            dm.TrangThai = trangThai;

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                maDanhMuc = dm.MaDanhMuc,
                tenDanhMuc = dm.TenDanhMuc,
                trangThai = dm.TrangThai
            });
        }

        // DELETE: Admin/DanhMucMonAn/Delete/{maDanhMuc}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string maDanhMuc)
        {
            if (string.IsNullOrEmpty(maDanhMuc))
                return Json(new { success = false, message = "Mã danh mục không hợp lệ!" });

            var dm = await _context.DanhMucMonAns
                        .FirstOrDefaultAsync(d => d.MaDanhMuc == maDanhMuc);

            if (dm == null)
                return Json(new { success = false, message = "Danh mục không tồn tại!" });

            // Nếu có ràng buộc (sản phẩm thuộc danh mục) thì kiểm tra thêm:
            bool hasProducts = await _context.MonAns.AnyAsync(m => m.MaDanhMuc == maDanhMuc);
            if (hasProducts)
                return Json(new { success = false, message = "Không thể xóa! Danh mục đang có món ăn." });

            _context.DanhMucMonAns.Remove(dm);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message ="Xóa danh mục thành công" });
        }

    }
}
