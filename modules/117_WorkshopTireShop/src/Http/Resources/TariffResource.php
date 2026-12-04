<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\WorkshopTireShop\Models\ChDisposalTariffRow;
use Modules\WorkshopTireShop\Models\PfuBracketRow;
use Modules\WorkshopTireShop\Models\StorageTariff;

/**
 * Storage tariff, PFU bracket or vRG tariff row (the shape follows the model).
 *
 * @mixin StorageTariff|PfuBracketRow|ChDisposalTariffRow
 */
final class TariffResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $base = ['id' => $this->id, 'code' => $this->code, 'is_global' => $this->tenant_id === null];

        return match (true) {
            $this->resource instanceof StorageTariff => $base + [
                'season' => $this->season->value, 'fee_amount' => (float) $this->fee_amount, 'currency' => $this->currency, 'per_months' => $this->per_months,
                'vat_rate_key' => $this->vat_rate_key, 'is_active' => $this->is_active,
            ],
            $this->resource instanceof PfuBracketRow => $base + [
                'min_weight_kg' => (float) $this->min_weight_kg, 'max_weight_kg' => (float) $this->max_weight_kg, 'contribution_amount' => (float) $this->contribution_amount,
                'currency' => $this->currency, 'valid_from' => $this->valid_from->toDateString(), 'valid_to' => $this->valid_to?->toDateString(),
                'vat_regime' => $this->vat_regime->value, 'is_indicative' => $this->is_indicative, 'reference_note' => $this->reference_note,
            ],
            default => $base + [
                'tire_category' => $this->tire_category->value, 'amount_per_unit' => (float) $this->amount_per_unit, 'currency' => $this->currency,
                'valid_from' => $this->valid_from->toDateString(), 'valid_to' => $this->valid_to?->toDateString(), 'vat_regime' => $this->vat_regime->value,
                'is_indicative' => $this->is_indicative, 'reference_note' => $this->reference_note,
            ],
        };
    }
}
