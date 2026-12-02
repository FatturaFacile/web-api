<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;

/**
 * @mixin CurrencyPriceListItem
 */
final class CurrencyPriceListItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'currency_price_list_id' => $this->currency_price_list_id,
            'product_id' => $this->product_id,
            'sku' => $this->whenLoaded('product', fn () => $this->product?->sku),
            'product_name' => $this->whenLoaded('product', fn () => $this->product?->name),
            'unit_price' => $this->unit_price,
            'calculated_raw_price' => $this->calculated_raw_price,
            'is_manual_override' => $this->is_manual_override,
            'min_margin_override_pct' => $this->min_margin_override_pct,
            'last_synced_fx_rate' => $this->last_synced_fx_rate,
            'last_synced_at' => $this->last_synced_at?->toIso8601String(),
            'margin' => $this->when($this->getAttribute('margin_preview') !== null, fn () => $this->getAttribute('margin_preview')),
        ];
    }
}
