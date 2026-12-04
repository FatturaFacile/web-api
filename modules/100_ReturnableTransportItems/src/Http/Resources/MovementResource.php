<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;

/**
 * @mixin RtiCustodyMovement
 */
final class MovementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'movement_number' => $this->movement_number,
            'rti_container_type_id' => $this->rti_container_type_id,
            'rti_serialized_unit_id' => $this->rti_serialized_unit_id,
            'quantity' => $this->quantity,
            'counterparty_id' => $this->counterparty_id,
            'counterparty_name' => $this->getAttribute('counterparty_name'),
            'warehouse_id' => $this->warehouse_id,
            'linked_document_type' => $this->linked_document_type,
            'linked_document_id' => $this->linked_document_id,
            'free_days_applied' => $this->free_days_applied,
            'grace_days_applied' => $this->grace_days_applied,
            'daily_demurrage_rate_applied' => $this->daily_demurrage_rate_applied,
            'buyout_threshold_days_applied' => $this->buyout_threshold_days_applied,
            'replacement_unit_price_applied' => $this->replacement_unit_price_applied,
            'currency' => $this->currency,
            'remaining_open_quantity' => $this->remaining_open_quantity,
            'demurrage_billed_days' => $this->demurrage_billed_days,
            'is_fully_closed' => $this->is_fully_closed,
            'contained_product_id' => $this->contained_product_id,
            'hazard_class' => $this->hazard_class,
            'allergen_flags' => $this->allergen_flags,
            'hazard_or_allergen_notes' => $this->hazard_or_allergen_notes,
            'performed_by_user_id' => $this->performed_by_user_id,
            'notes' => $this->notes,
            'movement_type' => $this->movement_type->value,
            'counterparty_type' => $this->counterparty_type?->value,
            'free_until_date' => $this->free_until_date?->toDateString(),
            'movement_date' => $this->movement_date->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'container_type_code' => $this->relationLoaded('type') ? $this->type?->code : null,
            'container_type_name' => $this->relationLoaded('type') ? $this->type?->name : null,
            'serial_number' => $this->relationLoaded('unit') ? $this->unit?->serial_number : null,
        ];
    }
}
