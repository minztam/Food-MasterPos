using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CongThucController : Controller
    {
        private readonly FoodMasterContext _context;
        public CongThucController(FoodMasterContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string maMonAn)
        {
            var data = await _context.CongThucs
               .Include(x => x.NguyenLieu)
               .Where(x => x.MaMonAn == maMonAn)
               .ToListAsync();

            foreach (var c in data)
                Console.WriteLine($"CT: {c.MaNguyenLieu} - {c.NguyenLieu?.TenNguyenLieu}");

            return Json(new
            {
                success = true,
                message = "Nguyên liệu trong công thức!",
                data = data.Select(x => new
                {
                    x.MaMonAn,
                    x.MaNguyenLieu,
                    TenNguyenLieu = x.NguyenLieu.TenNguyenLieu,
                    DonViTinh = x.NguyenLieu.DonViTinh,
                    SoLuong = x.SoLuong
                })
            });

        }

        [HttpGet]
        public async Task<IActionResult> LoadCongThuc(string maMonAn)
        {
            var model = await _context.MonAns
                .Include(x => x.CongThucs)
                .FirstOrDefaultAsync(x => x.MaMonAn == maMonAn);

            ViewBag.NguyenLieuList = await _context.NguyenLieus.ToListAsync();

            return PartialView("_CongThucPartial", model);
        }

        // POST: Admin/CongThuc/Create
        [HttpPost]
        public async Task<IActionResult> Create(string maMonAn, string maNguyenLieu, decimal soLuong)
        {
            var exist = _context.CongThucs.Find(maMonAn, maNguyenLieu);

            if (exist != null)
                return Json (new { success = false, message = "Nguyên liệu đã tồn tại trong công thức!" });
            var tenNguyenLieu = await _context.NguyenLieus
                .Where(nl => nl.MaNguyenLieu == maNguyenLieu)
                .Select(nl => nl.TenNguyenLieu)
                .FirstOrDefaultAsync();
            if (tenNguyenLieu == null)
                return Json(new { success = false, message = "Vui lòng nhập tên nguyên liệu!" });
            if (soLuong <= 0)
                return Json(new { success = false, message = "Số lượng phải lớn hơn 0!" });
            var ct  = new CongThuc
            {
                MaMonAn = maMonAn,
                MaNguyenLieu = maNguyenLieu,
                SoLuong = soLuong
            };

            _context.CongThucs.Add(ct);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Thêm nguyên liệu vào công thức thành công!" });
        }

        // POST: Admin/CongThuc/Update
        [HttpPost]
        public async Task<IActionResult> Update(string maMonAn, string maNguyenLieu, decimal soLuong)
        {
            var ct = await _context.CongThucs.FindAsync(maMonAn, maNguyenLieu);

            if (ct == null)
                return Json(new { success = false, message = "Không tìm thấy nguyên liệu!" });

            ct.SoLuong = soLuong;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Cập nhật thành công!" });
        }

        // POST: Admin/CongThuc/Delete
        [HttpPost]
        public async Task<IActionResult> Delete(string maMonAn, string maNguyenLieu)
        {
            var ct = await _context.CongThucs.FindAsync(maMonAn, maNguyenLieu);

            if (ct == null)
                return Json(new { success = false, message = "Không tìm thấy nguyên liệu!" });

            _context.CongThucs.Remove(ct);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Xóa nguyên liệu thành công!" });
        }

    }
}
