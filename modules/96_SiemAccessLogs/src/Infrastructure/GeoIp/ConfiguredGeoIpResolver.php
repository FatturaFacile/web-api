<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Infrastructure\GeoIp;

use Illuminate\Http\Request;
use Modules\SiemAccessLogs\Domain\ValueObjects\GeoLocation;

/**
 * Offline geolocation: the headers of a trusted edge (`CF-IPCountry`, `X-Geo-City`, `X-Geo-Latitude`, `X-Geo-Longitude`) when `siem.geoip.trust_headers`
 * is on, then the static CIDR / address table of `siem.geoip.overrides`. An address found in neither is unknown (the system keeps working without a
 * GeoIP database; a MaxMind adapter only has to implement {@see GeoIpResolver}).
 */
final class ConfiguredGeoIpResolver implements GeoIpResolver
{
    public function resolve(?string $ipAddress, ?Request $request = null): GeoLocation
    {
        if ($ipAddress === null || $ipAddress === '') {
            return GeoLocation::unknown();
        }

        $fromEdge = $this->fromTrustedHeaders($request);

        if ($fromEdge !== null) {
            return $fromEdge;
        }

        foreach ((array) config('siem.geoip.overrides', []) as $range => $location) {
            if (is_string($range) && is_array($location) && $this->matches($ipAddress, $range)) {
                return new GeoLocation(
                    isset($location['country']) ? strtoupper(substr((string) $location['country'], 0, 2)) : null,
                    isset($location['city']) ? (string) $location['city'] : null,
                    isset($location['latitude']) ? (float) $location['latitude'] : null,
                    isset($location['longitude']) ? (float) $location['longitude'] : null,
                );
            }
        }

        return GeoLocation::unknown();
    }

    private function fromTrustedHeaders(?Request $request): ?GeoLocation
    {
        if ($request === null || ! (bool) config('siem.geoip.trust_headers', false)) {
            return null;
        }

        $country = $request->header('CF-IPCountry');

        if (! is_string($country) || preg_match('/^[A-Za-z]{2}$/', $country) !== 1) {
            return null;
        }

        $latitude = $request->header('X-Geo-Latitude');
        $longitude = $request->header('X-Geo-Longitude');
        $city = $request->header('X-Geo-City');

        return new GeoLocation(
            strtoupper($country),
            is_string($city) && $city !== '' ? mb_substr($city, 0, 120) : null,
            is_numeric($latitude) && abs((float) $latitude) <= 90 ? (float) $latitude : null,
            is_numeric($longitude) && abs((float) $longitude) <= 180 ? (float) $longitude : null,
        );
    }

    private function matches(string $ip, string $range): bool
    {
        if (! str_contains($range, '/')) {
            return $ip === $range;
        }

        [$subnet, $bits] = explode('/', $range, 2);
        $ipBinary = @inet_pton($ip);
        $subnetBinary = @inet_pton($subnet);

        if ($ipBinary === false || $subnetBinary === false || strlen($ipBinary) !== strlen($subnetBinary)) {
            return false;
        }

        $bits = (int) $bits;
        $fullBytes = intdiv($bits, 8);
        $remainder = $bits % 8;

        if (substr($ipBinary, 0, $fullBytes) !== substr($subnetBinary, 0, $fullBytes)) {
            return false;
        }

        if ($remainder === 0) {
            return true;
        }

        $mask = (0xFF << (8 - $remainder)) & 0xFF;

        return (ord($ipBinary[$fullBytes]) & $mask) === (ord($subnetBinary[$fullBytes]) & $mask);
    }
}
