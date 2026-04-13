// See https://aka.ms/new-console-template for more information
using PageOpsSdk;

Console.WriteLine("PageOps SDK Example");

static string? GetArgValue(string[] args, string name)
{
    var prefix = "--" + name + "=";
    for (var i = 0; i < args.Length; i++)
    {
        var a = args[i];
        if (a.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return a.Substring(prefix.Length);
        }

        if (a.Equals("--" + name, StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
        {
            return args[i + 1];
        }
    }

    return null;
}

static string Prompt(string label, string defaultValue, bool secret = false)
{
    Console.Write($"{label} (default: {defaultValue}): ");
    if (!secret)
    {
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? defaultValue : input.Trim();
    }

    var sb = new System.Text.StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            break;
        }
        if (key.Key == ConsoleKey.Backspace)
        {
            if (sb.Length > 0)
            {
                sb.Length--;
            }
            continue;
        }
        if (!char.IsControl(key.KeyChar))
        {
            sb.Append(key.KeyChar);
        }
    }

    var s = sb.ToString();
    return string.IsNullOrWhiteSpace(s) ? defaultValue : s.Trim();
}

var defaultApiKey = "YOUR_API_KEY";
var defaultBaseUrl = "https://api.page-ops.com/api/v1";
var defaultUrl = "https://example.com";

var apiKeyArg = GetArgValue(args, "apiKey") ?? GetArgValue(args, "apikey") ?? GetArgValue(args, "key");
var baseUrlArg = GetArgValue(args, "baseUrl") ?? GetArgValue(args, "baseurl") ?? GetArgValue(args, "urlBase");
var urlArg = GetArgValue(args, "url");

var apiKey = string.IsNullOrWhiteSpace(apiKeyArg)
    ? Prompt("Enter apiKey", defaultApiKey, secret: true)
    : apiKeyArg.Trim();

var apiBaseUrl = string.IsNullOrWhiteSpace(baseUrlArg)
    ? Prompt("Enter apiBaseUrl", defaultBaseUrl)
    : baseUrlArg.Trim();

var targetUrl = string.IsNullOrWhiteSpace(urlArg)
    ? Prompt("Enter target Url", defaultUrl)
    : urlArg.Trim();

// Create a client instance
var client = new PageOpsClient(apiKey, apiBaseUrl);

// Example 1: Basic screenshot
Console.WriteLine("\nExample 1: Basic screenshot");
var request1 = new ScreenshotRequest
{
    Url = targetUrl
};

var response1 = await client.CreateScreenshotAsync(request1);
Console.WriteLine($"JobId: {response1.JobId}");
Console.WriteLine($"Status: {response1.Status}");

// Example 2: Synchronous mode screenshot
Console.WriteLine("\nExample 2: Synchronous mode screenshot");
var request2 = new ScreenshotRequest
{
    Url = targetUrl,
    Mode = "sync",
    TimeoutMs = 8000,
    FullPage = false
};

var response2 = await client.CreateScreenshotAsync(request2);
Console.WriteLine($"JobId: {response2.JobId}");
Console.WriteLine($"Status: {response2.Status}");
if (response2.Result != null)
{
    Console.WriteLine($"Result URL: {response2.Result.Url}");
}

// Example 3: Custom viewport and delay
Console.WriteLine("\nExample 3: Custom viewport and delay");
var request3 = new ScreenshotRequest
{
    Url = targetUrl,
    Viewport = new Viewport { Width = 1280, Height = 720 },
    WaitUntil = "networkidle",
    DelayMs = 500
};

var response3 = await client.CreateScreenshotAsync(request3);
Console.WriteLine($"JobId: {response3.JobId}");
Console.WriteLine($"Status: {response3.Status}");

// Example 4: Get job status (for async mode)
if (response3.Status == "pending" || response3.Status == "processing")
{
    Console.WriteLine("\nExample 4: Get job status");
    // Wait a bit before querying the status
    await Task.Delay(2000);
    var statusResponse = await client.GetScreenshotStatusAsync(response3.JobId);
    Console.WriteLine($"JobId: {statusResponse.JobId}");
    Console.WriteLine($"Status: {statusResponse.Status}");
    if (statusResponse.Result != null)
    {
        Console.WriteLine($"Result URL: {statusResponse.Result.Url}");
    }
}

Console.WriteLine("\nExamples completed!");
