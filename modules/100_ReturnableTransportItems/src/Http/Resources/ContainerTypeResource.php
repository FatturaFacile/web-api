<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiContainerType;

/**
 * @mixin RtiContainerType
 */
final class ContainerTypeResource extends JsonResource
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
            'pool_provider' => $this->pool_provider,
            'tare_weight_kg' => $this->tare_weight_kg,
            'capacity_liters' => $this->capacity_liters,
            'dimensions_cm' => $this->dimensions_cm,
            'replacement_value' => $this->replacement_value,
            'deposit_amount' => $this->deposit_amount,
            'currency' => $this->currency,
            'default_free_days' => $this->default_free_days,
            'default_daily_demurrage_rate' => $this->default_daily_demurrage_rate,
            'requires_sanitation_on_return' => $this->requires_sanitation_on_return,
            'max_uses_before_sanitation' => $this->max_uses_before_sanitation,
            'requires_periodic_inspection' => $this->requires_periodic_inspection,
            'inspection_interval_months' => $this->inspection_interval_months,
            'is_active' => $this->is_active,
            'category' => $this->category->value,
            'tracking_mode' => $this->tracking_mode->value,
            'billing_cycle' => $this->billing_cycle->value,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
            'units_count' => $this->units_count ?? null,
        ];
    }
}
