using HotelMs.Models;
using HotelMs.Repository.IRepo;
using Microsoft.EntityFrameworkCore;

namespace HotelMs.Repository
{
    public class IrepoCustomer : ICustomer
    {
        private readonly AppDbContext _context;

        public IrepoCustomer(AppDbContext context)
        {
            _context = context;
        }
        async Task ICustomer.Create(Customer customer)
        {
            await _context.customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        async Task ICustomer.Delete(Customer customer)
        {
            var customers = await _context.customers.FirstOrDefaultAsync(x => x.CustomerId == customer.CustomerId);
            _context.Remove(customers);
            await _context.SaveChangesAsync();

        }

        async Task<List<Customer>> ICustomer.GetAll()
        {
            return await _context.customers.ToListAsync();
        }

        async Task<Customer> ICustomer.GetRoomByID(int id)
        {
            return await _context.customers.FirstOrDefaultAsync(x=>x.CustomerId == id);
        }

        async Task ICustomer.Update(Customer customer)
        {
             _context.Update(customer);
             await _context.SaveChangesAsync();
        }
    }
}
