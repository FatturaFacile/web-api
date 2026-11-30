<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Support;

use Illuminate\Http\Request;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;

/**
 * The client behind a request: its platform (header `X-Client-Platform`, else the user agent), a stable device fingerprint, the masked e-mail of an
 * attempt and the W3C trace id.
 */
final class ClientContext
{
    public static function platform(?Request $request): ClientPlatform
    {
        if ($request === null) {
            return ClientPlatform::PublicApi;
        }

        $declared = strtolower((string) $request->header('X-Client-Platform', ''));
        $byHeader = match ($declared) {
            'web', 'angular', 'spa' => ClientPlatform::Web,
            'wpf', 'wpfdesktop', 'desktop' => ClientPlatform::WpfDesktop,
            'flutter', 'mobile', 'fluttermobile' => ClientPlatform::FlutterMobile,
            'api', 'publicapi' => ClientPlatform::PublicApi,
            default => null,
        };

        if ($byHeader !== null) {
            return $byHeader;
        }

        $agent = strtolower((string) $request->userAgent());

        return match (true) {
            str_contains($agent, 'wpf') || str_contains($agent, 'fatturafacile-desktop') => ClientPlatform::WpfDesktop,
            str_contains($agent, 'dart/') || str_contains($agent, 'fatturafacile-mobile') || str_contains($agent, 'okhttp') || str_contains($agent, 'cfnetwork') => ClientPlatform::FlutterMobile,
            str_contains($agent, 'mozilla/') => ClientPlatform::Web,
            default => ClientPlatform::PublicApi,
        };
    }

    public static function fingerprint(?Request $request): ?string
    {
        if ($request === null) {
            return null;
        }

        $device = (string) $request->header('X-Device-Id', '');

        return hash('sha256', implode('|', [
            $device !== '' ? mb_substr($device, 0, 128) : '',
            (string) $request->userAgent(),
            (string) $request->header('Accept-Language', ''),
            self::platform($request)->value,
        ]));
    }

    /** `j***@example.com`: enough to recognise the account in an investigation, not enough to harvest addresses. */
    public static function maskEmail(?string $email): ?string
    {
        if ($email === null || $email === '') {
            return null;
        }

        $email = mb_strtolower(trim($email));

        if (! str_contains($email, '@')) {
            return mb_substr($email, 0, 1).'***';
        }

        [$local, $domain] = explode('@', $email, 2);

        return mb_substr($local, 0, 1).'***@'.mb_substr($domain, 0, 120);
    }

    public static function truncate(?string $value, int $length): ?string
    {
        return $value === null ? null : mb_substr($value, 0, $length);
    }
}
