<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Support;

/**
 * Removes credentials, signature headers and bulky documents from anything that is logged or stored as a summary.
 */
final class PayloadRedactor
{
    private const array SECRET_KEYS = ['password', 'pin', 'token', 'secret', 'authorization', 'x-signature-user', 'x-signature-password', 'api_token', 'x-webhook-secret', 'proof_of_authority', 'document'];

    private const int MAX_STRING = 400;

    /**
     * @param  array<array-key, mixed>  $data
     * @return array<array-key, mixed>
     */
    public static function redact(array $data, int $depth = 0): array
    {
        $result = [];

        foreach ($data as $key => $value) {
            if (is_string($key) && self::isSecret($key)) {
                $result[$key] = '[redacted]';

                continue;
            }

            if (is_array($value)) {
                $result[$key] = $depth >= 6 ? '[truncated]' : self::redact($value, $depth + 1);

                continue;
            }

            if (is_string($value) && strlen($value) > self::MAX_STRING) {
                $result[$key] = substr($value, 0, self::MAX_STRING).'...['.strlen($value).' bytes]';

                continue;
            }

            $result[$key] = $value;
        }

        return $result;
    }

    private static function isSecret(string $key): bool
    {
        $key = strtolower($key);

        foreach (self::SECRET_KEYS as $secret) {
            if ($key === $secret || str_ends_with($key, '_'.$secret) || str_ends_with($key, '-'.$secret)) {
                return true;
            }
        }

        return false;
    }
}
