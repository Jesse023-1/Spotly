using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Spotly.Auth;
using Spotly.Models;

namespace Spotly.Controllers
{
    [Route("/[controller]")]
  
    public class ResourceController : Controller
    {
        private readonly BookingContext _context;

        public ResourceController(BookingContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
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
        [Authorize(Policy = Policies.AdminOnly)]
        public IActionResult Add()
        {
            return View("AddResource");
        }

        [HttpPost("AddResource")]
        [Authorize(Policy = Policies.AdminOnly)]
        public IActionResult Add(Resource resource)
        {
            if (ModelState.IsValid)
            {
                _context.Resources.Add(resource);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View("AddResource", resource);
            }
        }

        [HttpGet("{id}/UpdateResource")]
        [Authorize(Policy = Policies.AdminOnly)]
        public IActionResult EditResource(int id)
        {

            Resource? resource = _context.Resources.Where(m => m.ResourceId == id).SingleOrDefault();

            if (resource == null)
            {
                return NotFound();
            }
            return View(resource);
        }

        [HttpPost("{id}/UpdateResource")]
        [Authorize(Policy = Policies.AdminOnly)]
        public IActionResult Edit(Resource resource)
        {
            if (!ModelState.IsValid)
            {
                return View("EditResource", resource);
            }

            _context.Resources.Update(resource);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet("{id}/RemoveResource")]
        [Authorize(Policy = Policies.AdminOnly)]
        public IActionResult Delete(int id)
        {
            var resource = _context.Resources.Find(id);
            if (resource == null)
            {
                return NotFound();
            }
            return View("DeleteResource", resource);
        }

        [HttpPost("{id}/RemoveResource")]
        [Authorize(Policy = Policies.AdminOnly)]
        public IActionResult Delete(int id, Resource resource)
        {
            if (_context.Bookings.Any(b => b.ResourceId == id))
            {
                TempData["Error"] = "This resource has bookings and can't be deleted.";
                return RedirectToAction("Index");
            }
            var resourceToDelete = _context.Resources.Find(id);
            if (resourceToDelete != null)
            {
                _context.Resources.Remove(resourceToDelete);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

    }


}
