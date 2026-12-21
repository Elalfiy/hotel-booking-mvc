using HotelMs.Models;
using HotelMs.Repository.IRepo;
using Microsoft.AspNetCore.Mvc;

namespace HotelMs.Controllers
{
    public class BookingsController : Controller
    {

        private readonly IBooking _Ibooking;

        public BookingsController(IBooking Ibooking)
        {
            _Ibooking = Ibooking;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _Ibooking.GetAll());
        }

        public async Task<IActionResult> Create()
        {

            List<Customer> customers = await _Ibooking.GetCustomers();
            List<Room> rooms = await _Ibooking.GetRooms();

            Booking_ViewModel booking_ViewModel = new Booking_ViewModel()
            {
                Customers = customers,
                rooms  = rooms
            };

            return View(booking_ViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Create(Booking_ViewModel booking_ViewModel)
        {
            var customers = await _Ibooking.GetCustomers();
            var rooms = await _Ibooking.GetRooms();

            if (!customers.Any(x => x.CustomerId == booking_ViewModel.CustomerId) || !rooms.Any(x => x.RoomId == booking_ViewModel.RoomId))
                return RedirectToAction("Create");

            if (booking_ViewModel.CheckOutDate <= booking_ViewModel.CheckInDate)
            {
                ModelState.AddModelError("CheckOutDate", "Check out must be after check in");
                booking_ViewModel.Customers = customers;
                booking_ViewModel.rooms = rooms;
                return View(booking_ViewModel);
            }

            var all = await _Ibooking.GetAll();
            if (all.Any(x => x.RoomId == booking_ViewModel.RoomId && x.CheckInDate < booking_ViewModel.CheckOutDate && booking_ViewModel.CheckInDate < x.CheckOutDate))
            {
                ModelState.AddModelError("RoomId", "This room is already booked in these dates");
                booking_ViewModel.Customers = customers;
                booking_ViewModel.rooms = rooms;
                return View(booking_ViewModel);
            }

            await _Ibooking.Create(booking_ViewModel);
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Edit(int id)
        {
            var bookings = await _Ibooking.GetBokingByID(id);
            if (bookings == null)
                return NotFound();


            List<Customer> customer = await _Ibooking.GetCustomers();
            List<Room> room = await _Ibooking.GetRooms();

            Booking_ViewModel booking_ViewModel = new Booking_ViewModel()
            {
                Customers = customer,
                rooms = room,
                CheckInDate =bookings.CheckInDate,
                CheckOutDate = bookings.CheckOutDate,
                CustomerId = bookings.CustomerId,
                RoomId = bookings.RoomId
              
            };

            return View(booking_ViewModel);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id,Booking_ViewModel booking_ViewModel)
        {
            await _Ibooking.Update(id, booking_ViewModel);

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> delete(int id)
        {
            var item = await _Ibooking.GetBokingByID(id);
            if (item == null)
                return NotFound();

            return View(item);
        }
        [HttpPost]
        public async Task<IActionResult> delete(Booking_ViewModel booking_ViewModel)
        {
            await _Ibooking.Delete(booking_ViewModel);

            return RedirectToAction("index");
        }
        public async Task<IActionResult> Details(int id)
        {
            var item = await _Ibooking.GetBokingByID(id);
            if (item == null)
                return NotFound();

            return View(item);
        }
    }
}
