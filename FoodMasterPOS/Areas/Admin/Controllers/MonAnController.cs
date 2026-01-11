using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MonAnController : Controller
    {
        private readonly FoodMasterContext _context;
        private readonly IWebHostEnvironment _env;
        public MonAnController(FoodMasterContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index(string search = "", string danhMuc = "", string trangThai = "")
        {
            var query = _context.MonAns
                .Include(m => m.DanhMuc)
                .AsQueryable();

            // Filter theo tên
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(m => m.TenMonAn.Contains(search));
            }

            // Filter theo danh mục
            if (!string.IsNullOrEmpty(danhMuc))
            {
                query = query.Where(m => m.DanhMuc.TenDanhMuc == danhMuc);
            }

            // Filter theo trạng thái
            if (!string.IsNullOrEmpty(trangThai))
            {
                bool tt = trangThai == "true";
                query = query.Where(m => m.TrangThai == tt);
            }

            var monAns = await query.OrderBy(m => m.MaMonAn).ToListAsync();

            // Danh mục dùng cho filter select
            ViewBag.DanhMucList = _context.DanhMucMonAns
                .Select(dm => new SelectListItem { Text = dm.TenDanhMuc, Value = dm.TenDanhMuc })
                .ToList();

            return View(monAns);
        }

        // GET: Admin/MonAn/Create
        public IActionResult Create()
        {
            ViewBag.DanhMucList = new SelectList(
                _context.DanhMucMonAns.Where(x => x.TrangThai == true),
                "MaDanhMuc",
                "TenDanhMuc"
            );
            return View();
        }


        // POST: Admin/MonAn/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string tenMonAn, decimal giBan, string moTa, bool trangThai, string maDanhMuc, IFormFile? anh)
        {
            if (string.IsNullOrEmpty(tenMonAn) || giBan <= 0 || string.IsNullOrEmpty(maDanhMuc))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin!" });
            }
            if(tenMonAn == _context.MonAns.FirstOrDefault(m => m.TenMonAn.ToLower() == tenMonAn.Trim().ToLower())?.TenMonAn)
            {
                return Json(new { success = false, message = "Tên món ăn đã tồn tại!" });
            }

            // Lấy tất cả MaMonAn về memory trước
            var allMaMonAn = await _context.MonAns
                .Select(m => m.MaMonAn)
                .ToListAsync();

            // Tách số từ chuỗi và tìm max
            int maxNumber = allMaMonAn
                .Select(ma =>
                {
                    var digits = new string(ma.Where(char.IsDigit).ToArray());
                    return string.IsNullOrEmpty(digits) ? 0 : int.Parse(digits);
                })
                .DefaultIfEmpty(0)
                .Max();

            // Tạo mã mới
            string newMaMonAn = "MA" + (maxNumber + 1).ToString("D3");

            // Khởi tạo model
            MonAn model = new MonAn
            {
                MaMonAn = newMaMonAn,
                TenMonAn = tenMonAn,
                GiaBan = giBan,
                MoTa = moTa,
                TrangThai = trangThai,
                MaDanhMuc = maDanhMuc
            };

            // Xử lý hình ảnh
            if (anh != null && anh.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads/monan");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = $"{model.MaMonAn}_{Path.GetFileName(anh.FileName)}";
                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await anh.CopyToAsync(stream);
                }

                model.HinhAnh = fileName;
            }

            _context.MonAns.Add(model);
            await _context.SaveChangesAsync();

            // Trả JSON khi thành công
            return Json(new { success = true, message = "Thêm món ăn thành công!", redirectUrl = Url.Action("Index", "MonAn", new { area = "Admin" }) });
        }

        // GET: Admin/MonAn/Edit/MA001
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var monAn = await _context.MonAns.FindAsync(id);
            if (monAn == null)
                return NotFound();

            // Danh mục để select
            ViewBag.DanhMucList = new SelectList(
                _context.DanhMucMonAns.Where(x => x.TrangThai == true),
                "MaDanhMuc",
                "TenDanhMuc",
                monAn.MaDanhMuc
            );

            ViewBag.NguyenLieuList = _context.NguyenLieus.ToList();

            return View(monAn);
        }

        // POST: Admin/MonAn/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string maMonAn, string tenMonAn, decimal giBan, string moTa, bool trangThai, string maDanhMuc, IFormFile? anh)
        {
            if (string.IsNullOrEmpty(tenMonAn) || giBan <= 0 || string.IsNullOrEmpty(maDanhMuc))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin!" });
            }

            var model = await _context.MonAns.FindAsync(maMonAn);
            if (model == null)
                return Json(new { success = false, message = "Món ăn không tồn tại!" });

            model.TenMonAn = tenMonAn;
            model.GiaBan = giBan;
            model.MoTa = moTa;
            model.TrangThai = trangThai;
            model.MaDanhMuc = maDanhMuc;

            // Xử lý ảnh mới
            if (anh != null && anh.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads/monan");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = $"{model.MaMonAn}_{Path.GetFileName(anh.FileName)}";
                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await anh.CopyToAsync(stream);
                }

                model.HinhAnh = fileName;
            }

            _context.MonAns.Update(model);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Cập nhật món ăn thành công!", redirectUrl = Url.Action("Index", "MonAn", new { area = "Admin" }) });
        }

        // DELETE: Admin/MonAn/Delete/MA001
        [HttpPost]
        public async Task<IActionResult> Delete(string maMonAn)
        {
            if (string.IsNullOrEmpty(maMonAn))
                return Json(new { success = false, message = "Mã món ăn không hợp lệ!" });

            try
            {
                var monAn = await _context.MonAns.FindAsync(maMonAn);
                if (monAn == null)
                    return Json(new { success = false, message = "Món ăn không tồn tại!" });

                // Xóa file ảnh nếu có
                if (!string.IsNullOrEmpty(monAn.HinhAnh))
                {
                    var filePath = Path.Combine(_env.WebRootPath, "uploads/monan", monAn.HinhAnh);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.MonAns.Remove(monAn);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Xóa món ăn thành công!"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Xóa thất bại: " + ex.Message });
            }
        }


    }
}
