<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\ValueObjects;

/**
 * A site as the geofence check reads it.
 */
final readonly class GeofenceSite
{
    /**
     * @param  list<string>  $allowedWifiSsids
     */
    public function __construct(
        public string $id,
        public float $latitude,
        public float $longitude,
        public int $radiusMeters,
        public array $allowedWifiSsids = [],
    ) {}
}
