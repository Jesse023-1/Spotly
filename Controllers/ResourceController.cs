using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Spotly.Models;

namespace Spotly.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceController : Controller
    {
        private readonly BookingContext _context;

        public ResourceController(BookingContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Resources()
        {
            var resources = _context.Resources.ToList();
            return View(resources);
        }

        [HttpGet("{id}")]
        public IActionResult Resource(int id)
        {
            var resource = _context.Resources
                .SingleOrDefault(r => r.ResourceId == id);

            if (resource == null)
            {
                return NotFound();
            }

            return View("Resource", resource);
        }


        [HttpGet("AddResource")]
        public IActionResult Add()
        {
            return View("Resource"); // Change to an Add page
        }

        // POST api/<BookingController>
        [HttpPost]
        public IActionResult Add(Resource resource)
        {
            if (ModelState.IsValid)
            {
                _context.Resources.Add(resource);
                _context.SaveChanges();
                return RedirectToAction("Resources");
            }
            else
            {
                return View(resource);
            }
        }

        [HttpGet("{id}/UpdateResource")]
        public IActionResult EditResource(int id)
        {

            Resource? resource = _context.Resources.Where(m => m.ResourceId == id).SingleOrDefault();

            if (resource == null)
            {
                return NotFound();
            }
            return View(resource);
        }

        [HttpPost]
        public IActionResult Edit(Resource resource)
        {
            if (!ModelState.IsValid)
            {
                return View(resource);
            }

            _context.Resources.Update(resource);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home"); //Home controller
        }

        [HttpGet("{id}/RemoveBooking")]
        public IActionResult Delete(int id)
        {
            var resource = _context.Resources.Find(id);
            if (resource == null)
            {
                return NotFound();
            }
            return View(resource);
        }

        [HttpPost]
        public IActionResult Delete(int id, Resource resource)
        {
            var resourceToDelete = _context.Resources.Find(id);
            if (resourceToDelete != null)
            {
                _context.Resources.Remove(resourceToDelete);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Home");
        }

    }


}
