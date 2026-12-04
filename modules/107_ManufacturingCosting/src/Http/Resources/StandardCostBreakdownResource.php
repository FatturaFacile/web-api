<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ManufacturingCosting\Models\StandardCostItemBreakdown;

/**
 * @mixin StandardCostItemBreakdown
 */
final class StandardCostBreakdownResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'rollup_version_id' => $this->rollup_version_id,
            'mfg_item_id' => $this->mfg_item_id,
            'item_code' => $this->resource->getAttribute('item_code'),
            'item_name' => $this->resource->getAttribute('item_name'),
            'bom_id' => $this->bom_id,
            'routing_id' => $this->routing_id,
            'low_level' => (int) $this->low_level,
            'is_manufactured' => (bool) $this->is_manufactured,
            'base_quantity' => (float) $this->base_quantity,
            'component_material_cost' => (float) $this->component_material_cost,
            'direct_labor_cost' => (float) $this->direct_labor_cost,
            'machine_run_and_setup_cost' => (float) $this->machine_run_and_setup_cost,
            'subcontracting_cost' => (float) $this->subcontracting_cost,
            'manufacturing_overhead_surcharge' => (float) $this->manufacturing_overhead_surcharge,
            'co_product_by_product_credit' => (float) $this->co_product_by_product_credit,
            'total_standard_unit_cost' => (float) $this->total_standard_unit_cost,
            'excluded_non_production_cost' => (float) $this->excluded_non_production_cost,
        ];
    }
}
