<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CuttingOptimizer\Models\Pattern;

/**
 * @mixin Pattern
 */
final class PatternResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'job_id' => $this->job_id,
            'sequence' => $this->sequence,
            'stock_source' => $this->stock_source,
            'stock_profile_id' => $this->stock_profile_id,
            'remnant_lot_id' => $this->remnant_lot_id,
            'stock' => [
                'length_mm' => $this->stock_length_mm, 'width_mm' => $this->stock_width_mm, 'thickness_mm' => $this->stock_thickness_mm, 'unit_cost' => $this->stock_unit_cost,
            ],
            'cut_sequence' => $this->cut_sequence ?? [],
            'leftover_zones' => $this->leftover_zones ?? [],
            'created_remnant_specs' => $this->created_remnant_specs ?? [],
            'defect_zones' => $this->defect_zones ?? [],
            'yield_percent' => $this->yield_percent,
            'scrap_percent' => $this->scrap_percent,
            'reusable_remnant_percent' => $this->reusable_remnant_percent,
            'execution_status' => $this->execution_status->value,
            'executed_at' => $this->executed_at?->toIso8601String(),
            'placements' => PlacementResource::collection($this->whenLoaded('placements')),
        ];
    }
}
