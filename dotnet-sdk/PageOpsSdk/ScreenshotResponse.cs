namespace PageOpsSdk
{
    public class ScreenshotResponse
    {
        public string JobId { get; set; }
        public string Status { get; set; }
        public ScreenshotResult Result { get; set; }
        public string ErrorMessage { get; set; }
        public ScreenshotWarning Warning { get; set; }
    }

    public class ScreenshotResult
    {
        public string Url { get; set; }
        public bool? Truncated { get; set; }
        public int? MaxHeight { get; set; }
    }

    public class ScreenshotWarning
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public int? Threshold { get; set; }
        public int? Current { get; set; }
    }
}
