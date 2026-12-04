<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ManufacturingCosting\Models\CoProductCostAllocationRule;

/**
 * @mixin CoProductCostAllocationRule
 */
final class CoProductRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bom_id' => $this->bom_id,
            'product_item_id' => $this->product_item_id,
            'product_type' => $this->product_type->value,
            'allocation_method' => $this->allocation_method->value,
            'output_ratio_qty' => (float) $this->output_ratio_qty,
            'unit_sales_price' => (float) $this->unit_sales_price,
            'further_processing_cost_unit' => (float) $this->further_processing_cost_unit,
            'selling_cost_unit' => (float) $this->selling_cost_unit,
            'physical_basis_unit' => (float) $this->physical_basis_unit,
            'fixed_percentage' => $this->fixed_percentage !== null ? (float) $this->fixed_percentage : null,
            'is_active' => (bool) $this->is_active,
        ];
    }
}
