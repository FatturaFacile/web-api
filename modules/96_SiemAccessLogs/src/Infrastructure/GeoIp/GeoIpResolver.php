<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Infrastructure\GeoIp;

use Illuminate\Http\Request;
use Modules\SiemAccessLogs\Domain\ValueObjects\GeoLocation;

/**
 * Port of the address geolocation. An adapter never throws: an address it cannot resolve is {@see GeoLocation::unknown()}.
 */
interface GeoIpResolver
{
    public function resolve(?string $ipAddress, ?Request $request = null): GeoLocation;
}
