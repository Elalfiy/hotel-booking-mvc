using HotelMs.Models;

namespace HotelMs.Repository.IRepo
{
    public interface ICustomer
    {
        Task<List<Customer>> GetAll();

        Task Create(Customer customer);

        Task Update(Customer customer);

        Task Delete(Customer customer);

        Task<Customer> GetRoomByID(int id);
    }
}
