using System;
using System.Collections.Generic;
using System.Linq;

namespace MeetingBooking.Model
{
    public class Booking
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string RoomName { get; set; } = string.Empty;
        // 解決 CS8618 警告
        public List<string> Participants { get; set; } = new List<string>();
    }
}
