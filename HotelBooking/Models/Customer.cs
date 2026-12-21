using System.Numerics;
using System.Xml.Linq;
using System.Xml;

namespace HotelMs.Models
{
    public class Customer
    {
       public int CustomerId { get; set; }
       public string Name { get; set; }
       public int 	Phone { get; set; }

      public ICollection<Booking> bookings { get; set; }

    }
}
