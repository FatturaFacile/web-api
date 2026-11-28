<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\BomRule;

/**
 * @mixin BomRule
 */
final class BomRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'model_id' => $this->model_id,
            'colorway_id' => $this->colorway_id,
            'caliber_id' => $this->caliber_id,
            'component_type' => $this->component_type->value,
            'component_code' => $this->component_code,
            'description' => $this->description,
            'product_id' => $this->product_id,
            'thickness_mm' => $this->thickness_mm,
            'quantity_per_unit' => $this->quantity_per_unit,
            'yield_factor' => $this->yield_factor,
            'unit' => $this->unit,
            'galvanic_finish' => $this->galvanic_finish,
            'surface_treatment_ref' => $this->surface_treatment_ref,
            'stock_on_hand' => $this->stock_on_hand,
        ];
    }
}
