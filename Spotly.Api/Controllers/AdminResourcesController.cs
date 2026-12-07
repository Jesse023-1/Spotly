using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spotly.Auth;
using Spotly.Models;

namespace Spotly.Api.Controllers
{
    [ApiController]
    [Authorize(Policy = Policies.AdminOnly)]
    [Route("api/admin/resources")]
    public class AdminResourcesController : ControllerBase
    {
        private readonly BookingContext _db;

        public AdminResourcesController(BookingContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<Resource>>> GetAll()
        {
            return await _db.Resources
                .OrderByDescending(r => r.IsActive)
                .ThenBy(r => r.Name)
                .ToListAsync();
        }

        // POST: api/admin/resources
        [HttpPost]
        public async Task<ActionResult<Resource>> Create(Resource resource)
        {
            if (await _db.Resources.AnyAsync(r =>
                r.Code == resource.Code))
            {
                return BadRequest("Resource code already exists.");
            }

            resource.ResourceId = 0;

            _db.Resources.Add(resource);
            await _db.SaveChangesAsync();

            return CreatedAtAction(
                nameof(ResourcesController.GetOne),
                "Resources",
                new { id = resource.ResourceId },
                resource);
        }

        // PUT: api/admin/resources/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Resource resource)
        {
            var existing = await _db.Resources.FindAsync(id);

            if (existing == null)
                return NotFound();

            if (await _db.Resources.AnyAsync(r =>
                r.Code == resource.Code &&
                r.ResourceId != id))
            {
                return BadRequest("Resource code already exists.");
            }

            existing.Name = resource.Name;
            existing.Code = resource.Code;
            existing.Category = resource.Category;
            existing.Location = resource.Location;
            existing.Capacity = resource.Capacity;
            existing.IsActive = resource.IsActive;

            await _db.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/admin/resources/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var resource = await _db.Resources.FindAsync(id);

            if (resource == null)
                return NotFound();

            if (await _db.Bookings.AnyAsync(b =>
                b.ResourceId == id))
            {
                return Conflict("Resource has bookings.");
            }

            _db.Resources.Remove(resource);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}