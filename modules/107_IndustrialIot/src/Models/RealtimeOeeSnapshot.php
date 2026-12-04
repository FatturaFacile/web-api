<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * OEE of a machine over a period (the open shift / work order window), refreshed on every ingestion.
 *
 * @property string $gateway_id
 * @property string|null $work_center_id
 * @property string|null $work_order_id
 * @property string|null $shift_id
 * @property CarbonInterface $period_start
 * @property CarbonInterface $period_end
 * @property int $planned_production_seconds
 * @property int $actual_run_seconds
 * @property int $downtime_seconds
 * @property int $micro_stop_seconds
 * @property int $good_parts_count
 * @property int $scrap_parts_count
 * @property string $availability_pct
 * @property string $performance_pct
 * @property string $quality_pct
 * @property string $total_oee_pct
 * @property string $total_energy_kwh
 * @property string $energy_kwh_per_produced_unit
 * @property string $allocated_energy_cost
 */
final class RealtimeOeeSnapshot extends BaseEnterpriseModel
{
    protected $table = 'realtime_oee_snapshots';

    protected function casts(): array
    {
        return [
            'period_start' => 'datetime',
            'period_end' => 'datetime',
            'planned_production_seconds' => 'integer',
            'actual_run_seconds' => 'integer',
            'downtime_seconds' => 'integer',
            'micro_stop_seconds' => 'integer',
            'good_parts_count' => 'integer',
            'scrap_parts_count' => 'integer',
            'availability_pct' => 'decimal:2',
            'performance_pct' => 'decimal:2',
            'quality_pct' => 'decimal:2',
            'total_oee_pct' => 'decimal:2',
            'total_energy_kwh' => 'decimal:4',
            'energy_kwh_per_produced_unit' => 'decimal:6',
            'allocated_energy_cost' => 'decimal:4',
        ];
    }

    /** @return BelongsTo<IoTGateway, $this> */
    public function gateway(): BelongsTo
    {
        return $this->belongsTo(IoTGateway::class, 'gateway_id');
    }
}
