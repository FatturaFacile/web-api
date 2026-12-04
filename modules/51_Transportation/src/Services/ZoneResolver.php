<?php

declare(strict_types=1);

namespace Modules\Transportation\Services;

use Illuminate\Support\Str;
use Modules\Transportation\Models\TmsZone;
use Modules\Transportation\Models\TmsZonePrefix;

/**
 * Resolves the rating zone of an address from its country and postcode: among the postcode prefixes of the country (the global reference ones and
 * the ones of the company) the longest prefix the postcode starts with wins, and a prefix of the company wins over a global one of the same length.
 * Only active zones count. Without a match the caller keeps the free-text zone of the order.
 */
final class ZoneResolver
{
    public function resolve(string $tenantId, ?string $country, ?string $postcode): ?string
    {
        if ($country === null || $postcode === null) {
            return null;
        }

        $normalized = $this->normalize($postcode);
        $code = Str::upper(trim($country));

        if ($normalized === '' || $code === '') {
            return null;
        }

        $best = null;
        $bestLength = -1;
        $bestOwn = false;

        $prefixes = TmsZonePrefix::query()
            ->where('country', $code)
            ->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->with('zone')
            ->get();

        foreach ($prefixes as $prefix) {
            $zone = $prefix->zone;
            $needle = $this->normalize($prefix->postcode_prefix);

            if (! $zone instanceof TmsZone || ! $zone->is_active || $needle === '' || ! str_starts_with($normalized, $needle)) {
                continue;
            }

            $own = $prefix->tenant_id !== null;
            $length = strlen($needle);

            if ($length > $bestLength || ($length === $bestLength && $own && ! $bestOwn)) {
                $best = $zone;
                $bestLength = $length;
                $bestOwn = $own;
            }
        }

        return $best?->code;
    }

    private function normalize(string $postcode): string
    {
        return Str::upper((string) preg_replace('/[\s-]+/', '', $postcode));
    }
}
