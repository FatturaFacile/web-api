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
 * @property StorageTariff|PfuBracketRow|ChDisposalTariffRow $resource
 */
final class TariffResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $row = $this->resource;
        $base = ['id' => $row->id, 'code' => $row->code, 'is_global' => $row->tenant_id === null];

        return match (true) {
            $row instanceof StorageTariff => $base + [
                'season' => $row->season->value, 'fee_amount' => (float) $row->fee_amount, 'currency' => $row->currency, 'per_months' => $row->per_months,
                'vat_rate_key' => $row->vat_rate_key, 'is_active' => $row->is_active,
            ],
            $row instanceof PfuBracketRow => $base + [
                'min_weight_kg' => (float) $row->min_weight_kg, 'max_weight_kg' => (float) $row->max_weight_kg, 'contribution_amount' => (float) $row->contribution_amount,
                'currency' => $row->currency, 'valid_from' => $row->valid_from->toDateString(), 'valid_to' => $row->valid_to?->toDateString(),
                'vat_regime' => $row->vat_regime->value, 'is_indicative' => $row->is_indicative, 'reference_note' => $row->reference_note,
            ],
            default => $base + [
                'tire_category' => $row->tire_category->value, 'amount_per_unit' => (float) $row->amount_per_unit, 'currency' => $row->currency,
                'valid_from' => $row->valid_from->toDateString(), 'valid_to' => $row->valid_to?->toDateString(), 'vat_regime' => $row->vat_regime->value,
                'is_indicative' => $row->is_indicative, 'reference_note' => $row->reference_note,
            ],
        };
    }
}
