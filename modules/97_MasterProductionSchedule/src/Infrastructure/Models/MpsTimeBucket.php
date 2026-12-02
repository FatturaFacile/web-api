<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\MasterProductionSchedule\Domain\Enums\TimeFenceZone;

/**
 * One period of an item schedule: forecast, firm orders, netting, suggested and confirmed receipt, PAB and ATP.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $mps_item_schedule_id
 * @property string $mps_planning_horizon_id
 * @property int $bucket_index
 * @property Carbon $period_start
 * @property Carbon $period_end
 * @property int $working_days_count
 * @property TimeFenceZone $time_fence_zone
 * @property bool $is_frozen
 * @property bool $is_manually_locked
 * @property string $forecast_demand_qty
 * @property bool $forecast_is_manual
 * @property string $firm_sales_order_qty
 * @property string $consumed_forecast_qty
 * @property string $net_demand_qty
 * @property string $suggested_mps_receipt_qty
 * @property string|null $confirmed_mps_receipt_qty
 * @property bool $confirmed_is_manual
 * @property string $projected_available_balance_pab
 * @property string|null $available_to_promise_atp
 * @property string|null $override_reason
 * @property Carbon|null $released_at
 * @property-read MpsItemSchedule|null $schedule
 */
final class MpsTimeBucket extends BaseEnterpriseModel
{
    protected $table = 'mps_time_buckets';

    /**
     * Mirrors the column defaults so a bucket that was just built and saved reads the same values in memory as after a reload.
     *
     * @var array<string, mixed>
     */
    protected $attributes = [
        'is_frozen' => false,
        'is_manually_locked' => false,
        'forecast_is_manual' => false,
        'confirmed_is_manual' => false,
    ];

    protected function casts(): array
    {
        return [
            'bucket_index' => 'integer',
            'period_start' => 'date',
            'period_end' => 'date',
            'working_days_count' => 'integer',
            'time_fence_zone' => TimeFenceZone::class,
            'is_frozen' => 'boolean',
            'is_manually_locked' => 'boolean',
            'forecast_demand_qty' => 'decimal:4',
            'forecast_is_manual' => 'boolean',
            'firm_sales_order_qty' => 'decimal:4',
            'consumed_forecast_qty' => 'decimal:4',
            'net_demand_qty' => 'decimal:4',
            'suggested_mps_receipt_qty' => 'decimal:4',
            'confirmed_mps_receipt_qty' => 'decimal:4',
            'confirmed_is_manual' => 'boolean',
            'projected_available_balance_pab' => 'decimal:4',
            'available_to_promise_atp' => 'decimal:4',
            'released_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<MpsItemSchedule, $this>
     */
    public function schedule(): BelongsTo
    {
        return $this->belongsTo(MpsItemSchedule::class, 'mps_item_schedule_id');
    }
}
