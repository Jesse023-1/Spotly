using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Spotly.Services
{
    public static class ApiErrors
    {
        public static async Task AddToModelStateAsync(HttpResponseMessage response, ModelStateDictionary modelState, string fallback)
        {
            var body = await response.Content.ReadAsStringAsync();
            var added = false;

            if (TryParse(body, out var root))
            {
                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    foreach (var field in errors.EnumerateObject())
                    {
                        var key = field.Name.StartsWith("$.") ? string.Empty : field.Name;
                        foreach (var message in field.Value.EnumerateArray())
                        {
                            modelState.AddModelError(key, message.GetString() ?? fallback);
                            added = true;
                        }
                    }
                }
                else if (ReadProblemText(root) is { } text)
                {
                    modelState.AddModelError(string.Empty, text);
                    added = true;
                }
            }
            else if (!string.IsNullOrWhiteSpace(body))
            {
                modelState.AddModelError(string.Empty, body.Trim().Trim('"'));
                added = true;
            }

            if (!added)
            {
                modelState.AddModelError(string.Empty, fallback);
            }
        }

        public static async Task<string> ReadMessageAsync(HttpResponseMessage response, string fallback)
        {
            var body = await response.Content.ReadAsStringAsync();
            if (TryParse(body, out var root))
            {
                return ReadProblemText(root) ?? fallback;
            }
            return string.IsNullOrWhiteSpace(body) ? fallback : body.Trim().Trim('"');
        }

        private static string? ReadProblemText(JsonElement root)
        {
            foreach (var name in new[] { "detail", "title" })
            {
                if (root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString()))
                {
                    return value.GetString();
                }
            }
            return null;
        }

        private static bool TryParse(string body, out JsonElement root)
        {
            root = default;
            if (string.IsNullOrWhiteSpace(body) || !body.TrimStart().StartsWith('{'))
            {
                return false;
            }
            try
            {
                using var document = JsonDocument.Parse(body);
                root = document.RootElement.Clone();
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}
