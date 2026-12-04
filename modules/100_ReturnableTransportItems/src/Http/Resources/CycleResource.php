<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiSanitationCycle;

/**
 * @mixin RtiSanitationCycle
 */
final class CycleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'rti_serialized_unit_id' => $this->rti_serialized_unit_id,
            'previous_product_id' => $this->previous_product_id,
            'previous_hazard_or_allergen' => $this->previous_hazard_or_allergen,
            'certificate_number' => $this->certificate_number,
            'performed_by' => $this->performed_by,
            'notes' => $this->notes,
            'cycle_type' => $this->cycle_type->value,
            'status' => $this->status->value,
            'next_inspection_valid_until' => $this->next_inspection_valid_until?->toDateString(),
            'started_at' => $this->started_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'unit' => $this->relationLoaded('unit') ? new UnitResource($this->unit) : null,
        ];
    }
}
