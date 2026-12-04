using Microsoft.AspNetCore.Mvc;
using Spotly.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Spotly.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : Controller
    {
        private readonly BookingContext _context;

        public BookingController(BookingContext context)
        {
            _context = context;
        }

        [HttpGet]

        [HttpGet]
        public IActionResult Bookings()
        {
            var bookings = _context.Bookings.ToList();
            return View(bookings);
        }

        [HttpGet("{id}")]
        public IActionResult Booking(int id)
        {
            var booking = _context.Bookings
                .SingleOrDefault(b => b.BookingId == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View("Booking", booking);
        }

        [HttpGet("AddBooking")]
        public IActionResult Add()
        {
            return View("AddBooking");
        }

        // POST api/<BookingController>
        [HttpPost]
        public IActionResult Add(Booking booking)
        {
            if (ModelState.IsValid)
            {
                _context.Bookings.Add(booking);
                _context.SaveChanges();
                return RedirectToAction("Booking");
            }
            else
            {
                return View(booking);
            }
        }

        [HttpGet("{id}/UpdateBooking")]
        public IActionResult EditBooking(int id)
        {

            Booking? booking = _context.Bookings.Where(m => m.BookingId == id).SingleOrDefault();

            if (booking == null)
            {
                return NotFound();
            }
            return View(booking);
        }

        [HttpPost]
        public IActionResult Edit(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                return View(booking);
            }

            _context.Bookings.Update(booking);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home"); //Home controller
        }


        [HttpGet("{id}/RemoveBooking")]
        public IActionResult Delete(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking == null)
            {
                return NotFound();
            }
            return View(booking);
        }

        [HttpPost]
        public IActionResult Delete(int id, Booking booking)
        {
            var bookingToDelete = _context.Bookings.Find(id);
            if (bookingToDelete != null)
            {
                _context.Bookings.Remove(bookingToDelete);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
