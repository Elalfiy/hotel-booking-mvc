using HotelMs.Models;
using HotelMs.Repository.IRepo;
using Microsoft.EntityFrameworkCore;

namespace HotelMs.Repository
{
    public class RoomRepo : IRoom
    {
        private readonly AppDbContext _context;

       public RoomRepo(AppDbContext Context)
        {
            _context = Context;
        }
        async Task IRoom.Create(Room room)
        {
            await _context.rooms.AddAsync(room);
            await _context.SaveChangesAsync();
        }

        async Task IRoom.Delete(Room Room)
        {
            var rooms = await _context.rooms.FirstOrDefaultAsync(x => x.RoomId == Room.RoomId);

            _context.Remove(rooms);

           await _context.SaveChangesAsync();

        }

        async Task<List<Room>> IRoom.GetAll()
        {
            var rooms = await _context.rooms.ToListAsync();
            return rooms;
        }

        Task<Room> IRoom.GetRoomByID(int id)
        {
            var rooms = _context.rooms.FirstOrDefaultAsync(x => x.RoomId == id);
            return rooms;
        }

        async Task IRoom.Update(int id, Room room)
        {
            var rooms = await _context.rooms.FirstOrDefaultAsync(x => x.RoomId == id);

            rooms.RoomNumber = room.RoomNumber;
            rooms.RoomId = room.RoomId;
            rooms.Price = room.Price;
            rooms.Type = room.Type;

            _context.rooms.Update(rooms);
            await _context.SaveChangesAsync();

        }
    }
}
