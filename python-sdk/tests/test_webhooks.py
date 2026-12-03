import hashlib
import hmac
import time
import unittest

from pageops_sdk import (
    WebhookEventTypes,
    verify_signature,
    WEBHOOK_SIGNATURE_HEADER,
)

SECRET = "whsec_testsecret"
BODY = '{"id":"evt_1","type":"screenshot.completed","data":{"jobId":"abc"}}'


def compute_header(secret, timestamp, body):
    sig = hmac.new(
        secret.encode("utf-8"),
        f"{timestamp}.{body}".encode("utf-8"),
        hashlib.sha256,
    ).hexdigest()
    return f"t={timestamp},v1={sig}"


def now():
    return int(time.time())


class WebhookSignatureTests(unittest.TestCase):
    def test_valid_signature(self):
        header = compute_header(SECRET, now(), BODY)
        self.assertTrue(verify_signature(BODY, header, SECRET))

    def test_accepts_bytes_body(self):
        header = compute_header(SECRET, now(), BODY)
        self.assertTrue(verify_signature(BODY.encode("utf-8"), header, SECRET))

    def test_tampered_body(self):
        header = compute_header(SECRET, now(), BODY)
        self.assertFalse(verify_signature(BODY + "x", header, SECRET))

    def test_wrong_secret(self):
        header = compute_header(SECRET, now(), BODY)
        self.assertFalse(verify_signature(BODY, header, "whsec_other"))

    def test_expired_timestamp(self):
        header = compute_header(SECRET, now() - 1000, BODY)
        self.assertFalse(verify_signature(BODY, header, SECRET))

    def test_within_tolerance(self):
        header = compute_header(SECRET, now() - 60, BODY)
        self.assertTrue(verify_signature(BODY, header, SECRET))

    def test_beyond_custom_tolerance(self):
        header = compute_header(SECRET, now() - 100, BODY)
        self.assertFalse(verify_signature(BODY, header, SECRET, tolerance_seconds=60))

    def test_malformed_headers(self):
        self.assertFalse(verify_signature(BODY, "", SECRET))
        self.assertFalse(verify_signature(BODY, "garbage", SECRET))
        self.assertFalse(verify_signature(BODY, "t=abc,v1=zz", SECRET))
        self.assertFalse(verify_signature(BODY, None, SECRET))

    def test_non_hex_signature(self):
        self.assertFalse(verify_signature(BODY, f"t={now()},v1=not-hex!", SECRET))

    def test_empty_arguments(self):
        header = compute_header(SECRET, now(), BODY)
        self.assertFalse(verify_signature("", header, SECRET))
        self.assertFalse(verify_signature(BODY, header, ""))

    def test_constants(self):
        self.assertEqual(WEBHOOK_SIGNATURE_HEADER, "X-PageOps-Signature")
        self.assertEqual(WebhookEventTypes.SCREENSHOT_COMPLETED, "screenshot.completed")


if __name__ == "__main__":
    unittest.main()
