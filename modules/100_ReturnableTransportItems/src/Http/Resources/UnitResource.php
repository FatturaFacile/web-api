<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;

/**
 * @mixin RtiSerializedUnit
 */
final class UnitResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'rti_container_type_id' => $this->rti_container_type_id,
            'serial_number' => $this->serial_number,
            'qr_code' => $this->qr_code,
            'rfid_epc' => $this->rfid_epc,
            'current_holder_id' => $this->current_holder_id,
            'current_warehouse_id' => $this->current_warehouse_id,
            'last_contained_product_id' => $this->last_contained_product_id,
            'last_contained_hazard_class' => $this->last_contained_hazard_class,
            'allergen_flags' => $this->allergen_flags,
            'total_cycles_count' => $this->total_cycles_count,
            'cycles_since_last_sanitation' => $this->cycles_since_last_sanitation,
            'notes' => $this->notes,
            'status' => $this->status->value,
            'current_holder_type' => $this->current_holder_type->value,
            'next_inspection_due_at' => $this->next_inspection_due_at?->toDateString(),
            'last_sanitized_at' => $this->last_sanitized_at?->toIso8601String(),
            'next_sanitation_due_at' => $this->next_sanitation_due_at?->toIso8601String(),
            'last_inspection_at' => $this->last_inspection_at?->toIso8601String(),
            'last_movement_at' => $this->last_movement_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'type' => $this->relationLoaded('type') ? new ContainerTypeResource($this->type) : null,
            'inspection_expired' => $this->next_inspection_due_at !== null && $this->next_inspection_due_at->toDateString() < now()->toDateString(),
        ];
    }
}
