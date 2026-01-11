using FoodMasterPOS.Data;
using FoodMasterPOS.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace FoodMasterPOS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly FoodMasterContext _context;
        public HomeController(FoodMasterContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity!.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

                if (User.IsInRole("NhanVien"))
                    return RedirectToAction("Index", "POS");
            }

            return View();
        }

        // POST: /
        [HttpPost]
        public async Task<IActionResult> Index(string email, string matKhau)
        {
            var user = _context.NguoiDungs
                .Include(x => x.NhanVien)
                .FirstOrDefault(x => x.Email == email && x.TrangThai);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(matKhau, user.MatKhauHash))
            {
                ViewBag.Error = "Email ho?c m?t kh?u không ?úng";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.MaNguoiDung),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.VaiTro),
                new Claim("TenNhanVien", user.NhanVien?.HoTen ?? ""),
                new Claim("HinhAnh", user.NhanVien?.HinhAnh ?? "default.png")
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            if (user.VaiTro == "Admin")
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            if (user.VaiTro == "NhanVien")
            {
                return RedirectToAction("Index", "POS");
            }

            // fallback
            await HttpContext.SignOutAsync();
            ViewBag.Error = "Tài kho?n không có quy?n truy c?p";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index");
        }
    }
}
