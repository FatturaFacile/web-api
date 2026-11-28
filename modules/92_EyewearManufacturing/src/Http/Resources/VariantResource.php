<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\Variant;

/**
 * @mixin Variant
 */
final class VariantResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'model_id' => $this->model_id,
            'colorway_id' => $this->colorway_id,
            'caliber_id' => $this->caliber_id,
            'colorway_code' => $this->relationLoaded('colorway') ? $this->colorway?->code : null,
            'colorway_name' => $this->relationLoaded('colorway') ? $this->colorway?->name : null,
            'caliber_label' => $this->relationLoaded('caliber') ? $this->caliber?->label : null,
            'lens_type' => $this->lens_type->value,
            'filter_category' => $this->lens_type->filterCategory(),
            'sku' => $this->sku,
            'ean13' => $this->ean13,
            'udi_di' => $this->udi_di,
            'udi_payload' => $this->udi_payload,
            'hangtag_barcode' => $this->hangtag_barcode,
            'laser_left' => $this->laser_left,
            'laser_right' => $this->laser_right,
            'front_image_url' => $this->front_image_url,
            'three_quarter_image_url' => $this->three_quarter_image_url,
            'stock_on_hand' => $this->stock_on_hand,
            'outlet_stock' => $this->outlet_stock,
            'next_lot_eta' => $this->next_lot_eta?->toDateString(),
            'unit_price' => $this->unit_price,
            'availability' => $this->stock_on_hand >= (int) config('eyewear.ready_to_ship_threshold') ? 'READY_TO_SHIP' : ($this->next_lot_eta !== null ? 'IN_PRODUCTION' : 'OUT_OF_STOCK'),
            'is_active' => $this->is_active,
        ];
    }
}
