<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Services;

/**
 * Great-circle (haversine) distance between two WGS84 points, in meters.
 */
final class GeoDistance
{
    private const float EARTH_RADIUS_METERS = 6371008.8;

    public function meters(float $latA, float $lonA, float $latB, float $lonB): float
    {
        $dLat = deg2rad($latB - $latA);
        $dLon = deg2rad($lonB - $lonA);
        $a = sin($dLat / 2) ** 2 + cos(deg2rad($latA)) * cos(deg2rad($latB)) * sin($dLon / 2) ** 2;

        return round(self::EARTH_RADIUS_METERS * 2 * atan2(sqrt($a), sqrt(1 - $a)), 2);
    }
}
