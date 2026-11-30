<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\ValueObjects;

/**
 * Where an address is: country (ISO 3166-1 alpha-2), city and coordinates; every part is optional (an address may not be resolvable).
 */
final readonly class GeoLocation
{
    public function __construct(
        public ?string $countryCode = null,
        public ?string $city = null,
        public ?float $latitude = null,
        public ?float $longitude = null,
    ) {}

    public static function unknown(): self
    {
        return new self;
    }

    public function hasCoordinates(): bool
    {
        return $this->latitude !== null && $this->longitude !== null;
    }
}
