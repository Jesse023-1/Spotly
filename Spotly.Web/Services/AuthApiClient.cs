using System.Net.Http.Json;
using Spotly.Models.Account;

namespace Spotly.Services
{
    public interface IAuthApiClient
    {
        Task<TokenResponse?> RequestTokenAsync(string email, string password);
        Task<HttpResponseMessage> RegisterAsync(RegisterRequest request);
    }

    public class AuthApiClient : IAuthApiClient
    {
        private readonly HttpClient _http;

        public AuthApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<TokenResponse?> RequestTokenAsync(string email, string password)
        {
            using var response = await _http.PostAsJsonAsync("api/auth/token", new TokenRequest { Email = email, Password = password });
            return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<TokenResponse>() : null;
        }

        public Task<HttpResponseMessage> RegisterAsync(RegisterRequest request) =>
            _http.PostAsJsonAsync("api/auth/register", request);
    }
}
