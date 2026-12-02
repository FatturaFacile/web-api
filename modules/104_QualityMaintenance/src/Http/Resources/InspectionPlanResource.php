<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Models\InspectionPlan;

/**
 * @mixin InspectionPlan
 */
final class InspectionPlanResource extends QmcResource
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
            'revision' => $this->revision,
            'status' => $this->status,
            'scope' => $this->scope,
            'item_id' => $this->item_id,
            'item_category' => $this->item_category,
            'production_order_id' => $this->production_order_id,
            'production_order_reference' => $this->production_order_reference,
            'standards' => $this->standards,
            'sampling_method' => $this->sampling_method,
            'aql_level' => $this->aql_level,
            'sample_size' => $this->sample_size,
            'description' => $this->description,
            'is_active' => $this->is_active,
            'previous_revision_id' => $this->previous_revision_id,
            'items_count' => $this->relationLoaded('items') ? $this->items->count() : ($this->items_count ?? null),
            'items' => $this->when($this->relationLoaded('items'), fn () => InspectionPlanItemResource::collection($this->items)),
            'created_at' => $this->stamp($this->created_at),
        ];
    }
}
