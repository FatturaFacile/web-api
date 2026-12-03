<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialCostAccounting\Models\WipInventoryValuation;

/**
 * @mixin WipInventoryValuation
 */
final class WipValuationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'fiscal_year' => (int) $this->fiscal_year,
            'period_month' => (int) $this->period_month,
            'accounting_standard' => $this->accounting_standard->value,
            'warehouse_id' => $this->warehouse_id,
            'product_id' => $this->product_id,
            'product_label' => $this->product_label,
            'item_type' => $this->item_type->value,
            'quantity' => (float) $this->quantity,
            'completion_percentage' => (float) $this->completion_percentage,
            'direct_cost_component' => (float) $this->direct_cost_component,
            'indirect_industrial_overhead_component' => (float) $this->indirect_industrial_overhead_component,
            'excluded_sub_activity_cost' => (float) $this->excluded_sub_activity_cost,
            'excluded_admin_commercial_cost' => (float) $this->excluded_admin_commercial_cost,
            'unit_valuation' => (float) $this->unit_valuation,
            'total_valuation' => (float) $this->total_valuation,
            'exported_at' => $this->exported_at?->toIso8601String(),
        ];
    }
}
