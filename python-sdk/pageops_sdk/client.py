import requests
from .models import ScreenshotRequest, ScreenshotResponse
from .exceptions import PageOpsException

class PageOpsClient:
    def __init__(self, api_key):
        self.api_key = api_key
        self.api_base_url = "https://api.page-ops.com/api/v1"
        self.session = requests.Session()
        self.session.headers.update({
            "Authorization": f"Bearer {api_key}",
            "Content-Type": "application/json"
        })

    def create_screenshot(self, request):
        """Create a new screenshot"""
        url = f"{self.api_base_url}/screenshots"
        data = request.to_dict()
        response = self.session.post(url, json=data)
        
        if not response.ok:
            raise PageOpsException(f"API error: {response.status_code} - {response.text}")
        
        return ScreenshotResponse.from_dict(response.json())

    def get_screenshot_status(self, job_id):
        """Get the status of a screenshot job"""
        url = f"{self.api_base_url}/screenshots/{job_id}"
        response = self.session.get(url)
        
        if not response.ok:
            raise PageOpsException(f"API error: {response.status_code} - {response.text}")
        
        return ScreenshotResponse.from_dict(response.json())
