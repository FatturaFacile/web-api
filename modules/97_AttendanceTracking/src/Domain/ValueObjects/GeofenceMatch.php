<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\ValueObjects;

/**
 * The result of the geofence check of one punch.
 */
final readonly class GeofenceMatch
{
    public function __construct(
        public ?string $siteId,
        public bool $withinGeofence,
        public bool $wifiMatched,
        public ?int $distanceMeters,
    ) {}

    /** The punch is verified on site by the position or by the Wi-Fi network of the site. */
    public function verified(): bool
    {
        return $this->withinGeofence || $this->wifiMatched;
    }
}
