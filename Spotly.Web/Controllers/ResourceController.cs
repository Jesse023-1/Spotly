using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spotly.Auth;
using Spotly.Models;
using Spotly.Services;

namespace Spotly.Controllers
{
    [Route("/[controller]")]
    public class ResourceController : Controller
    {
        private readonly IResourceApiClient _api;
        private readonly IConfiguration _configuration;

        public ResourceController(IResourceApiClient api, IConfiguration configuration)
        {
            _api = api;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search, ResourceCategory? category, DateTime? date)
        {
            var model = new ResourceIndexViewModel
            {
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                Category = category,
                Date = date?.Date,
                Today = CampusTime.Now(_configuration[CampusTime.ConfigKey]).Date
            };

            model.Resources = User.IsInRole(Roles.Admin) && !model.HasFilters
                ? await _api.GetAllIncludingInactiveAsync()
                : await _api.GetAllAsync(model.Search, model.Category, model.Date);

            return View(model);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Resource(int id)
        {
            var resource = await _api.GetAsync(id);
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Resource resource)
        {
            if (!ModelState.IsValid)
            {
                return View("AddResource", resource);
            }

            using var response = await _api.CreateAsync(resource);
            if (!response.IsSuccessStatusCode)
            {
                await ApiErrors.AddToModelStateAsync(response, ModelState, "The resource could not be saved.");
                return View("AddResource", resource);
            }

            TempData["Success"] = $"{resource.Name} was added.";
            return RedirectToAction("Index");
        }

        [HttpGet("{id:int}/UpdateResource")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> EditResource(int id)
        {
            var resource = await _api.GetAsync(id);
            if (resource == null)
            {
                return NotFound();
            }
            return View(resource);
        }

        [HttpPost("{id:int}/UpdateResource")]
        [Authorize(Policy = Policies.AdminOnly)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Resource resource)
        {
            resource.ResourceId = id;
            if (!ModelState.IsValid)
            {
                return View("EditResource", resource);
            }

            using var response = await _api.UpdateAsync(resource);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            if (!response.IsSuccessStatusCode)
            {
                await ApiErrors.AddToModelStateAsync(response, ModelState, "The resource could not be saved.");
                return View("EditResource", resource);
            }

            TempData["Success"] = $"{resource.Name} was updated.";
            return RedirectToAction("Resource", new { id });
        }

        [HttpGet("{id:int}/RemoveResource")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Delete(int id)
        {
            var resource = await _api.GetAsync(id);
            if (resource == null)
            {
                return NotFound();
            }
            return View("DeleteResource", resource);
        }

        [HttpPost("{id:int}/RemoveResource")]
        [ActionName("Delete")]
        [Authorize(Policy = Policies.AdminOnly)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var response = await _api.DeleteAsync(id);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                TempData["Error"] = "This resource has bookings and can't be deleted. Mark it inactive instead.";
                return RedirectToAction("Resource", new { id });
            }
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await ApiErrors.ReadMessageAsync(response, "The resource could not be deleted.");
                return RedirectToAction("Resource", new { id });
            }

            TempData["Success"] = "The resource was deleted.";
            return RedirectToAction("Index");
        }
    }
}
