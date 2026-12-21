using HotelMs.Models;
using HotelMs.Repository.IRepo;
using Microsoft.AspNetCore.Mvc;

namespace HotelMs.Controllers
{
    public class RoomsController : Controller
    {
        private readonly IRoom _Iroom;

        public RoomsController(IRoom Iroom)
        {
            _Iroom = Iroom;
        }


        public async Task<IActionResult> Index()
        {
            return View(await _Iroom.GetAll());
        }


        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(Room room)
        {
            await _Iroom.Create(room);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            var rooms = await _Iroom.GetRoomByID(id);

            return View(rooms);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,Room room)
        {
            await _Iroom.Update(id,room);
            return RedirectToAction("index");
        }

        public async Task<IActionResult> Delete(int id)
        {
           
            return View (await _Iroom.GetRoomByID(id));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Room room)
        {
            await _Iroom.Delete(room);
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Details(int id)
        {
            var room = await _Iroom.GetRoomByID(id);
            if (room == null)
                return NotFound();

            return View(room);
        
        }
    }
}
