using Microsoft.AspNetCore.Mvc;
using TravelDataAccess.Models;

namespace TravelDataAccess.Controllers
{
    public class TripController : Controller
    {
        private readonly DbtravelCenterContext _context;
        public TripController(DbtravelCenterContext context) => _context = context;

        // Hiển thị danh sách
        public IActionResult Index()
        {
            var data = _context.Trips.ToList();
            return View(data);
        }

        // Thêm mới chuyến đi
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Trip trip)
        {
            if (trip.Price >= 0) // Ràng buộc giá không âm
            {
                _context.Trips.Add(trip);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "Giá phải lớn hơn hoặc bằng 0");
            return View(trip);
        }

        // --- CHỨC NĂNG CHỈNH SỬA (EDIT) ---
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var trip = _context.Trips.Find(id);
            if (trip == null) return NotFound();
            return View(trip);
        }

        [HttpPost]
        public IActionResult Edit(Trip trip)
        {
            if (ModelState.IsValid)
            {
                _context.Update(trip);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(trip);
        }
    }
}