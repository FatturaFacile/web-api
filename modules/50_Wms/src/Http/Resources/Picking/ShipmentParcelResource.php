<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\ShipmentParcel;
use Modules\Wms\Models\ShipmentParcelItem;

/**
 * A parcel of a packed order. The label payload itself is downloaded from the label endpoint, not listed here.
 *
 * @mixin ShipmentParcel
 */
final class ShipmentParcelResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'packing_session_id' => $this->packing_session_id,
            'sales_order_id' => $this->sales_order_id,
            'delivery_note_id' => $this->delivery_note_id,
            'parcel_number' => $this->parcel_number,
            'sscc_code' => $this->sscc_code,
            'tracking_number' => $this->tracking_number,
            'packaging_type_code' => $this->packaging_type_code,
            'length_cm' => $this->length_cm,
            'width_cm' => $this->width_cm,
            'height_cm' => $this->height_cm,
            'theoretical_weight_kg' => $this->theoretical_weight_kg,
            'actual_weight_kg' => $this->actual_weight_kg,
            'weight_source' => $this->weight_source,
            'carrier_label_format' => $this->carrier_label_format,
            'has_label' => $this->carrier_label_payload !== null,
            'status' => $this->status,
            'packed_at' => $this->packed_at?->toIso8601String(),
            'items' => $this->whenLoaded('items', fn (): array => $this->items->map(static fn (ShipmentParcelItem $item): array => [
                'id' => $item->id,
                'sales_order_line_id' => $item->sales_order_line_id,
                'product_id' => $item->product_id,
                'lot_id' => $item->lot_id,
                'quantity' => $item->quantity,
            ])->all()),
        ];
    }
}
