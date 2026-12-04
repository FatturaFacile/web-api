<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ManufacturingCosting\Models\StandardCostRollupNode;

/**
 * @mixin StandardCostRollupNode
 */
final class StandardCostNodeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'root_item_id' => $this->root_item_id,
            'parent_node_id' => $this->parent_node_id,
            'node_type' => $this->node_type,
            'level' => (int) $this->level,
            'sequence' => (int) $this->sequence,
            'item_id' => $this->item_id,
            'bom_id' => $this->bom_id,
            'routing_id' => $this->routing_id,
            'subcontracting_phase_id' => $this->subcontracting_phase_id,
            'cost_center_id' => $this->cost_center_id,
            'label' => $this->label,
            'quantity_per_parent' => (float) $this->quantity_per_parent,
            'scrap_factor' => (float) $this->scrap_factor,
            'component_material_cost' => (float) $this->component_material_cost,
            'direct_labor_cost' => (float) $this->direct_labor_cost,
            'machine_run_and_setup_cost' => (float) $this->machine_run_and_setup_cost,
            'subcontracting_cost' => (float) $this->subcontracting_cost,
            'manufacturing_overhead_surcharge' => (float) $this->manufacturing_overhead_surcharge,
            'co_product_by_product_credit' => (float) $this->co_product_by_product_credit,
            'total_standard_unit_cost' => (float) $this->total_standard_unit_cost,
            'extended_cost' => (float) $this->extended_cost,
        ];
    }
}
