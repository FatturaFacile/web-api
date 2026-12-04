<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;

/**
 * @mixin SafetyStockCalculation
 */
final class ParameterResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'stock_item_id' => $this->stock_item_id,
            'sku' => $this->item?->sku,
            'name' => $this->item?->name,
            'warehouse_id' => $this->warehouse_id,
            'warehouse_name' => $this->warehouse?->name,
            'quadrant' => $this->combined_quadrant,
            'calculation_date' => $this->calculation_date->toDateString(),
            'avg_daily_demand' => $this->avg_daily_demand,
            'seasonal_daily_demand' => $this->seasonal_daily_demand,
            'demand_std_dev' => $this->demand_std_dev,
            'avg_lead_time_days' => $this->avg_lead_time_days,
            'lead_time_std_dev_days' => $this->lead_time_std_dev_days,
            'target_service_level_pct' => $this->target_service_level_pct,
            'z_score' => $this->z_score,
            'safety_stock_qty' => $this->safety_stock_qty,
            'reorder_point_qty' => $this->reorder_point_qty,
            'economic_order_quantity' => $this->economic_order_quantity,
            'annual_demand' => $this->annual_demand,
            'ordering_cost' => $this->ordering_cost,
            'unit_holding_cost' => $this->unit_holding_cost,
            'current_stock_qty' => $this->current_stock_qty,
            'needed_qty' => $this->needed_qty,
            'suggested_po_qty' => $this->suggested_po_qty,
            'suggested_action' => $this->suggested_action,
            'below_rop' => $this->isBelowReorderPoint(),
        ];
    }
}
