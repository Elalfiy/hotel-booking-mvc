using System.Xml;

namespace HotelMs.Models
{
    public class Room
    {
       public int RoomId { get; set; }
       public string RoomNumber { get; set; }
       public string Type { get; set; }

       public int Price { get; set; }

       public ICollection<Booking> bookings { get; set; }

    }
}
