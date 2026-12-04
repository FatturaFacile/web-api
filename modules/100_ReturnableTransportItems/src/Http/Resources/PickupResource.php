<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiPickupRequest;

/**
 * @mixin RtiPickupRequest
 */
final class PickupResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'request_number' => $this->request_number,
            'counterparty_id' => $this->counterparty_id,
            'counterparty_name' => $this->getAttribute('counterparty_name'),
            'preferred_time_window' => $this->preferred_time_window,
            'items' => $this->items,
            'notes' => $this->notes,
            'public_token' => $this->public_token,
            'route_reference' => $this->route_reference,
            'requested_via' => $this->requested_via,
            'counterparty_type' => $this->counterparty_type->value,
            'status' => $this->status->value,
            'requested_pickup_date' => $this->requested_pickup_date->toDateString(),
            'scheduled_for' => $this->scheduled_for?->toDateString(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
