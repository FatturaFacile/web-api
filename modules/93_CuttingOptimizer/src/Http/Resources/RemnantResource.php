<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CuttingOptimizer\Models\RemnantLot;

/**
 * @mixin RemnantLot
 */
final class RemnantResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'barcode' => $this->barcode,
            'kind' => $this->kind->value,
            'stock_profile_id' => $this->stock_profile_id,
            'sku' => $this->sku,
            'material' => $this->material,
            'alloy' => $this->alloy,
            'length_mm' => $this->length_mm,
            'width_mm' => $this->width_mm,
            'thickness_mm' => $this->thickness_mm,
            'finish' => $this->finish,
            'color' => $this->color,
            'defect_zones' => $this->defect_zones ?? [],
            'location' => $this->location,
            'warehouse_id' => $this->warehouse_id,
            'unit_cost' => $this->unit_cost,
            'status' => $this->status->value,
            'parent_pattern_id' => $this->parent_pattern_id,
            'reserved_job_id' => $this->reserved_job_id,
        ];
    }
}
