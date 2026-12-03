const axios = require('axios');
const crypto = require('crypto');

class PageOpsClient {
  constructor(apiKey, apiBaseUrl) {
    this.apiKey = apiKey;
    this.apiBaseUrl = (apiBaseUrl || 'https://api.page-ops.com/api/v1').replace(/\/+$/, '');
    this.client = axios.create({
      headers: {
        'Authorization': `Bearer ${apiKey}`,
        'Content-Type': 'application/json'
      }
    });
  }

  async createScreenshot(request) {
    const url = `${this.apiBaseUrl}/screenshots`;
    try {
      const response = await this.client.post(url, request);
      return response.data;
    } catch (err) {
      throw toPageOpsException(err);
    }
  }

  async getScreenshotStatus(jobId) {
    const url = `${this.apiBaseUrl}/screenshots/${jobId}`;
    try {
      const response = await this.client.get(url);
      return response.data;
    } catch (err) {
      throw toPageOpsException(err);
    }
  }
}

class ScreenshotRequest {
  constructor(url, options = {}) {
    this.url = url;
    this.mode = options.mode || 'async';
    this.timeoutMs = options.timeoutMs;
    this.fullPage = options.fullPage || false;
    this.viewport = options.viewport;
    this.format = options.format;
    this.quality = options.quality;
    this.waitUntil = options.waitUntil;
    this.delayMs = options.delayMs;
    this.selector = options.selector;
    this.autoScroll = options.autoScroll;
    this.headers = options.headers;
    this.cookies = options.cookies;
    this.javascript = options.javascript;
    this.css = options.css;
    this.device = options.device;
    this.strictDevice = options.strictDevice;
    this.colorScheme = options.colorScheme;
    this.locale = options.locale;
    this.timezoneId = options.timezoneId;
    this.deviceScaleFactor = options.deviceScaleFactor;
    this.isMobile = options.isMobile;
    this.hasTouch = options.hasTouch;
    this.proxy = options.proxy;
    this.trace = options.trace;
    this.har = options.har;
    this.returnDom = options.returnDom;
    this.returnNetwork = options.returnNetwork;
    this.priority = options.priority;
  }
}

class PageOpsException extends Error {
  constructor(message) {
    super(message);
    this.name = 'PageOpsException';
  }
}

function toPageOpsException(err) {
  if (err && err.response) {
    const body = typeof err.response.data === 'string'
      ? err.response.data
      : JSON.stringify(err.response.data);
    return new PageOpsException(`API error: ${err.response.status} - ${body}`);
  }
  return new PageOpsException(err && err.message ? err.message : 'Request failed');
}

const WebhookEventTypes = {
  ScreenshotCreated: 'screenshot.created',
  ScreenshotCompleted: 'screenshot.completed',
  ScreenshotFailed: 'screenshot.failed'
};

const WEBHOOK_SIGNATURE_HEADER = 'X-PageOps-Signature';
const DEFAULT_TOLERANCE_SECONDS = 300;

/**
 * Verify the X-PageOps-Signature header of an incoming webhook delivery.
 * The header has the form "t={unixSeconds},v1={hmacSha256Hex}" and the
 * signature is HMAC-SHA256 over "{t}.{rawBody}" keyed by the endpoint secret.
 *
 * @param {string|Buffer} rawBody - the raw, unparsed request body
 * @param {string} signatureHeader - value of the X-PageOps-Signature header
 * @param {string} secret - the webhook endpoint secret (whsec_...)
 * @param {number} [toleranceSeconds=300] - max allowed signature age
 * @returns {boolean}
 */
function verifyWebhookSignature(rawBody, signatureHeader, secret, toleranceSeconds = DEFAULT_TOLERANCE_SECONDS) {
  if (!rawBody || !signatureHeader || !secret) {
    return false;
  }

  let timestamp = null;
  let signature = null;
  for (const part of String(signatureHeader).split(',')) {
    const idx = part.indexOf('=');
    if (idx === -1) continue;
    const key = part.slice(0, idx);
    const value = part.slice(idx + 1);
    if (key === 't') timestamp = Number(value);
    else if (key === 'v1') signature = value;
  }

  if (!timestamp || !signature) {
    return false;
  }

  const age = Math.abs(Math.floor(Date.now() / 1000) - timestamp);
  if (age > toleranceSeconds) {
    return false;
  }

  const body = Buffer.isBuffer(rawBody) ? rawBody : Buffer.from(String(rawBody), 'utf8');
  const expected = crypto
    .createHmac('sha256', Buffer.from(secret, 'utf8'))
    .update(`${timestamp}.`)
    .update(body)
    .digest();

  let actual;
  try {
    actual = Buffer.from(signature, 'hex');
  } catch {
    return false;
  }

  return expected.length === actual.length && crypto.timingSafeEqual(expected, actual);
}

module.exports = {
  PageOpsClient,
  ScreenshotRequest,
  PageOpsException,
  WebhookEventTypes,
  WEBHOOK_SIGNATURE_HEADER,
  verifyWebhookSignature
};
