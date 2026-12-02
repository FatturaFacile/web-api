<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Services;

/**
 * Matches the destination of a sale (country, canton, region, province) and the emitting branch against the zones of a geographic price list. A list without
 * zones applies everywhere. The specificity ranks lists with the same priority: branch > canton / province > region > country > everywhere.
 */
final class GeoZoneMatcher
{
    /**
     * @param  array<string, mixed>|null  $zones  {"countries": [], "cantons": [], "regions": [], "provinces": [], "branch_ids": []}
     * @param  array{country?: string|null, canton?: string|null, region?: string|null, province?: string|null, branch_id?: string|null}  $destination
     * @return int|null The specificity when the list applies, null when it does not.
     */
    public static function specificity(?array $zones, array $destination): ?int
    {
        $zones = self::normalize($zones);

        if (array_filter($zones) === []) {
            return 0;
        }

        $score = null;
        $checks = [
            'branch_ids' => [4, $destination['branch_id'] ?? null],
            'cantons' => [3, $destination['canton'] ?? null],
            'provinces' => [3, $destination['province'] ?? null],
            'regions' => [2, $destination['region'] ?? null],
            'countries' => [1, $destination['country'] ?? null],
        ];

        foreach ($checks as $key => [$weight, $value]) {
            if ($zones[$key] === [] || $value === null || $value === '') {
                continue;
            }

            if (in_array(self::canonical($key, (string) $value), $zones[$key], true)) {
                $score = max($score ?? 0, $weight);
            }
        }

        return $score;
    }

    /**
     * @param  array<string, mixed>|null  $zones
     * @return array{countries: list<string>, cantons: list<string>, regions: list<string>, provinces: list<string>, branch_ids: list<string>}
     */
    public static function normalize(?array $zones): array
    {
        $result = [];

        foreach (['countries', 'cantons', 'regions', 'provinces', 'branch_ids'] as $key) {
            $items = is_array($zones[$key] ?? null) ? $zones[$key] : [];
            $result[$key] = array_values(array_unique(array_map(static fn (mixed $item): string => self::canonical($key, (string) $item), array_filter($items, static fn (mixed $item): bool => is_scalar($item) && trim((string) $item) !== ''))));
        }

        return $result;
    }

    private static function canonical(string $key, string $value): string
    {
        $value = trim($value);

        return $key === 'branch_ids' ? $value : mb_strtoupper($value);
    }
}
