using Microsoft.AspNetCore.Mvc;
using TravelDataAccess.Models;

namespace TravelDataAccess.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbtravelCenterContext _context;

        public AccountController(DbtravelCenterContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string code, string password)
        {
            // Kiểm tra đăng nhập bằng Code và Password
            var user = _context.Customers.FirstOrDefault(c => c.Code == code && c.Password == password);

            if (user != null)
            {
                // Lưu ID khách hàng vào Session
                HttpContext.Session.SetInt32("CustID", user.CustomerId);
                HttpContext.Session.SetString("CustName", user.FullName);
                return RedirectToAction("Index", "Trip");
            }

            ViewBag.Error = "Mã đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}