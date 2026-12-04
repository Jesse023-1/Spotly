using Microsoft.AspNetCore.Mvc;
using Spotly.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Spotly.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : Controller
    {
        //Sample
        private static List<Booking> booking = new List<Booking>
        {
            new Booking{ 
                BookingId = 1, 
                StudentId = 1, 
                ClassroomId = 1, 
                Equipment = null, 
                BookedDate = new DateTime(2026, 12, 4, 14, 30, 0)},
            new Booking{
                BookingId = 2,
                StudentId = 2,
                ClassroomId = 1,
                Equipment = "Projector",
                BookedDate = new DateTime(2026, 12, 5, 10, 0, 0)
            }
        };

        // GET: api/<BookingController>
        [HttpGet]
        public IActionResult Get()
        {
            return View("Booking");
        }

        // GET api/<BookingController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<BookingController>
        [HttpPost]
        public void PostNewBooking([FromBody] string value)
        {

        }

        // PUT api/<BookingController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<BookingController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
