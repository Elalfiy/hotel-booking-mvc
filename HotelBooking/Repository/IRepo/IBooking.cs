
using HotelMs.Models;

namespace HotelMs.Repository.IRepo
{
    public interface IBooking
    {
        Task<List<Booking>> GetAll();

        Task Create(Booking_ViewModel booking_ViewModel);

        Task Update(int id, Booking_ViewModel booking_ViewModel);

        Task Delete(Booking_ViewModel booking_ViewModel);

        Task<Booking> GetBokingByID(int id);

        Task<List<Customer>> GetCustomers();
        Task<List<Room>> GetRooms();


    }
}
