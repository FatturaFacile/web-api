<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CuttingOptimizer\Models\StockProfile;

/**
 * @mixin StockProfile
 */
final class StockProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'kind' => $this->kind->value,
            'material' => $this->material,
            'alloy' => $this->alloy,
            'thickness_mm' => $this->thickness_mm,
            'finish' => $this->finish,
            'color' => $this->color,
            'length_mm' => $this->length_mm,
            'width_mm' => $this->width_mm,
            'unit_cost' => $this->unit_cost,
            'available_quantity' => $this->available_quantity,
            'product_id' => $this->product_id,
            'is_active' => $this->is_active,
        ];
    }
}
