using System;

namespace PageOpsSdk
{
    public class PageOpsException : Exception
    {
        public PageOpsException() : base() { }
        public PageOpsException(string message) : base(message) { }
        public PageOpsException(string message, Exception innerException) : base(message, innerException) { }
    }
}