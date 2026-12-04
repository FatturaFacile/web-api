<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;

/**
 * @mixin ProductionOrderCostLedger
 */
final class OrderCostLedgerResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $order = $this->relationLoaded('productionOrder') ? $this->productionOrder : null;
        $amounts = [];
        foreach ([
            'planned_material_cost', 'actual_material_cost', 'planned_labor_cost', 'actual_labor_cost', 'planned_machine_cost', 'actual_machine_cost',
            'planned_subcontracting_cost', 'actual_subcontracting_cost', 'planned_overhead_cost', 'applied_overhead_cost', 'co_product_allocated_cost',
            'by_product_scrap_credit', 'current_wip_balance', 'settled_finished_goods_value', 'total_variance_amount', 'planned_labor_minutes',
            'actual_labor_minutes', 'planned_machine_minutes', 'actual_machine_minutes', 'actual_unit_cost', 'standard_unit_cost', 'target_quantity',
            'completed_quantity', 'scrapped_quantity',
        ] as $column) {
            $amounts[$column] = (float) $this->getAttribute($column);
        }

        return [
            'id' => $this->id,
            'production_order_id' => $this->production_order_id,
            'order_number' => $order?->order_number,
            'order_status' => $order?->status,
            'item_code' => $order?->relationLoaded('mfgItem') ? $order->mfgItem?->item_code : null,
            'item_name' => $order?->relationLoaded('mfgItem') ? $order->mfgItem?->name : null,
            'standard_cost_rollup_version_id' => $this->standard_cost_rollup_version_id,
            'valuation_method' => $this->valuation_method->value,
            'status' => $this->status->value,
            'currency_code' => $this->currency_code,
            'post_to_gl' => (bool) $this->post_to_gl,
            'settled_at' => $this->settled_at?->toIso8601String(),
            'settled_by' => $this->settled_by,
            'settlement_journal_entry_id' => $this->settlement_journal_entry_id,
        ] + $amounts;
    }
}
