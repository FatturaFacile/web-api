<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ManufacturingCosting\Models\ProductionCostVarianceBreakdown;

/**
 * @mixin ProductionCostVarianceBreakdown
 */
final class VarianceBreakdownResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'production_order_id' => $this->production_order_id,
            'scope' => $this->scope,
            'line_reference' => $this->line_reference,
            'label' => $this->label,
            'mfg_item_id' => $this->mfg_item_id,
            'work_center_id' => $this->work_center_id,
            'department_code' => $this->department_code,
            'settled_on' => $this->settled_on->toDateString(),
            'standard_cost_for_output' => (float) $this->standard_cost_for_output,
            'actual_cost' => (float) $this->actual_cost,
            'material_usage_variance' => (float) $this->material_usage_variance,
            'material_price_variance' => (float) $this->material_price_variance,
            'scrap_yield_variance' => (float) $this->scrap_yield_variance,
            'labor_efficiency_variance' => (float) $this->labor_efficiency_variance,
            'labor_rate_variance' => (float) $this->labor_rate_variance,
            'machine_efficiency_variance' => (float) $this->machine_efficiency_variance,
            'machine_rate_variance' => (float) $this->machine_rate_variance,
            'subcontracting_variance' => (float) $this->subcontracting_variance,
            'overhead_absorption_variance' => (float) $this->overhead_absorption_variance,
            'total_variance' => (float) $this->total_variance,
        ];
    }
}
