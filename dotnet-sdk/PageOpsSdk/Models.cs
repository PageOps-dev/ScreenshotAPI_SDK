namespace PageOpsSdk
{
    public class Viewport
    {
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class Cookie
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Domain { get; set; }
        public string Path { get; set; }
        public bool? Secure { get; set; }
        public bool? HttpOnly { get; set; }
        public string SameSite { get; set; }
        public long? Expires { get; set; }
    }
}