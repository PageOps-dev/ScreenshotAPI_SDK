using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PageOpsSdk
{
    public class PageOpsClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string DefaultApiBaseUrl = "https://api.page-ops.com/api/v1";
        private readonly string _apiBaseUrl;

        public PageOpsClient(string apiKey)
        {
            _apiKey = apiKey;
            _apiBaseUrl = DefaultApiBaseUrl;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        }

        public PageOpsClient(string apiKey, string apiBaseUrl)
        {
            _apiKey = apiKey;
            _apiBaseUrl = string.IsNullOrWhiteSpace(apiBaseUrl) ? DefaultApiBaseUrl : apiBaseUrl.TrimEnd('/');
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        }

        public async Task<ScreenshotResponse> CreateScreenshotAsync(ScreenshotRequest request)
        {
            var json = JsonSerializer.Serialize(request, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_apiBaseUrl}/screenshots", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new PageOpsException($"API error: {response.StatusCode} - {responseContent}");
            }

            return JsonSerializer.Deserialize<ScreenshotResponse>(responseContent, JsonOptions);
        }

        public async Task<ScreenshotResponse> GetScreenshotStatusAsync(string jobId)
        {
            var response = await _httpClient.GetAsync($"{_apiBaseUrl}/screenshots/{jobId}");
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new PageOpsException($"API error: {response.StatusCode} - {responseContent}");
            }

            return JsonSerializer.Deserialize<ScreenshotResponse>(responseContent, JsonOptions);
        }
    }
}