using System.Collections.Generic;

namespace PageOpsSdk
{
    public class ScreenshotRequest
    {
        public string Url { get; set; }
        public string Mode { get; set; } = "async";
        public int? TimeoutMs { get; set; }
        public bool? FullPage { get; set; } = false;
        public Viewport Viewport { get; set; }
        public string Format { get; set; }
        public int? Quality { get; set; }
        public string WaitUntil { get; set; }
        public int? DelayMs { get; set; }
        public string Selector { get; set; }
        public bool? AutoScroll { get; set; }
        public string Locale { get; set; }
        public string TimezoneId { get; set; }
        public float? DeviceScaleFactor { get; set; }
        public bool? IsMobile { get; set; }
        public bool? HasTouch { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public List<Cookie> Cookies { get; set; }
        public string Javascript { get; set; }
        public string Css { get; set; }
        public string Device { get; set; }
        public bool? StrictDevice { get; set; }
        public string ColorScheme { get; set; }
        public string Proxy { get; set; }
        public bool? Trace { get; set; }
        public bool? Har { get; set; }
        public bool? ReturnDom { get; set; }
        public bool? ReturnNetwork { get; set; }
        public int? Priority { get; set; }
    }
}