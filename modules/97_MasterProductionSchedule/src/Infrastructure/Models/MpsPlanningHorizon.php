<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\MasterProductionSchedule\Domain\Enums\BucketGranularity;
use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;

/**
 * A planning horizon: the window, the bucket granularity, the three time fences, the default forecast consumption rule and
 * the factory calendar of the master production schedule.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $code
 * @property string $name
 * @property bool $is_active
 * @property Carbon $horizon_start
 * @property Carbon $horizon_end
 * @property Carbon $anchor_date
 * @property BucketGranularity $bucket_granularity
 * @property int $frozen_time_fence_days
 * @property int $slushy_time_fence_days
 * @property int $liquid_time_fence_days
 * @property NetDemandConsumptionRule $net_demand_consumption_rule
 * @property int $consumption_backward_buckets
 * @property int $consumption_forward_buckets
 * @property string|null $working_calendar_id
 * @property Carbon|null $last_import_at
 * @property Carbon|null $last_recalculated_at
 * @property Carbon|null $released_at
 */
final class MpsPlanningHorizon extends BaseEnterpriseModel
{
    protected $table = 'mps_planning_horizons';

    protected function casts(): array
    {
        return [
            'is_active' => 'boolean',
            'horizon_start' => 'date',
            'horizon_end' => 'date',
            'anchor_date' => 'date',
            'bucket_granularity' => BucketGranularity::class,
            'frozen_time_fence_days' => 'integer',
            'slushy_time_fence_days' => 'integer',
            'liquid_time_fence_days' => 'integer',
            'net_demand_consumption_rule' => NetDemandConsumptionRule::class,
            'consumption_backward_buckets' => 'integer',
            'consumption_forward_buckets' => 'integer',
            'last_import_at' => 'datetime',
            'last_recalculated_at' => 'datetime',
            'released_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<MpsItemSchedule, $this>
     */
    public function schedules(): HasMany
    {
        return $this->hasMany(MpsItemSchedule::class, 'mps_planning_horizon_id');
    }
}
