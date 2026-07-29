using MeetingBooking.Model;
using System.Collections.Generic;
using System.Linq;

namespace MeetingBooking.Store
{
    public class MemoryBookingStore : IBookingStore
    {
        private readonly List<Booking> _bookings = new();
        private int _nextId = 1;

        public List<Booking> GetAll()
        {
            return _bookings.ToList();
        }

        public Booking? GetById(int id)
        {
            return _bookings.FirstOrDefault(b => b.Id == id);
        }

        public Booking Create(Booking booking)
        {
            booking.Id = _nextId++;
            _bookings.Add(booking);
            return booking;
        }

        public bool Delete(int id)
        {
            var item = GetById(id);
            if (item == null) return false;
            _bookings.Remove(item);
            return true;
        }

        public bool IsTimeConflict(string room, DateTime start, DateTime end)
        {
            return _bookings.Any(b =>
                b.RoomName == room &&
                !(b.EndTime <= start || b.StartTime >= end));
        }
    }
}
