using Microsoft.AspNetCore.Mvc;
using HotelBooking.Models;
using HotelBooking.Services;

namespace HotelBooking.Controllers
{
    public class RoomsController : Controller
    {
        private readonly IRoomService _roomService;
        public RoomsController(IRoomService roomService) => _roomService = roomService;

        public IActionResult Index()
        {
            var rooms = _roomService.GetAll();
            return View(rooms);
        }

        public IActionResult Details(int id)
        {
            var r = _roomService.GetById(id);
            if (r == null) return NotFound();
            return View(r);
        }

        public IActionResult Create() => View(new Room());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Room room)
        {
            if (!ModelState.IsValid) return View(room);
            _roomService.Create(room);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var r = _roomService.GetById(id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Room room)
        {
            if (!ModelState.IsValid) return View(room);
            if (!_roomService.Update(room)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var r = _roomService.GetById(id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _roomService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
