namespace HotelMs.Models
{
    public class Booking_ViewModel
    {
        public int BookingId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Name { get; set; }
        public string RoomNumber { get; set; }
        public int RoomId { get; set; }
        public int CustomerId { get; set; }
        public List<Room> rooms { get; set; }
        public List<Customer> Customers { get; set; }


    }
}
