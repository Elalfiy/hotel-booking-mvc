using HotelMs.Models;

namespace HotelMs.Repository.IRepo
{
    public interface IRoom
    {
        Task<List<Room>> GetAll();

        Task Create(Room room);

        Task Update(int id, Room room);

        Task Delete(Room Room);

        Task<Room> GetRoomByID(int id);

    }
}
