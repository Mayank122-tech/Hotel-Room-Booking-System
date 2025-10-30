using System.Collections.Generic;
using System.Linq;
using HotelBooking.Models;

namespace HotelBooking.Services
{
    public class InMemoryRoomService : IRoomService
    {
        private readonly List<Room> _rooms = new();
        private int _nextId = 1;

        public InMemoryRoomService()
        {
            Create(new Room { RoomNumber = "101", Type = "Single", PricePerNight = 1200, IsAvailable = true });
            Create(new Room { RoomNumber = "102", Type = "Double", PricePerNight = 2000, IsAvailable = true });
            Create(new Room { RoomNumber = "201", Type = "Suite", PricePerNight = 5000, IsAvailable = true });
        }

        public Room Create(Room room)
        {
            room.Id = _nextId++;
            _rooms.Add(room);
            return room;
        }

        public bool Delete(int id)
        {
            var r = _rooms.FirstOrDefault(x => x.Id == id);
            if (r == null) return false;
            _rooms.Remove(r);
            return true;
        }

        public IEnumerable<Room> GetAll() => _rooms;

        public Room? GetById(int id) => _rooms.FirstOrDefault(x => x.Id == id);

        public bool Update(Room room)
        {
            var existing = _rooms.FirstOrDefault(x => x.Id == room.Id);
            if (existing == null) return false;
            existing.RoomNumber = room.RoomNumber;
            existing.Type = room.Type;
            existing.PricePerNight = room.PricePerNight;
            existing.IsAvailable = room.IsAvailable;
            return true;
        }
    }
}
