using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodMasterPOS.Controllers
{
    public class POSController : Controller
    {
        private readonly FoodMasterContext _context;

        public POSController(FoodMasterContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Bans = _context.Bans.ToList();
            return View();
        }

        //public IActionResult Order(string maBan)
        //{
        //    var hoaDon = _context.HoaDons
        //        .Include(x => x.ChiTietHDs)
        //        .ThenInclude(x => x.MonAn)
        //        .FirstOrDefault(x =>
        //            x.MaBan == maBan &&
        //            x.TrangThai == "DangPhucVu");

        //    if (hoaDon == null)
        //    {
        //        hoaDon = new HoaDon
        //        {
        //            MaHoaDon = Guid.NewGuid().ToString("N")[..8],
        //            MaBan = maBan,
        //            TrangThai = "DangPhucVu",
        //            NgayLap = DateTime.Now
        //        };

        //        _context.HoaDons.Add(hoaDon);

        //        var ban = _context.Bans.First(x => x.MaBan == maBan);
        //        ban.TrangThai = "DangPhucVu";

        //        _context.SaveChanges();
        //    }

        //    ViewBag.MonAns = _context.MonAns.Where(x => x.TrangThai).ToList();
        //    ViewBag.OrderTams = _context.OrderTam
        //        .Where(x => x.MaBan == maBan)
        //        .ToList();

        //    return View(hoaDon);
        //}

        public IActionResult Order(string maBan, string? maDanhMuc)
        {
            var hoaDon = _context.HoaDons
                .Include(x => x.ChiTietHDs)
                .ThenInclude(x => x.MonAn)
                .FirstOrDefault(x =>
                    x.MaBan == maBan &&
                    x.TrangThai == "DangPhucVu");

            if (hoaDon == null)
            {
                string maHoaDon = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
                hoaDon = new HoaDon
                {
                    MaHoaDon = maHoaDon,
                    MaBan = maBan,
                    TrangThai = "DangPhucVu",
                    NgayLap = DateTime.Now
                };

                _context.HoaDons.Add(hoaDon);

                var ban = _context.Bans.First(x => x.MaBan == maBan);
                ban.TrangThai = "DangPhucVu";

                _context.SaveChanges();
            }

            // ===== DANH MỤC =====
            ViewBag.DanhMucs = _context.DanhMucMonAns.ToList();
            ViewBag.MaDanhMuc = maDanhMuc;

            // ===== MÓN ĂN =====
            var monAns = _context.MonAns
                .Where(x => x.TrangThai);

            if (!string.IsNullOrEmpty(maDanhMuc))
            {
                monAns = monAns.Where(x => x.MaDanhMuc == maDanhMuc);
            }

            ViewBag.MonAns = monAns.ToList();

            // ===== ORDER TẠM =====
            ViewBag.OrderTams = _context.OrderTam
                .Where(x => x.MaBan == maBan)
                .ToList();

            return View(hoaDon);
        }

        public IActionResult OpenTable(string maBan)
        {
            // tìm bàn
            var ban = _context.Bans.FirstOrDefault(x => x.MaBan == maBan);
            if (ban == null)
                return NotFound();

            // nếu bàn đang trống → mở bàn
            if (ban.TrangThai == "Trong")
            {
                string maHoaDon = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
                var hoaDon = new HoaDon
                {
                    MaHoaDon = maHoaDon,
                    MaBan = maBan,
                    TrangThai = "DangPhucVu",
                    NgayLap = DateTime.Now
                };

                _context.HoaDons.Add(hoaDon);

                ban.TrangThai = "DangPhucVu";

                _context.SaveChanges();
            }

            // chuyển sang màn hình order
            return RedirectToAction("Order", new { maBan });
        }

        [HttpPost]
        public IActionResult AddMonTam(string maBan, string maMonAn)
        {
            var mon = _context.MonAns.Find(maMonAn);

            var orderTam = _context.OrderTam
                .FirstOrDefault(x => x.MaBan == maBan && x.MaMonAn == maMonAn);

            if (orderTam == null)
            {
                _context.OrderTam.Add(new OrderTam
                {
                    MaBan = maBan,
                    MaMonAn = maMonAn,
                    TenMonAn = mon!.TenMonAn,
                    Gia = mon.GiaBan,
                    SoLuong = 1
                });
            }
            else
            {
                orderTam.SoLuong++;
            }

            _context.SaveChanges();
            return RedirectToAction("Order", new { maBan });
        }

        [HttpPost]
        public IActionResult XacNhanGoiMon(string maBan)
        {
            using var tran = _context.Database.BeginTransaction();

            try
            {
                var hoaDon = _context.HoaDons
                    .Include(x => x.ChiTietHDs)
                    .First(x => x.MaBan == maBan && x.TrangThai == "DangPhucVu");

                var orderTams = _context.OrderTam
                    .Where(x => x.MaBan == maBan)
                    .ToList();

                foreach (var ot in orderTams)
                {
                    var ct = hoaDon.ChiTietHDs
                        .FirstOrDefault(x => x.MaMonAn == ot.MaMonAn);

                    if (ct == null)
                    {
                        hoaDon.ChiTietHDs.Add(new ChiTietHD
                        {
                            MaHoaDon = hoaDon.MaHoaDon,
                            MaMonAn = ot.MaMonAn,
                            SoLuong = ot.SoLuong,
                            ThanhTien = ot.Gia * ot.SoLuong
                        });
                    }
                    else
                    {
                        ct.SoLuong += ot.SoLuong;
                        ct.ThanhTien += ot.Gia * ot.SoLuong;
                    }
                }

                hoaDon.TongTien = hoaDon.ChiTietHDs.Sum(x => x.ThanhTien);

                _context.OrderTam.RemoveRange(orderTams);
                _context.SaveChanges();

                tran.Commit();
                return RedirectToAction("Order", new { maBan });
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }


        [HttpPost]
        public IActionResult GiamSoLuongMonTam(string maBan, string maMonAn)
        {
            var monTam = _context.OrderTam
                .FirstOrDefault(x => x.MaBan == maBan && x.MaMonAn == maMonAn);

            if (monTam == null)
                return RedirectToAction("Order", new { maBan });

            if (monTam.SoLuong > 1)
            {
                monTam.SoLuong -= 1;
                _context.OrderTam.Update(monTam);
            }
            else
            {
                _context.OrderTam.Remove(monTam);
            }

            _context.SaveChanges();

            return RedirectToAction("Order", new { maBan });
        }

        [HttpGet]
        public IActionResult SearchMonAn(string maBan, string? maDanhMuc, string? keyword)
        {
            // ===== LẤY HÓA ĐƠN ĐANG PHỤC VỤ =====
            var hoaDon = _context.HoaDons
                .Include(x => x.ChiTietHDs)
                .ThenInclude(x => x.MonAn)
                .FirstOrDefault(x =>
                    x.MaBan == maBan &&
                    x.TrangThai == "DangPhucVu");

            if (hoaDon == null)
            {
                return RedirectToAction("Order", new { maBan });
            }

            // ===== LỌC + TÌM KIẾM MÓN =====
            var monAns = _context.MonAns
                .Where(x => x.TrangThai);

            if (!string.IsNullOrEmpty(maDanhMuc))
            {
                monAns = monAns.Where(x => x.MaDanhMuc == maDanhMuc);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                monAns = monAns.Where(x =>
                    x.TenMonAn.Contains(keyword));
            }

            // ===== VIEWBAG =====
            ViewBag.MonAns = monAns.ToList();
            ViewBag.DanhMucs = _context.DanhMucMonAns.ToList();
            ViewBag.MaDanhMuc = maDanhMuc;
            ViewBag.Keyword = keyword;

            ViewBag.OrderTams = _context.OrderTam
                .Where(x => x.MaBan == maBan)
                .ToList();

            return View("Order", hoaDon);
        }

    }
}
