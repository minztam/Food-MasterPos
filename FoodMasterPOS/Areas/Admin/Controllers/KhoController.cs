using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class KhoController : Controller
    {
        private readonly FoodMasterContext _context;
        public KhoController(FoodMasterContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var khos = await _context.Khos
                .Include(k => k.NguyenLieu)
                .ToListAsync();

            return View(khos);
        }


        public IActionResult Create()
        {
            ViewBag.NguyenLieu = _context.NguyenLieus.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string tenNguyenLieu)
        {
            if (string.IsNullOrWhiteSpace(tenNguyenLieu))
            {
                ModelState.AddModelError("TenNguyenLieu", "Vui lòng nhập tên nguyên liệu");
                return View();
            }

            var last = await _context.NguyenLieus
    .OrderByDescending(n => n.MaNguyenLieu)
    .Select(n => n.MaNguyenLieu)
    .FirstOrDefaultAsync();

            int next = last == null ? 1 : int.Parse(last.Substring(2)) + 1;
            var maNguyenLieu = $"NL{next:D3}";


            var nguyenLieu = new NguyenLieu
            {
                MaNguyenLieu = maNguyenLieu,
                TenNguyenLieu = tenNguyenLieu
            };

            var kho = new Kho
            {
                MaNguyenLieu = maNguyenLieu
                // SoLuongTon mặc định = 0
            };

            _context.NguyenLieus.Add(nguyenLieu);
            _context.Khos.Add(kho);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var nguyenLieu = await _context.NguyenLieus
                .FirstOrDefaultAsync(n => n.MaNguyenLieu == id);

            if (nguyenLieu == null)
                return NotFound();

            return View(nguyenLieu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string maNguyenLieu, string tenNguyenLieu)
        {
            if (string.IsNullOrWhiteSpace(maNguyenLieu))
                return NotFound();

            if (string.IsNullOrWhiteSpace(tenNguyenLieu))
            {
                ModelState.AddModelError("TenNguyenLieu", "Tên nguyên liệu không được để trống");

                var nguyenLieuError = await _context.NguyenLieus
                    .FirstOrDefaultAsync(n => n.MaNguyenLieu == maNguyenLieu);

                return View(nguyenLieuError);
            }

            var nguyenLieu = await _context.NguyenLieus
                .FirstOrDefaultAsync(n => n.MaNguyenLieu == maNguyenLieu);

            if (nguyenLieu == null)
                return NotFound();

            // CHỈ SỬA TÊN
            nguyenLieu.TenNguyenLieu = tenNguyenLieu;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return Json(new { success = false, message = "Id không hợp lệ" });

            var kho = await _context.Khos
                .Include(k => k.NguyenLieu)
                .FirstOrDefaultAsync(k => k.MaNguyenLieu == id);

            if (kho == null)
                return Json(new { success = false, message = "Không tìm thấy nguyên liệu" });

            _context.Khos.Remove(kho);

            if (kho.NguyenLieu != null)
                _context.NguyenLieus.Remove(kho.NguyenLieu);

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

    }
}
