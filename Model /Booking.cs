using System;
using System.Collections.Generic;
using System.Linq;
namespace MeetingBooking.Models;

public class Booking
{
    public int Id { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public List<string> Participants { get; set; } = new List<string>();
}

// 資料儲存介面
public interface IBookingStore
{
    List<Booking> GetAll();
    bool Add(Booking booking);
    bool Delete(int id);
}

// 記憶體版本儲存
public class MemoryBookingStore : IBookingStore
{
    private readonly List<Booking> _bookings = new();
    private int _nextId = 1;

    public List<Booking> GetAll() => _bookings.ToList();

    public bool Add(Booking booking)
    {
        // 簡單重複時間檢查
        bool conflict = _bookings.Any(b =>
            b.RoomName == booking.RoomName &&
            !(booking.EndTime <= b.StartTime || booking.StartTime >= b.EndTime));
        
        if (conflict) return false;
        
        booking.Id = _nextId++;
        _bookings.Add(booking);
        return true;
    }

    public bool Delete(int id)
    {
        var item = _bookings.FirstOrDefault(x => x.Id == id);
        if(item == null) return false;
        _bookings.Remove(item);
        return true;
    }
}
