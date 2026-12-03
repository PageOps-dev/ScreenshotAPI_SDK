const { test } = require('node:test');
const assert = require('node:assert');
const crypto = require('crypto');
const { verifyWebhookSignature, WebhookEventTypes, WEBHOOK_SIGNATURE_HEADER } = require('./index');

const SECRET = 'whsec_testsecret';
const BODY = '{"id":"evt_1","type":"screenshot.completed","data":{"jobId":"abc"}}';

function computeHeader(secret, timestamp, body) {
  const sig = crypto
    .createHmac('sha256', Buffer.from(secret, 'utf8'))
    .update(`${timestamp}.${body}`)
    .digest('hex');
  return `t=${timestamp},v1=${sig}`;
}

const now = () => Math.floor(Date.now() / 1000);

test('verify returns true for valid signature', () => {
  const header = computeHeader(SECRET, now(), BODY);
  assert.strictEqual(verifyWebhookSignature(BODY, header, SECRET), true);
});

test('verify returns false when body tampered', () => {
  const header = computeHeader(SECRET, now(), BODY);
  assert.strictEqual(verifyWebhookSignature(BODY + 'x', header, SECRET), false);
});

test('verify returns false when secret is wrong', () => {
  const header = computeHeader(SECRET, now(), BODY);
  assert.strictEqual(verifyWebhookSignature(BODY, header, 'whsec_other'), false);
});

test('verify returns false when timestamp expired', () => {
  const header = computeHeader(SECRET, now() - 1000, BODY);
  assert.strictEqual(verifyWebhookSignature(BODY, header, SECRET), false);
});

test('verify returns true when timestamp within tolerance', () => {
  const header = computeHeader(SECRET, now() - 60, BODY);
  assert.strictEqual(verifyWebhookSignature(BODY, header, SECRET), true);
});

test('verify returns false beyond custom tolerance', () => {
  const header = computeHeader(SECRET, now() - 100, BODY);
  assert.strictEqual(verifyWebhookSignature(BODY, header, SECRET, 60), false);
});

test('verify returns false for missing or malformed header', () => {
  assert.strictEqual(verifyWebhookSignature(BODY, '', SECRET), false);
  assert.strictEqual(verifyWebhookSignature(BODY, 'garbage', SECRET), false);
  assert.strictEqual(verifyWebhookSignature(BODY, 't=abc,v1=zz', SECRET), false);
  assert.strictEqual(verifyWebhookSignature(BODY, undefined, SECRET), false);
});

test('verify returns false for non-hex signature', () => {
  assert.strictEqual(verifyWebhookSignature(BODY, `t=${now()},v1=not-hex!`, SECRET), false);
});

test('verify returns false for empty arguments', () => {
  const header = computeHeader(SECRET, now(), BODY);
  assert.strictEqual(verifyWebhookSignature('', header, SECRET), false);
  assert.strictEqual(verifyWebhookSignature(BODY, header, ''), false);
});

test('verify accepts Buffer body', () => {
  const header = computeHeader(SECRET, now(), BODY);
  assert.strictEqual(verifyWebhookSignature(Buffer.from(BODY, 'utf8'), header, SECRET), true);
});

test('exports webhook constants', () => {
  assert.strictEqual(WEBHOOK_SIGNATURE_HEADER, 'X-PageOps-Signature');
  assert.strictEqual(WebhookEventTypes.ScreenshotCompleted, 'screenshot.completed');
});
