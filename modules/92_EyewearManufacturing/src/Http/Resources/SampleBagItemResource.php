<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\SampleBagItem;

/**
 * @mixin SampleBagItem
 */
final class SampleBagItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bag_id' => $this->bag_id,
            'variant_id' => $this->variant_id,
            'sku' => $this->relationLoaded('variant') ? $this->variant?->sku : null,
            'tray_number' => $this->tray_number,
            'barcode' => $this->barcode,
            'status' => $this->status->value,
            'unit_price' => $this->unit_price,
            'resolved_at' => $this->resolved_at?->toIso8601String(),
        ];
    }
}
