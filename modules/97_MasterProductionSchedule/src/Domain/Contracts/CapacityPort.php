<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Contracts;

use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketPeriod;
use Modules\MasterProductionSchedule\Domain\ValueObjects\RoutingLoad;

/**
 * Routings and work centre capacity of the manufacturing module (Mod 061).
 */
interface CapacityPort
{
    /**
     * Time per unit and lot at each work centre of the default routing of each item.
     *
     * @param  list<string>  $mfgItemIds
     * @return array<string, list<RoutingLoad>> by item id
     */
    public function routingLoads(string $tenantId, array $mfgItemIds): array;

    /**
     * Hours each work centre offers per bucket index: shift capacity x efficiency x availability x parallel units, on the
     * working days of the centre's own calendar (or of the given one).
     *
     * @param  list<string>  $workCenterIds
     * @param  list<BucketPeriod>  $periods
     * @return array<string, array{name: string, hours: array<int, float>}> by work centre id
     */
    public function availableHours(string $tenantId, array $workCenterIds, array $periods, ?string $fallbackCalendarId): array;
}
