<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialCostAccounting\Models\AbcProductCostCalculation;

/**
 * @mixin AbcProductCostCalculation
 */
final class ProductCostCalculationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'run_id' => $this->run_id,
            'product_id' => $this->product_id,
            'production_order_id' => $this->production_order_id,
            'lot_number' => $this->lot_number,
            'product_family' => $this->product_family,
            'customer_id' => $this->customer_id,
            'valuation_strategy' => $this->valuation_strategy->value,
            'batch_quantity' => (float) $this->batch_quantity,
            'direct_material_cost' => (float) $this->direct_material_cost,
            'direct_labor_cost' => (float) $this->direct_labor_cost,
            'direct_machine_cost' => (float) $this->direct_machine_cost,
            'abc_indirect_activities_json' => $this->abc_indirect_activities_json,
            'total_industrial_cost' => (float) $this->total_industrial_cost,
            'commercial_admin_overhead_cost' => (float) $this->commercial_admin_overhead_cost,
            'full_commercial_cost' => (float) $this->full_commercial_cost,
            'unit_industrial_cost' => (float) $this->unit_industrial_cost,
            'unit_full_cost' => (float) $this->unit_full_cost,
            'traditional_unit_cost' => (float) $this->traditional_unit_cost,
            'selling_price' => (float) $this->selling_price,
            'contribution_margin_1' => (float) $this->contribution_margin_1,
            'contribution_margin_2' => (float) $this->contribution_margin_2,
            'contribution_margin_3' => (float) $this->contribution_margin_3,
            'is_low_volume_margin_erosion' => $this->is_low_volume_margin_erosion,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
