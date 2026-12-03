using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PageOpsSdk;

namespace PageOpsSdk.Tests;

[TestClass]
public class WebhookSignatureTests
{
    private const string Secret = "whsec_testsecret";
    private const string Body = "{\"id\":\"evt_1\",\"type\":\"screenshot.completed\",\"data\":{\"jobId\":\"abc\"}}";

    private static string ComputeHeader(string secret, long timestamp, string body)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes($"{timestamp}.{body}"));
        return $"t={timestamp},v1={Convert.ToHexString(hash).ToLowerInvariant()}";
    }

    [TestMethod]
    public void Verify_ReturnsTrue_ForValidSignature()
    {
        var header = ComputeHeader(Secret, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), Body);

        Assert.IsTrue(WebhookSignature.Verify(Body, header, Secret));
    }

    [TestMethod]
    public void Verify_ReturnsFalse_WhenBodyTampered()
    {
        var header = ComputeHeader(Secret, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), Body);

        Assert.IsFalse(WebhookSignature.Verify(Body + "x", header, Secret));
    }

    [TestMethod]
    public void Verify_ReturnsFalse_WhenSecretWrong()
    {
        var header = ComputeHeader(Secret, DateTimeOffset.UtcNow.ToUnixTimeSeconds(), Body);

        Assert.IsFalse(WebhookSignature.Verify(Body, header, "whsec_other"));
    }

    [TestMethod]
    public void Verify_ReturnsFalse_WhenTimestampExpired()
    {
        var old = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 1000;
        var header = ComputeHeader(Secret, old, Body);

        Assert.IsFalse(WebhookSignature.Verify(Body, header, Secret));
    }

    [TestMethod]
    public void Verify_ReturnsTrue_WhenTimestampWithinTolerance()
    {
        var recent = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 60;
        var header = ComputeHeader(Secret, recent, Body);

        Assert.IsTrue(WebhookSignature.Verify(Body, header, Secret));
    }

    [TestMethod]
    public void Verify_ReturnsFalse_WhenTimestampBeyondCustomTolerance()
    {
        var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 100;
        var header = ComputeHeader(Secret, ts, Body);

        Assert.IsFalse(WebhookSignature.Verify(Body, header, Secret, TimeSpan.FromSeconds(60)));
    }

    [TestMethod]
    public void Verify_ReturnsFalse_ForMissingOrMalformedHeader()
    {
        Assert.IsFalse(WebhookSignature.Verify(Body, "", Secret));
        Assert.IsFalse(WebhookSignature.Verify(Body, "garbage", Secret));
        Assert.IsFalse(WebhookSignature.Verify(Body, "t=abc,v1=zz", Secret));
        Assert.IsFalse(WebhookSignature.Verify(Body, null!, Secret));
    }

    [TestMethod]
    public void Verify_ReturnsFalse_ForNonHexSignature()
    {
        var t = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        Assert.IsFalse(WebhookSignature.Verify(Body, $"t={t},v1=not-hex!", Secret));
    }

    [TestMethod]
    public void Verify_ReturnsFalse_ForEmptyArguments()
    {
        var t = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var header = ComputeHeader(Secret, t, Body);

        Assert.IsFalse(WebhookSignature.Verify("", header, Secret));
        Assert.IsFalse(WebhookSignature.Verify(Body, header, ""));
    }

    [TestMethod]
    public void WebhookEvent_Parses_Envelope()
    {
        var evt = WebhookEvent.Parse(Body);

        Assert.AreEqual("evt_1", evt.Id);
        Assert.AreEqual(WebhookEventTypes.ScreenshotCompleted, evt.Type);
    }
}
