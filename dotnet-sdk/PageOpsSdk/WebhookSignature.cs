using System;
using System.Security.Cryptography;
using System.Text;

namespace PageOpsSdk
{
    /// <summary>
    /// Verifies PageOps webhook signatures. Deliveries carry an
    /// "X-PageOps-Signature" header of the form "t={unixSeconds},v1={hmacSha256Hex}",
    /// computed as HMAC-SHA256 over "{t}.{rawBody}" keyed by the endpoint secret.
    /// </summary>
    public static class WebhookSignature
    {
        public const string HeaderName = "X-PageOps-Signature";
        private static readonly TimeSpan DefaultTolerance = TimeSpan.FromMinutes(5);

        /// <summary>
        /// Returns true when the signature header is valid for the given raw
        /// request body and the timestamp is within <paramref name="tolerance"/>.
        /// </summary>
        public static bool Verify(string payloadBody, string signatureHeader, string secret, TimeSpan? tolerance = null)
        {
            if (string.IsNullOrEmpty(payloadBody) || string.IsNullOrEmpty(signatureHeader) || string.IsNullOrEmpty(secret))
            {
                return false;
            }

            long timestamp = 0;
            string? signature = null;
            foreach (var part in signatureHeader.Split(','))
            {
                var kv = part.Split(new[] { '=' }, 2);
                if (kv.Length != 2)
                {
                    continue;
                }

                if (kv[0] == "t")
                {
                    long.TryParse(kv[1], out timestamp);
                }
                else if (kv[0] == "v1")
                {
                    signature = kv[1];
                }
            }

            if (timestamp == 0 || string.IsNullOrEmpty(signature))
            {
                return false;
            }

            var age = DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeSeconds(timestamp);
            if (age.Duration() > (tolerance ?? DefaultTolerance))
            {
                return false;
            }

            var signedPayload = $"{timestamp}.{payloadBody}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var expectedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signedPayload));

            byte[] actualHash;
            try
            {
                actualHash = Convert.FromHexString(signature);
            }
            catch (FormatException)
            {
                return false;
            }

            return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);
        }
    }
}
