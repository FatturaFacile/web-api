<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Infrastructure;

use Illuminate\Support\Facades\Storage;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;
use Throwable;

/**
 * The stationery of a brand as render data: the logos as data URIs (the PDF engine never fetches remote or arbitrary local files) and the bank accounts.
 */
final class BrandAssets
{
    private const int MAX_BYTES = 2_097_152;

    private const array MIME = ['png' => 'image/png', 'jpg' => 'image/jpeg', 'jpeg' => 'image/jpeg', 'gif' => 'image/gif', 'svg' => 'image/svg+xml'];

    /**
     * @return array<string, mixed>
     */
    public function data(?TenantLetterheadProfile $profile, string $fallbackName): array
    {
        return [
            'Name' => $profile === null ? $fallbackName : $profile->brand_name,
            'Logo' => $profile === null ? null : $this->dataUri($profile->logo_asset_path),
            'SecondaryLogo' => $profile === null ? null : $this->dataUri($profile->secondary_logo_path),
            'IbanChf' => $profile?->iban_chf,
            'IbanEur' => $profile?->iban_eur,
            'QrIban' => $profile?->qr_iban,
            'PrimaryColor' => $profile?->primary_color_hex,
            'AccentColor' => $profile?->accent_color_hex,
        ];
    }

    public function dataUri(?string $path): ?string
    {
        if ($path === null || $path === '' || str_contains($path, '..') || preg_match('~^[a-z][a-z0-9+.-]*:~i', $path) === 1) {
            return null;
        }

        $mime = self::MIME[strtolower(pathinfo($path, PATHINFO_EXTENSION))] ?? null;

        if ($mime === null) {
            return null;
        }

        try {
            $disk = Storage::disk();

            if (! $disk->exists($path) || $disk->size($path) > self::MAX_BYTES) {
                return null;
            }

            return 'data:'.$mime.';base64,'.base64_encode((string) $disk->get($path));
        } catch (Throwable) {
            return null;
        }
    }
}
