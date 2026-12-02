<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiBranch\Domain\Services\GeoZoneMatcher;
use Modules\MultiBranch\Models\GeographicRegionalPriceList;

/**
 * @mixin GeographicRegionalPriceList
 */
final class GeoPriceListResource extends JsonResource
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
            'currency_code' => $this->currency_code,
            'base_price_list_id' => $this->base_price_list_id,
            'region_canton_or_branch_list' => GeoZoneMatcher::normalize($this->region_canton_or_branch_list),
            'regional_markup_or_discount_pct' => $this->regional_markup_or_discount_pct,
            'transport_zone_surcharge_type' => $this->transport_zone_surcharge_type->value,
            'transport_zone_surcharge_value' => $this->transport_zone_surcharge_value,
            'transport_zone_weight_tiers' => $this->transport_zone_weight_tiers ?? [],
            'priority' => $this->priority,
            'valid_from' => $this->valid_from?->format('Y-m-d'),
            'valid_to' => $this->valid_to?->format('Y-m-d'),
            'is_active' => $this->is_active,
            'overrides_count' => $this->overrides_count ?? ($this->relationLoaded('overrides') ? $this->overrides->count() : null),
            'overrides' => $this->relationLoaded('overrides')
                ? $this->overrides->map(static fn ($row): array => [
                    'id' => $row->id,
                    'product_id' => $row->product_id,
                    'override_unit_price' => $row->override_unit_price,
                    'min_quantity' => $row->min_quantity,
                ])->values()->all()
                : null,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
