from pageops_sdk import PageOpsClient, ScreenshotRequest, Viewport, Cookie
import time

print("PageOps SDK Python Example")

# Replace with your API key
api_key = "YOUR_API_KEY"

# Create a client instance
client = PageOpsClient(api_key)

# Example 1: Basic screenshot
print("\nExample 1: Basic screenshot")
request1 = ScreenshotRequest(
    url="https://example.com"
)

response1 = client.create_screenshot(request1)
print(f"JobId: {response1.job_id}")
print(f"Status: {response1.status}")

# Example 2: Synchronous mode screenshot
print("\nExample 2: Synchronous mode screenshot")
request2 = ScreenshotRequest(
    url="https://example.com",
    mode="sync",
    timeout_ms=8000,
    full_page=False
)

response2 = client.create_screenshot(request2)
print(f"JobId: {response2.job_id}")
print(f"Status: {response2.status}")
if response2.result:
    print(f"Result URL: {response2.result.url}")

# Example 3: Custom viewport and delay
print("\nExample 3: Custom viewport and delay")
viewport = Viewport(width=1280, height=720)
request3 = ScreenshotRequest(
    url="https://example.com",
    viewport=viewport,
    wait_until="networkidle",
    delay_ms=500
)

response3 = client.create_screenshot(request3)
print(f"JobId: {response3.job_id}")
print(f"Status: {response3.status}")

# Example 4: Get job status (for async mode)
if response3.status in ["pending", "processing"]:
    print("\nExample 4: Get job status")
    # Wait a bit before querying the status
    time.sleep(2)
    status_response = client.get_screenshot_status(response3.job_id)
    print(f"JobId: {status_response.job_id}")
    print(f"Status: {status_response.status}")
    if status_response.result:
        print(f"Result URL: {status_response.result.url}")

print("\nExamples completed!")
