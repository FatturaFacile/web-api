<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Queries;

/**
 * Total cost of ownership, cost per km, fuel efficiency and lease mileage projection of the fleet (or of one vehicle) for a period
 * (the last twelve months when no period is given).
 */
final readonly class GetFleetCostPerKmAnalyticsQuery
{
    public function __construct(
        public string $tenantId,
        public ?string $from = null,
        public ?string $to = null,
        public ?string $vehicleId = null,
    ) {}
}
