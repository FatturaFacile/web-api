<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Queries;

/**
 * The vehicle 360 view: specifications, inspection countdown with the rule indicator (CH 5-3-2, IT 4-2), active tire deposits, open work orders and the
 * service book timeline.
 */
final readonly class VehicleOverviewQuery
{
    public function __construct(public string $vehicleId, public int $historyLimit = 25)
    {
    }
}
