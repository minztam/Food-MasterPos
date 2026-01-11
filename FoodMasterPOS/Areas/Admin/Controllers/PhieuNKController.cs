using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PhieuNKController : Controller
    {
        private readonly FoodMasterContext _context;
        public PhieuNKController(FoodMasterContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var phieuNKs = await _context.PhieuNKs
                .Include(p => p.NhanVien)
                .ToListAsync();

            return View(phieuNKs);
        }

        public IActionResult Create()
        {
            ViewBag.NguyenLieu = _context.NguyenLieus.ToList();
            ViewBag.NhanVien = _context.NhanViens.ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
     string maNhanVien,
     List<string> maNguyenLieu,
     List<decimal> soLuong,
     List<string> donGia)
        {
            if (string.IsNullOrEmpty(maNhanVien) || maNguyenLieu.Count == 0)
                return BadRequest("Dữ liệu không hợp lệ");

            using var tran = await _context.Database.BeginTransactionAsync();

            try
            {
                string maPhieuNK = $"PNK-{DateTime.Now:yyyyMMddHHmmss}";

                var phieu = new PhieuNK
                {
                    MaPhieuNK = maPhieuNK,
                    MaNhanVien = maNhanVien,
                    NgayNhap = DateTime.Now
                };

                _context.PhieuNKs.Add(phieu);

                decimal tongTien = 0;

                for (int i = 0; i < maNguyenLieu.Count; i++)
                {
                    decimal donGiaValue = decimal.Parse(
                        donGia[i].Replace(".", "")
                    );

                    decimal thanhTien = soLuong[i] * donGiaValue;
                    tongTien += thanhTien;

                    _context.ChiTietNKs.Add(new ChiTietNK
                    {
                        MaPhieuNK = maPhieuNK,
                        MaNguyenLieu = maNguyenLieu[i],
                        SoLuong = soLuong[i],
                        DonGia = donGiaValue,
                        ThanhTien = thanhTien
                    });

                    var kho = await _context.Khos
                        .FirstOrDefaultAsync(k => k.MaNguyenLieu == maNguyenLieu[i]);

                    if (kho == null)
                    {
                        _context.Khos.Add(new Kho
                        {
                            MaNguyenLieu = maNguyenLieu[i],
                            SoLuongTon = soLuong[i]
                        });
                    }
                    else
                    {
                        kho.SoLuongTon += soLuong[i];
                    }
                }

                phieu.TongTien = tongTien;

                await _context.SaveChangesAsync();
                await tran.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await tran.RollbackAsync();
                throw;
            }
        }
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var phieu = await _context.PhieuNKs
                .Include(p => p.NhanVien)
                .Include(p => p.ChiTietNKs)
                    .ThenInclude(ct => ct.NguyenLieu)
                .FirstOrDefaultAsync(p => p.MaPhieuNK == id);

            if (phieu == null)
                return NotFound();

            return View(phieu);
        }

    }
}
