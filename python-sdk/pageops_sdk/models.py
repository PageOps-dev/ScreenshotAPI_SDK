class Viewport:
    def __init__(self, width=None, height=None):
        self.width = width
        self.height = height

    def to_dict(self):
        return {
            "width": self.width,
            "height": self.height
        }


class Cookie:
    def __init__(self, name, value, domain=None, path=None):
        self.name = name
        self.value = value
        self.domain = domain
        self.path = path

    def to_dict(self):
        return {
            "name": self.name,
            "value": self.value,
            "domain": self.domain,
            "path": self.path
        }


class ScreenshotRequest:
    def __init__(self, url, mode="async", timeout_ms=None, full_page=False, 
                 viewport=None, format=None, quality=None, wait_until=None, 
                 delay_ms=None, selector=None, headers=None, cookies=None, 
                 javascript=None, css=None, device=None, strict_device=None, 
                 color_scheme=None, proxy=None, trace=None, har=None, 
                 return_dom=None, return_network=None, priority=None):
        self.url = url
        self.mode = mode
        self.timeout_ms = timeout_ms
        self.full_page = full_page
        self.viewport = viewport
        self.format = format
        self.quality = quality
        self.wait_until = wait_until
        self.delay_ms = delay_ms
        self.selector = selector
        self.headers = headers
        self.cookies = cookies
        self.javascript = javascript
        self.css = css
        self.device = device
        self.strict_device = strict_device
        self.color_scheme = color_scheme
        self.proxy = proxy
        self.trace = trace
        self.har = har
        self.return_dom = return_dom
        self.return_network = return_network
        self.priority = priority

    def to_dict(self):
        data = {
            "url": self.url,
            "mode": self.mode,
            "fullPage": self.full_page
        }

        if self.timeout_ms is not None:
            data["timeoutMs"] = self.timeout_ms
        if self.viewport is not None:
            data["viewport"] = self.viewport.to_dict()
        if self.format is not None:
            data["format"] = self.format
        if self.quality is not None:
            data["quality"] = self.quality
        if self.wait_until is not None:
            data["waitUntil"] = self.wait_until
        if self.delay_ms is not None:
            data["delayMs"] = self.delay_ms
        if self.selector is not None:
            data["selector"] = self.selector
        if self.headers is not None:
            data["headers"] = self.headers
        if self.cookies is not None:
            data["cookies"] = [cookie.to_dict() for cookie in self.cookies]
        if self.javascript is not None:
            data["javascript"] = self.javascript
        if self.css is not None:
            data["css"] = self.css
        if self.device is not None:
            data["device"] = self.device
        if self.strict_device is not None:
            data["strictDevice"] = self.strict_device
        if self.color_scheme is not None:
            data["colorScheme"] = self.color_scheme
        if self.proxy is not None:
            data["proxy"] = self.proxy
        if self.trace is not None:
            data["trace"] = self.trace
        if self.har is not None:
            data["har"] = self.har
        if self.return_dom is not None:
            data["returnDom"] = self.return_dom
        if self.return_network is not None:
            data["returnNetwork"] = self.return_network
        if self.priority is not None:
            data["priority"] = self.priority

        return data


class ScreenshotResult:
    def __init__(self, url):
        self.url = url

    @classmethod
    def from_dict(cls, data):
        return cls(
            url=data.get("url")
        )


class ScreenshotResponse:
    def __init__(self, job_id, status, result=None, error_message=None):
        self.job_id = job_id
        self.status = status
        self.result = result
        self.error_message = error_message

    @classmethod
    def from_dict(cls, data):
        result = None
        if "result" in data:
            result = ScreenshotResult.from_dict(data["result"])
        return cls(
            job_id=data.get("jobId"),
            status=data.get("status"),
            result=result,
            error_message=data.get("errorMessage")
        )
