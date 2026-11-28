<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\TradeOrderLine;

/**
 * @mixin TradeOrderLine
 */
final class TradeOrderLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'variant_id' => $this->variant_id,
            'sku' => $this->relationLoaded('variant') ? $this->variant?->sku : null,
            'pop_rule_id' => $this->pop_rule_id,
            'description' => $this->description,
            'quantity' => $this->quantity,
            'ready_quantity' => $this->ready_quantity,
            'production_quantity' => $this->production_quantity,
            'eta' => $this->eta?->toDateString(),
            'unit_price' => $this->unit_price,
            'is_free' => $this->is_free,
        ];
    }
}
