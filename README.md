# PageOps SDKs

Official SDKs for the [PageOps Screenshot API](https://app.page-ops.com) - capture screenshots of web pages programmatically with ease.

[![API Documentation](https://img.shields.io/badge/API-Documentation-blue)](https://app.page-ops.com)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## Overview

PageOps provides powerful screenshot capabilities for web pages. These official SDKs make it easy to integrate screenshot functionality into your applications.

### Features

- 📸 **Screenshot Capture** - Take screenshots of any web page
- ⚡ **Async & Sync Modes** - Choose between asynchronous or synchronous execution
- 📱 **Device Emulation** - Simulate mobile, tablet, or desktop devices
- 🎨 **Custom Styling** - Inject custom CSS and JavaScript
- 🔧 **Flexible Options** - Full-page capture, viewport settings, element selection, and more
- 🌐 **Proxy Support** - Route requests through custom proxies
- 🔔 **Webhooks** - Receive job events and verify delivery signatures

## Available SDKs

| Language | Package | Directory |
|----------|---------|-----------|
| .NET | `PageOpsSdk` | [`dotnet-sdk/`](dotnet-sdk/) |
| Node.js | `pageops-sdk` | [`node-sdk/`](node-sdk/) |
| Python | `pageops-sdk` | [`python-sdk/`](python-sdk/) |

## Quick Start

### .NET

```bash
# Add the SDK to your project
dotnet add package PageOpsSdk
```

```csharp
using PageOpsSdk;

var client = new PageOpsClient("your-api-key");

var request = new ScreenshotRequest
{
    Url = "https://example.com",
    FullPage = true,
    Format = "png"
};

var job = await client.CreateScreenshotAsync(request);
Console.WriteLine($"JobId: {job.JobId}, Status: {job.Status}");

// Async mode: poll until the job finishes, then read the result URL
var status = await client.GetScreenshotStatusAsync(job.JobId);
Console.WriteLine($"Screenshot URL: {status.Result?.Url}");
```

See [`dotnet-sdk/`](dotnet-sdk/) for more details and examples.

### Node.js

```bash
npm install pageops-sdk
```

```javascript
const { PageOpsClient, ScreenshotRequest } = require('pageops-sdk');

const client = new PageOpsClient('your-api-key');

const request = new ScreenshotRequest('https://example.com', {
  fullPage: true,
  format: 'png'
});

const job = await client.createScreenshot(request);
console.log('JobId:', job.jobId, 'Status:', job.status);

// Async mode: poll until the job finishes, then read the result URL
const status = await client.getScreenshotStatus(job.jobId);
console.log('Screenshot URL:', status.result && status.result.url);
```

See [`node-sdk/`](node-sdk/) for more details and examples.

### Python

```bash
pip install pageops-sdk
```

```python
from pageops_sdk import PageOpsClient, ScreenshotRequest

client = PageOpsClient("your-api-key")

request = ScreenshotRequest(
    url="https://example.com",
    full_page=True,
    format="png"
)

job = client.create_screenshot(request)
print(f"JobId: {job.job_id}, Status: {job.status}")

# Async mode: poll until the job finishes, then read the result URL
status = client.get_screenshot_status(job.job_id)
print(f"Screenshot URL: {status.result.url if status.result else None}")
```

See [`python-sdk/`](python-sdk/) for more details and examples.

## API Documentation

For complete API documentation, including all available parameters and options, visit:

**[https://app.page-ops.com](https://app.page-ops.com)**

## Authentication

All SDKs require an API key. You can obtain one by signing up at [app.page-ops.com](https://app.page-ops.com).

```
API Base URL: https://api.page-ops.com/api/v1
```

## Screenshot Options

All SDKs support the following options:

| Option | Description | Type |
|--------|-------------|------|
| `url` | Target URL to capture | `string` |
| `mode` | Execution mode (`sync` or `async`) | `string` |
| `timeoutMs` | Maximum wait time in milliseconds (required for `sync`) | `number` |
| `fullPage` | Capture full page or viewport only | `boolean` |
| `viewport` | Browser viewport dimensions (`width`, `height`) | `object` |
| `format` | Image format (`png`, `jpeg`, `webp`) | `string` |
| `quality` | Image quality (1-100) | `number` |
| `autoScroll` | Auto-scroll the page before capture | `boolean` |
| `waitUntil` | When to consider page loaded | `string` |
| `delayMs` | Delay after page load before capture | `number` |
| `selector` | CSS selector to capture specific element | `string` |
| `headers` | Custom HTTP headers | `object` |
| `cookies` | Custom cookies (`name`, `value`, `domain`, `path`, `secure`, `httpOnly`, `sameSite`, `expires`) | `array` |
| `javascript` | JavaScript to inject | `string` |
| `css` | CSS to inject | `string` |
| `device` | Device to emulate | `string` |
| `strictDevice` | Fail if the device preset is unknown | `boolean` |
| `colorScheme` | Color scheme (`light`, `dark`, `no-preference`) | `string` |
| `locale` | Browser locale (e.g. `en-US`) | `string` |
| `timezoneId` | IANA timezone (e.g. `America/New_York`) | `string` |
| `deviceScaleFactor` | Device scale factor (1-2) | `number` |
| `isMobile` | Emulate a mobile device | `boolean` |
| `hasTouch` | Emulate touch support | `boolean` |
| `proxy` | Proxy configuration | `string` |
| `trace` | Capture a Playwright trace | `boolean` |
| `har` | Capture a HAR file | `boolean` |
| `returnDom` | Return the rendered DOM | `boolean` |
| `returnNetwork` | Return captured network activity | `boolean` |
| `priority` | Queue priority hint | `number` |

## Webhooks

Configure a webhook endpoint in the Console to receive `screenshot.created`, `screenshot.completed`, and `screenshot.failed` events. Each delivery is sent as an HTTP POST with an `X-PageOps-Signature` header of the form `t={unixSeconds},v1={hmacSha256Hex}`, computed as HMAC-SHA256 over `"{t}.{rawBody}"` using your endpoint secret (`whsec_...`).

All SDKs ship a signature verification helper — always verify the **raw, unparsed** request body:

### .NET

```csharp
var ok = WebhookSignature.Verify(rawBody, Request.Headers["X-PageOps-Signature"], secret);
if (ok)
{
    var evt = WebhookEvent.Parse(rawBody); // evt.Id / evt.Type / evt.Data
}
```

### Node.js

```javascript
const { verifyWebhookSignature, WebhookEventTypes } = require('pageops-sdk');

const ok = verifyWebhookSignature(rawBody, req.headers['x-pageops-signature'], secret);
```

### Python

```python
from pageops_sdk import verify_signature, WebhookEventTypes

ok = verify_signature(raw_body, request.headers["X-PageOps-Signature"], secret)
```

## Examples

Each SDK directory contains example projects demonstrating usage:

- **.NET**: [`dotnet-sdk/PageOpsSdkExample/`](dotnet-sdk/PageOpsSdkExample/)
- **Node.js**: [`node-sdk/test.js`](node-sdk/test.js) (`npm run example`)
- **Python**: [`python-sdk/test.py`](python-sdk/test.py)

## Tests

- **.NET**: `cd dotnet-sdk && dotnet test PageOpsSdk.sln`
- **Node.js**: `cd node-sdk && npm test`
- **Python**: `cd python-sdk && python -m unittest discover tests`

## Contributing

Contributions are welcome! Please feel free to submit issues or pull requests.

## License

All SDKs are released under the [MIT License](LICENSE).

## Support

- **Website**: [https://app.page-ops.com](https://app.page-ops.com)
- **Issues**: [GitHub Issues](https://github.com/PageOps-dev/ScreenshotAPI_SDK/issues)
- **Email**: helpdesk@page-ops.com

---

© 2026 PageOps. All rights reserved.
