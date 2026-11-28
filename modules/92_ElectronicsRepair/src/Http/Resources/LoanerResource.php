<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\LoanerDevice;

/**
 * A courtesy device of the fleet and where it is now.
 *
 * @mixin LoanerDevice
 */
final class LoanerResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'label' => $this->label,
            'device_type' => $this->device_type->value,
            'imei_or_serial' => $this->imei_or_serial,
            'condition' => $this->condition->value,
            'deposit_amount' => $this->deposit_amount,
            'is_active' => $this->is_active,
            'current_ticket_id' => $this->current_ticket_id,
            'assigned_at' => $this->assigned_at?->toIso8601String(),
            'notes' => $this->notes,
            'available' => $this->isAvailable(),
        ];
    }
}
