<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiDemurrageRule;

/**
 * @mixin RtiDemurrageRule
 */
final class RuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'rti_container_type_id' => $this->rti_container_type_id,
            'counterparty_id' => $this->counterparty_id,
            'free_days' => $this->free_days,
            'daily_demurrage_rate' => $this->daily_demurrage_rate,
            'grace_period_days' => $this->grace_period_days,
            'buyout_threshold_days' => $this->buyout_threshold_days,
            'replacement_unit_price' => $this->replacement_unit_price,
            'currency' => $this->currency,
            'is_active' => $this->is_active,
            'counterparty_type' => $this->counterparty_type->value,
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_to' => $this->valid_to?->toDateString(),
            'container_type_code' => $this->relationLoaded('type') ? $this->type?->code : null,
            'container_type_name' => $this->relationLoaded('type') ? $this->type?->name : null,
        ];
    }
}
