<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Queries;

use Carbon\CarbonImmutable;

/**
 * Free appointment slots of a day for a kind of bay, with the tire hotel readiness of the vehicle (customer facing booking widget).
 */
final readonly class BookingSlotsQuery
{
    public function __construct(
        public CarbonImmutable $date,
        public string $bayType,
        public ?int $durationMinutes = null,
        public ?string $vehicleId = null,
        public ?string $plate = null,
    ) {
    }
}
