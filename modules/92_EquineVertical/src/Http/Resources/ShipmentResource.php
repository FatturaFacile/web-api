<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\SemenShipment;

/**
 * @mixin SemenShipment
 */
final class ShipmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'straw_id' => $this->straw_id,
            'quantity' => $this->quantity,
            'recipient_name' => $this->recipient_name,
            'carrier' => $this->carrier,
            'tracking_code' => $this->tracking_code,
            'cooled' => $this->cooled,
            'status' => $this->status->value,
            'dispatched_at' => $this->dispatched_at?->toIso8601String(),
        ];
    }
}
