using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Spotly.Models;

namespace Spotly.Services
{
    public interface IBookingApiClient
    {
        Task<HttpResponseMessage> CreateAsync(Booking booking);
        Task<List<Booking>> GetMineAsync();
        Task<Booking?> GetAsync(int id);
        Task<HttpResponseMessage> CancelAsync(int id);
        Task<List<Booking>> GetAllAsync(BookingStatus? status = null);
        Task<HttpResponseMessage> ApproveAsync(int id);
        Task<HttpResponseMessage> RejectAsync(int id);
        Task<List<CalendarBooking>> GetCalendarAsync(DateTime from, DateTime to, int? resourceId = null, ResourceCategory? category = null);
    }

    public class BookingApiClient : IBookingApiClient
    {
        private readonly HttpClient _http;

        public BookingApiClient(HttpClient http)
        {
            _http = http;
        }

        public Task<HttpResponseMessage> CreateAsync(Booking booking) =>
            _http.PostAsJsonAsync("api/bookings", booking);

        public async Task<List<Booking>> GetMineAsync() =>
            await _http.GetFromJsonAsync<List<Booking>>("api/bookings/mine") ?? new List<Booking>();

        public async Task<Booking?> GetAsync(int id)
        {
            using var response = await _http.GetAsync($"api/bookings/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Booking>();
        }

        public Task<HttpResponseMessage> CancelAsync(int id) =>
            _http.DeleteAsync($"api/bookings/{id}");

        public async Task<List<Booking>> GetAllAsync(BookingStatus? status = null)
        {
            var url = status == null ? "api/admin/bookings" : $"api/admin/bookings?status={status}";
            return await _http.GetFromJsonAsync<List<Booking>>(url) ?? new List<Booking>();
        }

        public Task<HttpResponseMessage> ApproveAsync(int id) =>
            _http.PostAsync($"api/admin/bookings/{id}/approve", null);

        public Task<HttpResponseMessage> RejectAsync(int id) =>
            _http.PostAsync($"api/admin/bookings/{id}/reject", null);

        public async Task<List<CalendarBooking>> GetCalendarAsync(DateTime from, DateTime to, int? resourceId = null, ResourceCategory? category = null)
        {
            var url = $"api/bookings/calendar?from={from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}&to={to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
            if (resourceId != null) url += $"&resourceId={resourceId}";
            if (category != null) url += $"&category={category}";
            return await _http.GetFromJsonAsync<List<CalendarBooking>>(url) ?? new List<CalendarBooking>();
        }
    }
}
