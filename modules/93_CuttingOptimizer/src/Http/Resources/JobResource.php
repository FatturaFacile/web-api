<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CuttingOptimizer\Models\OptimizationJob;

/**
 * @mixin OptimizationJob
 */
final class JobResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'job_code' => $this->job_code,
            'name' => $this->name,
            'optimization_type' => $this->optimization_type->value,
            'source_type' => $this->source_type->value,
            'source_references' => $this->source_references ?? [],
            'simulation' => $this->simulation,
            'material' => $this->material,
            'alloy' => $this->alloy,
            'thickness_mm' => $this->thickness_mm,
            'finish' => $this->finish,
            'color' => $this->color,
            'parameters' => $this->solverParameters(),
            'status' => $this->status->value,
            'metrics' => [
                'total_stock_used' => $this->total_stock_used,
                'existing_remnants_used' => $this->existing_remnants_used,
                'yield_percent' => $this->yield_percent,
                'scrap_percent' => $this->scrap_percent,
                'reusable_remnant_percent' => $this->reusable_remnant_percent,
                'estimated_material_cost' => $this->estimated_material_cost,
                'baseline_material_cost' => $this->baseline_material_cost,
                'unplaced_pieces' => $this->unplaced_pieces,
            ],
            'solved_at' => $this->solved_at?->toIso8601String(),
            'executed_at' => $this->executed_at?->toIso8601String(),
            'notes' => $this->notes,
            'demand_items' => DemandItemResource::collection($this->whenLoaded('demandItems')),
            'patterns' => PatternResource::collection($this->whenLoaded('patterns')),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
