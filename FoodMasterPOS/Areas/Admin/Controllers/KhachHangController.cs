using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class KhachHangController : Controller
    {
        private readonly FoodMasterContext _context;

        public KhachHangController(FoodMasterContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(
    string? keyword,
    int page = 1,
    int pageSize = 10)
        {
            var query = _context.KhachHangs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.TenKhachHang.Contains(keyword) ||
                    x.SDT!.Contains(keyword));
            }

            int totalItems = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.NgayThamGia)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(data);
        }

        public IActionResult CheckByPhone(string sdt)
        {
            if(string.IsNullOrWhiteSpace(sdt))
                return Json(new { success = false });

            var kh = _context.KhachHangs.FirstOrDefault(x => x.SDT == sdt);

            if(kh == null)
            {
                return Json(new { success = false });
            }

            return Json(new
            {
                success = true,
                maKhachHang = kh.MaKhachHang,
                tenKhachHang = kh.TenKhachHang,
                diem = kh.DiemTichLuy
            });
        }

        public IActionResult Create(string? sdt)
        {
            var model = new KhachHang
            {
                SDT = sdt
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string tenKH, string sdt)
        {
            var model = new KhachHang
            {
                TenKhachHang = tenKH,
                SDT = sdt
            };

            if (string.IsNullOrWhiteSpace(model.TenKhachHang))
            {
                ModelState.AddModelError(nameof(model.TenKhachHang),
                    "Tên khách hàng không được để trống");
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.SDT))
            {
                bool exist = await _context.KhachHangs
                    .AnyAsync(x => x.SDT == model.SDT);

                if (exist)
                {
                    ModelState.AddModelError(nameof(model.SDT),
                        "Số điện thoại đã tồn tại");
                    return View(model);
                }
            }

            model.MaKhachHang = "KH" + DateTime.Now.Ticks;
            model.NgayThamGia = DateTime.Now;
            model.DiemTichLuy = 0;

            _context.KhachHangs.Add(model);
            await _context.SaveChangesAsync();

            //TempData["Success"] = "Đăng ký khách hàng thành công";
            //return RedirectToAction("Index");

            // Sau khi SaveChangesAsync()
            ViewBag.ShowToast = true;
            ViewBag.ToastMessage = "Đăng ký khách hàng thành công";

            // Reset form (tuỳ nghiệp vụ)
            return RedirectToAction("Index", new { toast = "success" });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var khachHang = await _context.KhachHangs
                .FirstOrDefaultAsync(x => x.MaKhachHang == id);

            if (khachHang == null)
                return NotFound();

            return View(khachHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string tenKhachHang)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var kh = await _context.KhachHangs
                .FirstOrDefaultAsync(x => x.MaKhachHang == id);

            if (kh == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(tenKhachHang))
            {
                ModelState.AddModelError("", "Tên khách hàng không được để trống");
                return View(kh);
            }

            kh.TenKhachHang = tenKhachHang;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new
            {
                toast = "success",
                message = "Cập nhật thông tin khách hàng thành công"
            });
        }
        [HttpGet]
        public IActionResult GetBySDT(string sdt)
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
                tenKhachHang = kh.TenKhachHang
            });
        }

    }
}
