<?php

declare(strict_types=1);

namespace Modules\Integrations\Webhooks;

/**
 * Signs and verifies webhook payloads: HMAC-SHA256 over "{timestamp}.{raw body}" keyed with the signing secret of the
 * endpoint (the whole string, "whsec_" prefix included), sent as
 *
 *     X-FF-Webhook-Signature: t=1731312000,v1=<hex>[,v1=<hex>]
 *
 * The scheme is the one popularised by Stripe ("t=" and "v1=" elements) so existing verification helpers port easily; it
 * is not Stripe's header, and the header name is ours. While a rotated secret overlaps, the header carries one v1 value
 * per valid secret and the receiver accepts the request when any of them matches.
 */
final class WebhookSigner
{
    public const string SignatureHeader = 'X-FF-Webhook-Signature';

    /**
     * Companion header with the plain body signature most receivers already know ("sha256=<hex>" over the raw body, as
     * GitHub does): HMAC-SHA256 of the raw body keyed with the signing secret. It carries no timestamp, so it does not
     * protect against replays: receivers that need that use X-FF-Webhook-Signature, or check X-Webhook-Timestamp
     * (which is the "t" of the signed header and therefore not covered by this signature).
     */
    public const string PlainSignatureHeader = 'X-Webhook-Signature';

    /**
     * "sha256=<hex>" for every valid secret, comma separated: while a rotated secret overlaps the receiver accepts the
     * request when any of them matches.
     *
     * @param  list<string>  $secrets
     */
    public function plainHeader(string $body, array $secrets): string
    {
        return implode(',', array_map(static fn (string $secret): string => 'sha256='.self::plainSignature($body, $secret), $secrets));
    }

    public static function plainSignature(string $body, string $secret): string
    {
        return hash_hmac('sha256', $body, $secret);
    }

    /**
     * Reference verification of X-Webhook-Signature (constant-time comparison against every "sha256=" element).
     */
    public static function verifyPlain(string $header, string $body, string $secret): bool
    {
        $expected = self::plainSignature($body, $secret);

        foreach (explode(',', $header) as $element) {
            $element = trim($element);

            if (str_starts_with($element, 'sha256=') && hash_equals($expected, substr($element, 7))) {
                return true;
            }
        }

        return false;
    }

    /**
     * @param  list<string>  $secrets
     */
    public function header(int $timestamp, string $body, array $secrets): string
    {
        $parts = ["t={$timestamp}"];

        foreach ($secrets as $secret) {
            $parts[] = 'v1='.self::signature($timestamp, $body, $secret);
        }

        return implode(',', $parts);
    }

    public static function signature(int $timestamp, string $body, string $secret): string
    {
        return hash_hmac('sha256', $timestamp.'.'.$body, $secret);
    }

    /**
     * The verification a receiver must perform, kept here as the reference implementation (and used by the tests).
     * Constant-time comparison; a timestamp further than $toleranceSeconds from now is rejected to stop replays.
     */
    public static function verify(string $header, string $body, string $secret, int $toleranceSeconds = 300, ?int $now = null): bool
    {
        $timestamp = null;
        $signatures = [];

        foreach (explode(',', $header) as $element) {
            [$key, $value] = array_pad(explode('=', trim($element), 2), 2, '');

            if ($key === 't' && ctype_digit($value)) {
                $timestamp = (int) $value;
            } elseif ($key === 'v1' && $value !== '') {
                $signatures[] = $value;
            }
        }

        if ($timestamp === null || $signatures === [] || abs(($now ?? time()) - $timestamp) > $toleranceSeconds) {
            return false;
        }

        $expected = self::signature($timestamp, $body, $secret);

        foreach ($signatures as $signature) {
            if (hash_equals($expected, $signature)) {
                return true;
            }
        }

        return false;
    }
}
