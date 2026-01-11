using FoodMasterPOS.Data;
using Microsoft.AspNetCore.Mvc;

namespace FoodMasterPOS.Controllers
{
    public class AuthController : Controller
    {
        private readonly FoodMasterContext _context;
        public AuthController(FoodMasterContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


    }
}
