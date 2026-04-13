namespace PageOpsSdk
{
    public class ScreenshotResponse
    {
        public string JobId { get; set; }
        public string Status { get; set; }
        public ScreenshotResult Result { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ScreenshotResult
    {
        public string Url { get; set; }
    }
}