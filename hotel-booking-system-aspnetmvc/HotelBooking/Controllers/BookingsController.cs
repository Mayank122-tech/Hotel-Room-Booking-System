using Microsoft.AspNetCore.Mvc;
using HotelBooking.Models;
using HotelBooking.Services;
using System.Linq;

namespace HotelBooking.Controllers
{
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;

        public BookingsController(IBookingService bookingService, IRoomService roomService)
        {
            _bookingService = bookingService;
            _roomService = roomService;
        }

        public IActionResult Index()
        {
            var bookings = _bookingService.GetAll();
            return View(bookings);
        }

        public IActionResult Details(int id)
        {
            var b = _bookingService.GetById(id);
            if (b == null) return NotFound();
            return View(b);
        }

        public IActionResult Create()
        {
            ViewBag.Rooms = _roomService.GetAll().ToList();
            return View(new Booking { CheckIn = System.DateTime.Today, CheckOut = System.DateTime.Today.AddDays(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Rooms = _roomService.GetAll().ToList();
                return View(booking);
            }

            var room = _roomService.GetById(booking.RoomId);
            if (room == null)
            {
                ModelState.AddModelError(string.Empty, "Selected room not found.");
                ViewBag.Rooms = _roomService.GetAll().ToList();
                return View(booking);
            }

            var nights = (booking.CheckOut - booking.CheckIn).Days;
            if (nights < 1) nights = 1;
            booking.TotalPrice = nights * room.PricePerNight;

            _bookingService.Create(booking);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Cancel(int id)
        {
            var b = _bookingService.GetById(id);
            if (b == null) return NotFound();
            return View(b);
        }

        [HttpPost, ActionName("CancelConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult CancelConfirmed(int id)
        {
            _bookingService.Cancel(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
