using System.Text.Json;

namespace PageOpsSdk
{
    public static class WebhookEventTypes
    {
        public const string ScreenshotCreated = "screenshot.created";
        public const string ScreenshotCompleted = "screenshot.completed";
        public const string ScreenshotFailed = "screenshot.failed";
    }

    /// <summary>
    /// Envelope of a PageOps webhook delivery. The <see cref="Data"/> payload
    /// shape depends on <see cref="Type"/>.
    /// </summary>
    public class WebhookEvent
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public System.DateTimeOffset CreatedAt { get; set; }
        public JsonElement Data { get; set; }

        public static WebhookEvent Parse(string payloadBody)
        {
            return JsonSerializer.Deserialize<WebhookEvent>(payloadBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
