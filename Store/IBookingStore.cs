using MeetingBooking.Model;

namespace MeetingBooking.Store
{
    public interface IBookingStore
    {
        List<Booking> GetAll();
        Booking? GetById(int id);
        Booking Create(Booking booking);
        bool Delete(int id);
        bool IsTimeConflict(string room, DateTime start, DateTime end);
    }
}
