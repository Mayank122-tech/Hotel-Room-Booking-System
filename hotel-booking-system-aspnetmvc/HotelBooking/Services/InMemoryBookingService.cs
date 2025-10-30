using System;
using System.Collections.Generic;
using System.Linq;
using HotelBooking.Models;

namespace HotelBooking.Services
{
    public class InMemoryBookingService : IBookingService
    {
        private readonly List<Booking> _bookings = new();
        private int _nextId = 1;

        public IEnumerable<Booking> GetAll() => _bookings;

        public Booking? GetById(int id) => _bookings.FirstOrDefault(b => b.Id == id);

        public Booking Create(Booking booking)
        {
            booking.Id = _nextId++;
            // calculate total price (simple)
            var nights = (booking.CheckOut - booking.CheckIn).Days;
            if (nights < 1) nights = 1;
            booking.TotalPrice = booking.TotalPrice; // caller may compute using room price
            _bookings.Add(booking);
            return booking;
        }

        public bool Cancel(int id)
        {
            var b = _bookings.FirstOrDefault(x => x.Id == id);
            if (b == null) return false;
            _bookings.Remove(b);
            return true;
        }
    }
}
