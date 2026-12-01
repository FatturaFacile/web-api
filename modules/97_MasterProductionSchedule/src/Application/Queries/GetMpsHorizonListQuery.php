<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Queries;

/**
 * Lists the planning horizons of the tenant with their item and bucket counts.
 */
final readonly class GetMpsHorizonListQuery
{
    public function __construct(public string $tenantId, public bool $activeOnly = false) {}
}
