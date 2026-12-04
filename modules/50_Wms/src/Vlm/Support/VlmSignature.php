<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Support;

/**
 * Signature of the callbacks a lift gateway sends back: `X-VLM-Signature: sha256=<hex hmac of the raw body>` with the callback
 * secret of the device as key.
 */
final class VlmSignature
{
    public const string Header = 'X-VLM-Signature';

    public static function sign(string $body, string $secret): string
    {
        return 'sha256='.hash_hmac('sha256', $body, $secret);
    }

    public static function verify(string $body, ?string $signature, ?string $secret): bool
    {
        if ($secret === null || $secret === '' || $signature === null || $signature === '') {
            return false;
        }

        return hash_equals(self::sign($body, $secret), $signature);
    }
}
