using HotelMs.Models;
using HotelMs.Repository.IRepo;
using Microsoft.AspNetCore.Mvc;

namespace HotelMs.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomer _Icustomer;

        public CustomerController(ICustomer icustomer)
        {
            _Icustomer = icustomer;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _Icustomer.GetAll());
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            await _Icustomer.Create(customer);
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _Icustomer.GetRoomByID(id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Customer customer)
        {
            await _Icustomer.Update(customer);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _Icustomer.GetRoomByID(id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Customer customer)
        {
            await _Icustomer.Delete(customer);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _Icustomer.GetRoomByID(id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

    }
}
