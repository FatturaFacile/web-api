<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Illuminate\Database\Eloquent\Collection;
use Modules\MasterProductionSchedule\Application\Queries\GetMpsHorizonListQuery;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;

/**
 * The planning horizons of the tenant, newest window first, with the number of items planned in each.
 */
final class GetMpsHorizonListHandler
{
    /**
     * @return Collection<int, MpsPlanningHorizon>
     */
    public function handle(GetMpsHorizonListQuery $query): Collection
    {
        return MpsPlanningHorizon::query()->where('tenant_id', $query->tenantId)
            ->when($query->activeOnly, static fn ($builder) => $builder->where('is_active', true))
            ->withCount('schedules')
            ->orderByDesc('horizon_start')->orderBy('code')->get();
    }
}
