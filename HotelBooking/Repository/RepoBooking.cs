using HotelMs.Models;
using HotelMs.Repository.IRepo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace HotelMs.Repository
{
    public class RepoBooking : IBooking
    {
        private readonly AppDbContext _context;

        public RepoBooking(AppDbContext context)
        {
            _context = context;
        }
        async Task IBooking.Create(Booking_ViewModel booking_ViewModel)
        {
            

            Booking bookings = new Booking()
            {    
                
                BookingId = booking_ViewModel.BookingId,
                CheckInDate = booking_ViewModel.CheckInDate,
                CheckOutDate = booking_ViewModel.CheckOutDate,
                CustomerId = booking_ViewModel.CustomerId,
                RoomId = booking_ViewModel.RoomId,
              
                
            };

            

            await _context.bookings.AddAsync(bookings);
            await _context.SaveChangesAsync();

        }

        async Task IBooking.Delete(Booking_ViewModel booking_ViewModel)
        {
            var Bookings = await _context.bookings.Include(x => x.Customer).Include(x => x.Room).FirstOrDefaultAsync(x => x.BookingId == booking_ViewModel.BookingId);
            _context.bookings.Remove(Bookings);
            await _context.SaveChangesAsync();
        }

        async Task<List<Booking>> IBooking.GetAll()
        {
            return await _context.bookings.Include(x => x.Customer).Include(x => x.Room).ToListAsync();
        }

        async Task<Booking> IBooking.GetBokingByID(int id)
        {
            var bookings = await _context.bookings.Include(x => x.Customer).Include(x => x.Room).FirstOrDefaultAsync(x => x.BookingId == id);
            return bookings;
        }

        async Task<List<Customer>> IBooking.GetCustomers()
        {
            return await _context.customers.ToListAsync();

        }

        async Task<List<Room>> IBooking.GetRooms()
        {
            return await _context.rooms.ToListAsync();
        }

        async Task IBooking.Update(int id, Booking_ViewModel booking_ViewModel)
        {
            var bookings = await _context.bookings.Include(x => x.Customer).Include(x => x.Room).FirstOrDefaultAsync(x=>x.BookingId == id);

            bookings.CheckInDate = booking_ViewModel.CheckInDate;
            bookings.CheckOutDate = booking_ViewModel.CheckOutDate;
            bookings.CustomerId = booking_ViewModel.CustomerId;
            bookings.RoomId = booking_ViewModel.RoomId;


            _context.bookings.Update(bookings);
            await _context.SaveChangesAsync();

        }

     
    }
}
