<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Queries;

/**
 * Rough-cut capacity load per critical work centre and bucket of a horizon.
 */
final readonly class GetMpsRccpCapacitySummaryQuery
{
    public function __construct(public string $tenantId, public string $horizonId) {}
}
