<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Services;

use Modules\CorporateInsurance\Domain\Enums\GeographicZone;

/**
 * Maps the country of a customer (ISO 3166-1 alpha-2) to the revenue zone of a policy declaration: Switzerland and Italy stay apart, the other EU
 * member states form one zone, the USA and Canada another (the zone insurers load most), the rest of the world the last.
 */
final class GeographicZoneResolver
{
    /**
     * @param  list<string>  $euCountries
     * @param  list<string>  $northAmericaCountries
     */
    public function __construct(private readonly array $euCountries, private readonly array $northAmericaCountries) {}

    public function resolve(?string $country, GeographicZone $fallback): GeographicZone
    {
        $code = strtoupper(trim((string) $country));

        if ($code === '') {
            return $fallback;
        }

        return match (true) {
            $code === 'CH' => GeographicZone::Switzerland,
            $code === 'IT' => GeographicZone::Italy,
            in_array($code, $this->euCountries, true) => GeographicZone::Eu,
            in_array($code, $this->northAmericaCountries, true) => GeographicZone::UsaCanada,
            default => GeographicZone::RestOfWorld,
        };
    }
}
