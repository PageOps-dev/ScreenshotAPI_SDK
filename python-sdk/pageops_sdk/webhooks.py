import hashlib
import hmac
import time

WEBHOOK_SIGNATURE_HEADER = "X-PageOps-Signature"
DEFAULT_TOLERANCE_SECONDS = 300


class WebhookEventTypes:
    SCREENSHOT_CREATED = "screenshot.created"
    SCREENSHOT_COMPLETED = "screenshot.completed"
    SCREENSHOT_FAILED = "screenshot.failed"


def verify_signature(raw_body, signature_header, secret, tolerance_seconds=DEFAULT_TOLERANCE_SECONDS):
    """Verify the X-PageOps-Signature header of an incoming webhook delivery.

    The header has the form "t={unixSeconds},v1={hmacSha256Hex}" and the
    signature is HMAC-SHA256 over "{t}.{rawBody}" keyed by the endpoint secret.

    :param raw_body: the raw, unparsed request body (str or bytes)
    :param signature_header: value of the X-PageOps-Signature header
    :param secret: the webhook endpoint secret (whsec_...)
    :param tolerance_seconds: max allowed signature age, default 300
    :return: True when the signature is valid and fresh
    """
    if not raw_body or not signature_header or not secret:
        return False

    timestamp = None
    signature = None
    for part in str(signature_header).split(","):
        if "=" not in part:
            continue
        key, value = part.split("=", 1)
        if key == "t":
            try:
                timestamp = int(value)
            except ValueError:
                return False
        elif key == "v1":
            signature = value

    if not timestamp or not signature:
        return False

    if abs(int(time.time()) - timestamp) > tolerance_seconds:
        return False

    if isinstance(raw_body, str):
        raw_body = raw_body.encode("utf-8")

    signed_payload = str(timestamp).encode("utf-8") + b"." + raw_body
    expected = hmac.new(secret.encode("utf-8"), signed_payload, hashlib.sha256).hexdigest()

    return hmac.compare_digest(expected, signature)
