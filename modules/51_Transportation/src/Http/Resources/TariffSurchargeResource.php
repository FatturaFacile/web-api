<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Transportation\Models\TmsTariffSurcharge;

/**
 * A typed surcharge of a carrier tariff: percent of the base amount or fixed amount.
 *
 * @mixin TmsTariffSurcharge
 */
final class TariffSurchargeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'carrier_id' => $this->carrier_id,
            'tariff_table_id' => $this->tariff_table_id,
            'surcharge_type' => $this->surcharge_type,
            'calc_mode' => $this->calc_mode,
            'value' => $this->value,
            'label' => $this->label,
            'is_active' => $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
