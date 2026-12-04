<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Queries;

use Carbon\CarbonImmutable;

/**
 * The planner: the bays with the work orders booked on them in a date range.
 */
final readonly class PlannerQuery
{
    public function __construct(public CarbonImmutable $from, public CarbonImmutable $to, public ?string $bayType = null)
    {
    }
}
