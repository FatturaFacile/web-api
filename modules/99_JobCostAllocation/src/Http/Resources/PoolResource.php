<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\JobCostAllocation\Models\CostAllocationPool;

/**
 * @mixin CostAllocationPool
 */
final class PoolResource extends JsonResource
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
            'description' => $this->description,
            'cost_tier' => $this->cost_tier->value,
            'driver_type' => $this->driver_type->value,
            'driver_is_manual' => $this->driver_type->isManual(),
            'fallback_driver_type' => $this->fallback_driver_type?->value,
            'source_account_codes' => $this->source_account_codes ?? [],
            'source_cost_center_ids' => $this->source_cost_center_ids ?? [],
            'eligibility_filters' => $this->eligibility_filters ?? (object) [],
            'is_active' => $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
