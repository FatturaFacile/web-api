<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

use Modules\AttendanceTracking\Domain\ValueObjects\GeofenceMatch;
use Modules\AttendanceTracking\Domain\ValueObjects\GeofenceSite;

/**
 * Checks one position against the virtual geofences of the company. Stateless on purpose: the position and the network name are inputs of a single
 * punch and nothing is kept (privacy by design, Garante Privacy and nLPD): there is no tracking between two punches.
 */
final class GeofenceVerificationService
{
    private const float EARTH_RADIUS_METERS = 6371008.8;

    /**
     * Great-circle distance in metres (haversine formula).
     */
    public function distanceMeters(float $latitudeA, float $longitudeA, float $latitudeB, float $longitudeB): float
    {
        $phiA = deg2rad($latitudeA);
        $phiB = deg2rad($latitudeB);
        $deltaPhi = deg2rad($latitudeB - $latitudeA);
        $deltaLambda = deg2rad($longitudeB - $longitudeA);

        $a = sin($deltaPhi / 2) ** 2 + cos($phiA) * cos($phiB) * sin($deltaLambda / 2) ** 2;

        return self::EARTH_RADIUS_METERS * 2 * atan2(sqrt($a), sqrt(1 - $a));
    }

    /**
     * The best site for a punch: the closest site whose radius holds the position, else the site of the Wi-Fi network, else the closest site
     * (reported as outside). A punch without position and network matches nothing.
     *
     * @param  list<GeofenceSite>  $sites
     */
    public function verify(array $sites, ?float $latitude, ?float $longitude, ?string $wifiSsid = null, ?string $preferredSiteId = null): GeofenceMatch
    {
        if ($preferredSiteId !== null) {
            $sites = array_values(array_filter($sites, static fn (GeofenceSite $site): bool => $site->id === $preferredSiteId));
        }

        $position = $latitude !== null && $longitude !== null;
        $closest = null;
        $closestDistance = null;
        $within = null;
        $withinDistance = null;
        $wifi = null;

        foreach ($sites as $site) {
            $distance = $position ? $this->distanceMeters($latitude, $longitude, $site->latitude, $site->longitude) : null;

            if ($distance !== null && ($closestDistance === null || $distance < $closestDistance)) {
                $closest = $site;
                $closestDistance = $distance;
            }

            if ($distance !== null && $distance <= $site->radiusMeters && ($withinDistance === null || $distance < $withinDistance)) {
                $within = $site;
                $withinDistance = $distance;
            }

            if ($wifi === null && $this->allowsSsid($site, $wifiSsid)) {
                $wifi = $site;
            }
        }

        if ($within !== null) {
            return new GeofenceMatch($within->id, true, $this->allowsSsid($within, $wifiSsid), (int) round((float) $withinDistance));
        }

        if ($wifi !== null) {
            $distance = $position ? (int) round($this->distanceMeters($latitude, $longitude, $wifi->latitude, $wifi->longitude)) : null;

            return new GeofenceMatch($wifi->id, false, true, $distance);
        }

        return new GeofenceMatch($closest?->id, false, false, $closestDistance === null ? null : (int) round($closestDistance));
    }

    private function allowsSsid(GeofenceSite $site, ?string $wifiSsid): bool
    {
        $ssid = $wifiSsid === null ? '' : mb_strtolower(trim($wifiSsid));

        return $ssid !== '' && in_array($ssid, array_map(static fn (string $allowed): string => mb_strtolower(trim($allowed)), $site->allowedWifiSsids), true);
    }
}
