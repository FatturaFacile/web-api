<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;

/**
 * Dynamic safety stock, reorder point and EOQ of an item in a warehouse on a calculation date, with the inputs they were computed from.
 *
 * @property string $stock_item_id
 * @property string $warehouse_id
 * @property Carbon $calculation_date
 * @property string|null $combined_quadrant
 * @property float $avg_daily_demand
 * @property float $seasonal_daily_demand
 * @property float $demand_std_dev
 * @property float $avg_lead_time_days
 * @property float $lead_time_std_dev_days
 * @property string $lead_time_source
 * @property int $lead_time_sample_size
 * @property float $target_service_level_pct
 * @property float $z_score
 * @property float $safety_stock_qty
 * @property float $reorder_point_qty
 * @property float $economic_order_quantity
 * @property float $annual_demand
 * @property float $ordering_cost
 * @property float $unit_holding_cost
 * @property float $unit_cost
 * @property float $current_stock_qty
 * @property float $available_stock_qty
 * @property float $needed_qty
 * @property float $suggested_po_qty
 * @property string $suggested_action
 */
final class SafetyStockCalculation extends BaseEnterpriseModel
{
    protected $table = 'safety_stock_calculations';

    protected function casts(): array
    {
        return [
            'calculation_date' => 'date',
            'avg_daily_demand' => 'float',
            'seasonal_daily_demand' => 'float',
            'demand_std_dev' => 'float',
            'avg_lead_time_days' => 'float',
            'lead_time_std_dev_days' => 'float',
            'lead_time_sample_size' => 'integer',
            'target_service_level_pct' => 'float',
            'z_score' => 'float',
            'safety_stock_qty' => 'float',
            'reorder_point_qty' => 'float',
            'economic_order_quantity' => 'float',
            'annual_demand' => 'float',
            'ordering_cost' => 'float',
            'unit_holding_cost' => 'float',
            'unit_cost' => 'float',
            'current_stock_qty' => 'float',
            'available_stock_qty' => 'float',
            'needed_qty' => 'float',
            'suggested_po_qty' => 'float',
        ];
    }

    /**
     * The rows of the latest calculation of each warehouse (a warehouse recalculated alone has its own latest date).
     *
     * @param  Builder<SafetyStockCalculation>  $query
     */
    public function scopeLatestPerWarehouse(Builder $query): void
    {
        $query->whereRaw('safety_stock_calculations.calculation_date = (SELECT MAX(latest.calculation_date) FROM safety_stock_calculations latest WHERE latest.warehouse_id = safety_stock_calculations.warehouse_id AND latest.tenant_id = safety_stock_calculations.tenant_id AND latest.deleted_at IS NULL)');
    }

    /**
     * Below the reorder point: the available stock is at or under it (and the item has one).
     */
    public function isBelowReorderPoint(): bool
    {
        return $this->reorder_point_qty > 0.0 && $this->available_stock_qty <= $this->reorder_point_qty;
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }
}
