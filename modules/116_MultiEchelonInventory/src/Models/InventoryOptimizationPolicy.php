<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Inventory\Models\Warehouse;

/**
 * Optimization policy of a company (warehouse_id null) or of one warehouse / branch (overrides the company policy).
 *
 * @property string|null $warehouse_id
 * @property string $abc_criterion
 * @property float $abc_a_pct
 * @property float $abc_b_pct
 * @property float $abc_c_pct
 * @property int $lookback_months
 * @property float $xyz_x_max_cv
 * @property float $xyz_y_max_cv
 * @property float $intermittent_zero_ratio
 * @property float $croston_alpha
 * @property array<string, float> $service_levels
 * @property int $excess_stock_days
 * @property float $ordering_cost
 * @property float $holding_cost_rate_pct
 * @property int $review_period_days
 * @property int $default_lead_time_days
 * @property bool $is_active
 */
final class InventoryOptimizationPolicy extends BaseEnterpriseModel
{
    protected $table = 'inventory_optimization_policies';

    protected function casts(): array
    {
        return [
            'abc_a_pct' => 'float',
            'abc_b_pct' => 'float',
            'abc_c_pct' => 'float',
            'lookback_months' => 'integer',
            'xyz_x_max_cv' => 'float',
            'xyz_y_max_cv' => 'float',
            'intermittent_zero_ratio' => 'float',
            'croston_alpha' => 'float',
            'service_levels' => 'array',
            'excess_stock_days' => 'integer',
            'ordering_cost' => 'float',
            'holding_cost_rate_pct' => 'float',
            'review_period_days' => 'integer',
            'default_lead_time_days' => 'integer',
            'is_active' => 'boolean',
        ];
    }

    /**
     * Target service level of a quadrant in percent.
     */
    public function serviceLevel(string $quadrant): float
    {
        return (float) ($this->service_levels[$quadrant] ?? 95.0);
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }
}
