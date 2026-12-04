<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Result of one cost center in a run: primary, imputed and secondary costs, hours, rates and the three variances.
 *
 * @property string $run_id
 * @property string $cost_center_id
 * @property string $primary_fixed_costs
 * @property string $primary_variable_costs
 * @property string $kalkulatorische_costs
 * @property string $secondary_received_costs
 * @property string $secondary_ceded_costs
 * @property string $total_allocated_cost
 * @property string $actual_hours
 * @property string $standard_hours_allowed
 * @property string $capacity_normal_hours
 * @property string $actual_hourly_rate
 * @property string $standard_hourly_rate
 * @property string $price_variance
 * @property string $efficiency_variance
 * @property string $volume_absorption_variance
 */
final class CostCenterPeriodResult extends BaseEnterpriseModel
{
    protected $table = 'cost_center_period_results';

    protected function casts(): array
    {
        return [
            'primary_fixed_costs' => 'decimal:4',
            'primary_variable_costs' => 'decimal:4',
            'kalkulatorische_costs' => 'decimal:4',
            'secondary_received_costs' => 'decimal:4',
            'secondary_ceded_costs' => 'decimal:4',
            'total_allocated_cost' => 'decimal:4',
            'actual_hours' => 'decimal:6',
            'standard_hours_allowed' => 'decimal:6',
            'capacity_normal_hours' => 'decimal:6',
            'actual_hourly_rate' => 'decimal:6',
            'standard_hourly_rate' => 'decimal:6',
            'price_variance' => 'decimal:4',
            'efficiency_variance' => 'decimal:4',
            'volume_absorption_variance' => 'decimal:4',
        ];
    }

    /** @return BelongsTo<CostAllocationCascadeRun, $this> */
    public function run(): BelongsTo
    {
        return $this->belongsTo(CostAllocationCascadeRun::class, 'run_id');
    }

    /** @return BelongsTo<IndustrialCostCenter, $this> */
    public function costCenter(): BelongsTo
    {
        return $this->belongsTo(IndustrialCostCenter::class, 'cost_center_id');
    }
}
