<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\MedicationLot;

/**
 * @mixin MedicationLot
 */
final class LotResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'location_type' => $this->location_type->value,
            'location_label' => $this->location_label,
            'product_name' => $this->product_name,
            'substance_code' => $this->substance_code,
            'lot_code' => $this->lot_code,
            'expires_on' => $this->expires_on?->toDateString(),
            'ml_total' => (string) $this->ml_total,
            'ml_remaining' => (string) $this->ml_remaining,
            'unit_cost_per_ml' => (string) $this->unit_cost_per_ml,
        ];
    }
}
