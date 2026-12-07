using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spotly.Auth;
using Spotly.Models;
using Spotly.Services;

namespace Spotly.Controllers
{
    [Route("/[controller]")]
    [Authorize(Policy = Policies.MemberOrAdmin)]
    public class BookingController : Controller
    {
        private readonly IBookingApiClient _bookings;
        private readonly IResourceApiClient _resources;

        public BookingController(IBookingApiClient bookings, IResourceApiClient resources)
        {
            _bookings = bookings;
            _resources = resources;
        }

        [HttpGet]
        public async Task<IActionResult> Index(BookingStatus? status)
        {
            var bookings = User.IsInRole(Roles.Admin)
                ? await _bookings.GetAllAsync(status)
                : await _bookings.GetMineAsync();
            return View(bookings);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Booking(int id)
        {
            var booking = await _bookings.GetAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            return View("Booking", booking);
        }

        [HttpGet("AddBooking")]
        public async Task<IActionResult> Add()
        {
            await LoadResourcesAsync();
            return View("AddBooking");
        }

        [HttpPost("AddBooking")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Booking booking)
        {
            booking.BookingId = 0;
            booking.UserId = User.GetUserId() ?? string.Empty;
            ModelState.Remove(nameof(Models.Booking.UserId));

            if (booking.End <= booking.Start)
            {
                ModelState.AddModelError(nameof(Models.Booking.End), "The end time must be after the start time.");
            }

            if (!ModelState.IsValid)
            {
                await LoadResourcesAsync();
                return View("AddBooking", booking);
            }

            using var response = await _bookings.CreateAsync(booking);
            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(string.Empty, "This slot is already taken. Pick another time or another resource.");
            }
            else if (!response.IsSuccessStatusCode)
            {
                await ApiErrors.AddToModelStateAsync(response, ModelState, "The booking could not be created.");
            }
            else
            {
                var created = await response.Content.ReadFromJsonAsync<Booking>();
                TempData["Success"] = "Booking request sent! It's pending until an admin approves it.";
                if (created != null && created.BookingId > 0)
                {
                    SetSuccessLink(created.BookingId, $"View booking #{created.BookingId}");
                }
                return RedirectToAction("Index");
            }

            await LoadResourcesAsync();
            return View("AddBooking", booking);
        }

        [HttpGet("{id:int}/RemoveBooking")]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _bookings.GetAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            if (booking.UserId != User.GetUserId())
            {
                return Forbid();
            }
            return View("DeleteBooking", booking);
        }

        [HttpPost("{id:int}/RemoveBooking")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var response = await _bookings.CancelAsync(id);
            switch (response.StatusCode)
            {
                case HttpStatusCode.NoContent:
                case HttpStatusCode.OK:
                    TempData["Success"] = "Your booking was cancelled.";
                    return RedirectToAction("Index");
                case HttpStatusCode.NotFound:
                    return NotFound();
                case HttpStatusCode.Forbidden:
                    TempData["Error"] = "You can only cancel your own bookings.";
                    break;
                case HttpStatusCode.Conflict:
                    TempData["Error"] = await ApiErrors.ReadMessageAsync(response, "This booking can't be cancelled.");
                    break;
                default:
                    TempData["Error"] = await ApiErrors.ReadMessageAsync(response, "The booking could not be cancelled.");
                    break;
            }
            return RedirectToAction("Booking", new { id });
        }

        [HttpPost("{id:int}/Approve")]
        [Authorize(Policy = Policies.AdminOnly)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, bool fromDetails = false)
        {
            using var response = await _bookings.ApproveAsync(id);
            switch (response.StatusCode)
            {
                case HttpStatusCode.NoContent:
                case HttpStatusCode.OK:
                    TempData["Success"] = $"Booking #{id} was approved.";
                    if (!fromDetails)
                    {
                        SetSuccessLink(id, "View booking");
                    }
                    break;
                case HttpStatusCode.NotFound:
                    return NotFound();
                case HttpStatusCode.Conflict:
                    TempData["Error"] = $"Booking #{id} overlaps a booking that is already approved, so it can't be approved.";
                    break;
                default:
                    TempData["Error"] = await ApiErrors.ReadMessageAsync(response, "The booking could not be approved.");
                    break;
            }
            return fromDetails ? RedirectToAction("Booking", new { id }) : RedirectToAction("Index");
        }

        [HttpPost("{id:int}/Reject")]
        [Authorize(Policy = Policies.AdminOnly)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, bool fromDetails = false)
        {
            using var response = await _bookings.RejectAsync(id);
            switch (response.StatusCode)
            {
                case HttpStatusCode.NoContent:
                case HttpStatusCode.OK:
                    TempData["Success"] = $"Booking #{id} was rejected.";
                    if (!fromDetails)
                    {
                        SetSuccessLink(id, "View booking");
                    }
                    break;
                case HttpStatusCode.NotFound:
                    return NotFound();
                default:
                    TempData["Error"] = await ApiErrors.ReadMessageAsync(response, "The booking could not be rejected.");
                    break;
            }
            return fromDetails ? RedirectToAction("Booking", new { id }) : RedirectToAction("Index");
        }

        private void SetSuccessLink(int bookingId, string text)
        {
            TempData["SuccessLinkUrl"] = Url.Action("Booking", new { id = bookingId });
            TempData["SuccessLinkText"] = text;
        }

        private async Task LoadResourcesAsync()
        {
            ViewBag.Resources = await _resources.GetAllAsync();
        }
    }
}
