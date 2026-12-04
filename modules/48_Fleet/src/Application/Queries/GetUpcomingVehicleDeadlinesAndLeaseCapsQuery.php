<?php

declare(strict_types=1);

namespace Modules\Fleet\Application\Queries;

/**
 * The deadlines that expire within 60, 30 and 7 days, the overdue ones, and the vehicles that approach or exceed their lease mileage cap.
 */
final readonly class GetUpcomingVehicleDeadlinesAndLeaseCapsQuery
{
    public function __construct(public string $tenantId, public ?string $vehicleId = null) {}
}
