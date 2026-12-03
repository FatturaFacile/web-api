<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PackagingCompliance\Models\PackagingTariff;

/**
 * @mixin PackagingTariff
 */
final class TariffResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $float = static fn (?string $value): ?float => $value === null ? null : (float) $value;

        return [
            'id' => $this->id,
            'country_iso' => $this->country_iso,
            'scheme' => $this->scheme,
            'tariff_code' => $this->tariff_code,
            'material' => $this->material,
            'basis' => $this->basis,
            'rate_per_ton' => $float($this->rate_per_ton),
            'rate_per_kg' => $float($this->rate_per_kg),
            'rate_per_unit' => $float($this->rate_per_unit),
            'currency' => $this->currency,
            'valid_from' => $this->valid_from->toDateString(),
            'valid_to' => $this->valid_to?->toDateString(),
            'label_key' => $this->label_key,
            'custom_label' => $this->custom_label,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
