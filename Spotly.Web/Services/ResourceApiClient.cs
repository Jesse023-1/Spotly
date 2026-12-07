using System.Net.Http.Json;
using Spotly.Models;

namespace Spotly.Services
{
    public interface IResourceApiClient
    {
        Task<List<Resource>> GetAllAsync(string? search = null, ResourceCategory? category = null, DateTime? date = null);
        Task<List<Resource>> GetAllIncludingInactiveAsync();
        Task<Resource?> GetAsync(int id);
        Task<HttpResponseMessage> CreateAsync(Resource resource);
        Task<HttpResponseMessage> UpdateAsync(Resource resource);
        Task<HttpResponseMessage> DeleteAsync(int id);
    }

    public class ResourceApiClient : IResourceApiClient
    {
        private readonly HttpClient _http;

        public ResourceApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Resource>> GetAllAsync(string? search = null, ResourceCategory? category = null, DateTime? date = null)
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
            if (category != null) query.Add($"category={category}");
            if (date != null) query.Add($"date={date:yyyy-MM-dd}");

            var url = query.Count == 0 ? "api/resources" : $"api/resources?{string.Join("&", query)}";
            return await _http.GetFromJsonAsync<List<Resource>>(url) ?? new List<Resource>();
        }

        public async Task<List<Resource>> GetAllIncludingInactiveAsync() =>
            await _http.GetFromJsonAsync<List<Resource>>("api/admin/resources") ?? new List<Resource>();

        public async Task<Resource?> GetAsync(int id)
        {
            using var response = await _http.GetAsync($"api/resources/{id}");
            return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<Resource>() : null;
        }

        public Task<HttpResponseMessage> CreateAsync(Resource resource) =>
            _http.PostAsJsonAsync("api/admin/resources", resource);

        public Task<HttpResponseMessage> UpdateAsync(Resource resource) =>
            _http.PutAsJsonAsync($"api/admin/resources/{resource.ResourceId}", resource);

        public Task<HttpResponseMessage> DeleteAsync(int id) =>
            _http.DeleteAsync($"api/admin/resources/{id}");
    }
}
