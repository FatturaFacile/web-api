<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Services;

/**
 * Impossible travel: the great-circle distance between two consecutive successful authentications of a user, divided by the elapsed time, is faster
 * than a plane (default 900 km/h). Distances below the minimum are ignored: the geolocation of an address is only accurate to a city.
 */
final class ImpossibleTravelDetector
{
    private const EARTH_RADIUS_KM = 6371.0088;

    public function __construct(
        private readonly float $maxSpeedKmh = 900.0,
        private readonly float $minDistanceKm = 50.0,
    ) {}

    public function distanceKm(float $latA, float $lonA, float $latB, float $lonB): float
    {
        $dLat = deg2rad($latB - $latA);
        $dLon = deg2rad($lonB - $lonA);
        $a = sin($dLat / 2) ** 2 + cos(deg2rad($latA)) * cos(deg2rad($latB)) * sin($dLon / 2) ** 2;

        return self::EARTH_RADIUS_KM * 2 * atan2(sqrt($a), sqrt(1 - $a));
    }

    /**
     * @return array{distance_km: float, elapsed_seconds: int, speed_kmh: float}|null null when the travel is plausible
     */
    public function assess(float $latA, float $lonA, int $timestampA, float $latB, float $lonB, int $timestampB): ?array
    {
        $distance = $this->distanceKm($latA, $lonA, $latB, $lonB);

        if ($distance < $this->minDistanceKm) {
            return null;
        }

        $elapsed = max(1, abs($timestampB - $timestampA));
        $speed = $distance / ($elapsed / 3600);

        if ($speed <= $this->maxSpeedKmh) {
            return null;
        }

        return ['distance_km' => round($distance, 1), 'elapsed_seconds' => $elapsed, 'speed_kmh' => round($speed, 1)];
    }
}
