<?php

declare(strict_types=1);

namespace Modules\Observability\Alerting;

/**
 * SSRF guard of the webhook channels: HTTPS only, no credentials in the URL, no localhost / private / link-local literal and no internal host names.
 */
final class WebhookTargetGuard
{
    public static function isAllowed(string $url): bool
    {
        $parts = parse_url($url);

        if (! is_array($parts) || ($parts['scheme'] ?? '') !== 'https' || ! isset($parts['host']) || isset($parts['user']) || isset($parts['pass'])) {
            return false;
        }

        $host = strtolower(trim($parts['host'], '[]'));
        $isIp = filter_var($host, FILTER_VALIDATE_IP) !== false;

        if ($isIp) {
            return filter_var($host, FILTER_VALIDATE_IP, FILTER_FLAG_NO_PRIV_RANGE | FILTER_FLAG_NO_RES_RANGE) !== false;
        }

        if (! str_contains($host, '.')) {
            return false;
        }

        foreach (['.localhost', '.local', '.internal', '.lan'] as $suffix) {
            if (str_ends_with($host, $suffix)) {
                return false;
            }
        }

        return $host !== 'localhost';
    }
}
