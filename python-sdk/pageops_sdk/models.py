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
    def __init__(self, name, value, domain=None, path=None,
                 secure=None, http_only=None, same_site=None, expires=None):
        self.name = name
        self.value = value
        self.domain = domain
        self.path = path
        self.secure = secure
        self.http_only = http_only
        self.same_site = same_site
        self.expires = expires

    def to_dict(self):
        data = {
            "name": self.name,
            "value": self.value
        }
        if self.domain is not None:
            data["domain"] = self.domain
        if self.path is not None:
            data["path"] = self.path
        if self.secure is not None:
            data["secure"] = self.secure
        if self.http_only is not None:
            data["httpOnly"] = self.http_only
        if self.same_site is not None:
            data["sameSite"] = self.same_site
        if self.expires is not None:
            data["expires"] = self.expires
        return data


class ScreenshotRequest:
    def __init__(self, url, mode="async", timeout_ms=None, full_page=False, 
                 viewport=None, format=None, quality=None, wait_until=None, 
                 delay_ms=None, selector=None, auto_scroll=None, headers=None,
                 cookies=None, javascript=None, css=None, device=None,
                 strict_device=None, color_scheme=None, locale=None,
                 timezone_id=None, device_scale_factor=None, is_mobile=None,
                 has_touch=None, proxy=None, trace=None, har=None, 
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
        self.auto_scroll = auto_scroll
        self.headers = headers
        self.cookies = cookies
        self.javascript = javascript
        self.css = css
        self.device = device
        self.strict_device = strict_device
        self.color_scheme = color_scheme
        self.locale = locale
        self.timezone_id = timezone_id
        self.device_scale_factor = device_scale_factor
        self.is_mobile = is_mobile
        self.has_touch = has_touch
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
        if self.auto_scroll is not None:
            data["autoScroll"] = self.auto_scroll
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
        if self.locale is not None:
            data["locale"] = self.locale
        if self.timezone_id is not None:
            data["timezoneId"] = self.timezone_id
        if self.device_scale_factor is not None:
            data["deviceScaleFactor"] = self.device_scale_factor
        if self.is_mobile is not None:
            data["isMobile"] = self.is_mobile
        if self.has_touch is not None:
            data["hasTouch"] = self.has_touch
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
    def __init__(self, url, truncated=None, max_height=None):
        self.url = url
        self.truncated = truncated
        self.max_height = max_height

    @classmethod
    def from_dict(cls, data):
        return cls(
            url=data.get("url"),
            truncated=data.get("truncated"),
            max_height=data.get("maxHeight")
        )


class ScreenshotWarning:
    def __init__(self, code=None, message=None, threshold=None, current=None):
        self.code = code
        self.message = message
        self.threshold = threshold
        self.current = current

    @classmethod
    def from_dict(cls, data):
        return cls(
            code=data.get("code"),
            message=data.get("message"),
            threshold=data.get("threshold"),
            current=data.get("current")
        )


class ScreenshotResponse:
    def __init__(self, job_id, status, result=None, error_message=None, warning=None):
        self.job_id = job_id
        self.status = status
        self.result = result
        self.error_message = error_message
        self.warning = warning

    @classmethod
    def from_dict(cls, data):
        result = None
        if "result" in data:
            result = ScreenshotResult.from_dict(data["result"])
        warning = None
        if "warning" in data and data["warning"] is not None:
            warning = ScreenshotWarning.from_dict(data["warning"])
        return cls(
            job_id=data.get("jobId"),
            status=data.get("status"),
            result=result,
            error_message=data.get("errorMessage"),
            warning=warning
        )
