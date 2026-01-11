using FoodMasterPOS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodMasterPOS.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly FoodMasterContext _context;
        public DashboardController(FoodMasterContext context)
        {
            _context = context;
        }
        //public IActionResult Index()
        //{
        //    var today = DateTime.Today;
        //    var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

        //    ViewBag.DoanhThu = _context.HoaDons
        //        .Where(x => x.TrangThai == "DaThanhToan" && x.NgayLap.Date == today)
        //        .Sum(x => (decimal?)x.TongTien - x.TienGiam) ?? 0;

        //    ViewBag.DoanhThuThang = _context.HoaDons
        //        .Where(x => x.TrangThai == "DaThanhToan" && x.NgayLap >= firstDayOfMonth )
        //        .Sum(x => (decimal?)x.TongTien - x.TienGiam) ?? 0;

        //    ViewBag.SoHoaDon = _context.HoaDons
        //        .Count(x => x.NgayLap.Date == today);

        //    ViewBag.HoaDonDangOder = _context.HoaDons
        //        .Count(x => x.TrangThai == "DangOder");

        //    ViewBag.TopoMonBan = _context.ChiTietHDs
        //        .Include(x => x.MonAn)
        //        .GroupBy(x => new { x.MaMonAn, x.MonAn.TenMonAn })
        //        .Select(g => new
        //        {
        //            TenMon = g.Key.TenMonAn,
        //            SoLuong = g.Sum(x => x.SoLuong)
        //        })
        //        .OrderByDescending(x => x.SoLuong)
        //        .Take(5)
        //        .ToList();
        //    return View();
        //}

        public IActionResult Index()
        {
            var today = DateTime.Today;
            var denNgay = today.AddDays(1).AddTicks(-1);

            return LoadDashboard(today, denNgay);
        }

        [HttpGet]
        public IActionResult Filter(DateTime tuNgay, DateTime denNgay)
        {
            denNgay = denNgay.AddDays(1).AddTicks(-1);
            return LoadDashboard(tuNgay, denNgay);
        }

        private IActionResult LoadDashboard(DateTime tuNgay, DateTime denNgay)
        {
            ViewBag.TuNgay = tuNgay.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay.ToString("yyyy-MM-dd");

            // DOANH THU
            ViewBag.DoanhThu = _context.HoaDons
                .Where(x => x.TrangThai == "DaThanhToan"
                         && x.NgayLap >= tuNgay
                         && x.NgayLap <= denNgay)
                .Sum(x => (decimal?)x.TongTien - x.TienGiam) ?? 0;

            // DOANH THU THÁNG
            var firstDayOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            ViewBag.DoanhThuThang = _context.HoaDons
                .Where(x => x.TrangThai == "DaThanhToan"
                         && x.NgayLap >= firstDayOfMonth)
                .Sum(x => (decimal?)x.TongTien - x.TienGiam) ?? 0;

            // SỐ HÓA ĐƠN
            ViewBag.SoHoaDon = _context.HoaDons
                .Where(x => x.TrangThai == "DaThanhToan")
                .Count(x => x.NgayLap >= tuNgay && x.NgayLap <= denNgay);

            // HÓA ĐƠN ĐANG ORDER
            ViewBag.HoaDonDangOder = _context.HoaDons
                .Count(x => x.TrangThai == "DangPhucVu");

            // TOP MÓN BÁN CHẠY
            ViewBag.TopoMonBan = _context.ChiTietHDs
                .Include(x => x.MonAn)
                .Where(x => x.HoaDon.TrangThai == "DaThanhToan"
                         && x.HoaDon.NgayLap >= tuNgay
                         && x.HoaDon.NgayLap <= denNgay)
                .GroupBy(x => new { x.MaMonAn, x.MonAn.TenMonAn })
                .Select(g => new
                {
                    TenMon = g.Key.TenMonAn,
                    SoLuong = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(5)
                .ToList();

            return View("Index");
        }

        [HttpGet]
        public IActionResult GetRevenueChart(DateTime tuNgay, DateTime denNgay)
        {
            denNgay = denNgay.AddDays(1).AddTicks(-1);

            var data = _context.HoaDons
                .Where(x => x.TrangThai == "DaThanhToan"
                         && x.NgayLap >= tuNgay
                         && x.NgayLap <= denNgay)
                .GroupBy(x => x.NgayLap.Date)
                .Select(g => new
                {
                    Ngay = g.Key,
                    DoanhThu = g.Sum(x => x.TongTien - x.TienGiam)
                })
                .OrderBy(x => x.Ngay)
                .ToList();

            return Json(new
            {
                labels = data.Select(x => x.Ngay.ToString("dd/MM")).ToList(),
                values = data.Select(x => x.DoanhThu).ToList()
            });
        }

        [HttpGet]
        public IActionResult GetDashboardData(DateTime tuNgay, DateTime denNgay)
        {
            denNgay = denNgay.AddDays(1).AddTicks(-1);

            // Doanh thu và số hóa đơn
            var doanhThu = _context.HoaDons
                .Where(x => x.TrangThai == "DaThanhToan" && x.NgayLap >= tuNgay && x.NgayLap <= denNgay)
                .Sum(x => (decimal?)x.TongTien - x.TienGiam) ?? 0;

            var soHoaDon = _context.HoaDons
                .Count(x => x.TrangThai == "DaThanhToan" && x.NgayLap >= tuNgay && x.NgayLap <= denNgay);

            var hoaDonDangOder = _context.HoaDons
                .Count(x => x.TrangThai == "DangPhucVu");

            // Chart
            var chartData = _context.HoaDons
                .Where(x => x.TrangThai == "DaThanhToan" && x.NgayLap >= tuNgay && x.NgayLap <= denNgay)
                .GroupBy(x => x.NgayLap.Date)
                .Select(g => new { Ngay = g.Key, DoanhThu = g.Sum(x => x.TongTien - x.TienGiam) })
                .OrderBy(x => x.Ngay)
                .ToList();

            var topMon = _context.ChiTietHDs
    .Include(c => c.HoaDon)
    .Include(c => c.MonAn)
    .Where(c => c.HoaDon.TrangThai == "DaThanhToan"
                && c.HoaDon.NgayLap >= tuNgay
                && c.HoaDon.NgayLap <= denNgay)
    .GroupBy(c => new { c.MaMonAn, c.MonAn.TenMonAn })
    .Select(g => new {
        TenMon = g.Key.TenMonAn,
        SoLuong = g.Sum(x => x.SoLuong)
    })
    .OrderByDescending(x => x.SoLuong)
    .Take(5)
    .ToList();


            // Doanh thu tháng hiện tại
            var firstDayOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var doanhThuThang = _context.HoaDons
                .Where(x => x.TrangThai == "DaThanhToan" && x.NgayLap >= firstDayOfMonth)
                .Sum(x => (decimal?)x.TongTien - x.TienGiam) ?? 0;

            return Json(new
            {
                doanhThu,
                soHoaDon,
                hoaDonDangOder,
                doanhThuThang,
                chartLabels = chartData.Select(x => x.Ngay.ToString("dd/MM")).ToList(),
                chartValues = chartData.Select(x => x.DoanhThu).ToList(),
                topMon = topMon.Select(x => new { TenMon = x.TenMon, SoLuong = x.SoLuong }).ToList()
            });

        }

    }
}
