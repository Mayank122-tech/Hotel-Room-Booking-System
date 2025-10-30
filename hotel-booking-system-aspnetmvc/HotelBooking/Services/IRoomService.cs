using System.Collections.Generic;
using HotelBooking.Models;

namespace HotelBooking.Services
{
    public interface IRoomService
    {
        IEnumerable<Room> GetAll();
        Room? GetById(int id);
        Room Create(Room room);
        bool Update(Room room);
        bool Delete(int id);
    }
}
