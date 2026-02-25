using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelDataAccess.Models;

namespace TravelDataAccess.Controllers
{
    public class BookingController : Controller
    {
        private readonly DbtravelCenterContext _context;
        public BookingController(DbtravelCenterContext context) => _context = context;

        public IActionResult MyBookings()
        {
            int? custId = HttpContext.Session.GetInt32("CustID");
            if (custId == null) return RedirectToAction("Login", "Account");

            // Lọc đơn hàng: của khách đang đăng nhập + trạng thái 'Pending'
            // Sắp xếp: Theo ngày đặt (BookingDate) tăng dần
            var list = _context.Bookings
                .Include(b => b.Trip)
                .Where(b => b.CustomerId == custId && b.Status == "Pending")
                .OrderBy(b => b.BookingDate)
                .ToList();

            return View(list);
        }
    }
}