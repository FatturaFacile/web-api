<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\PickingCart;
use Modules\Wms\Models\PickingCartSlot;

/**
 * A picking cart with its compartments (the barcodes the labels are printed from).
 *
 * @mixin PickingCart
 */
final class PickingCartResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'code' => $this->code,
            'barcode' => $this->barcode,
            'slot_count' => $this->slot_count,
            'status' => $this->status,
            'notes' => $this->notes,
            'warehouse' => $this->whenLoaded('warehouse', fn (): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null),
            'slots' => $this->whenLoaded('slots', fn (): array => $this->slots->map(static fn (PickingCartSlot $slot): array => [
                'id' => $slot->id,
                'slot_number' => $slot->slot_number,
                'slot_code' => $slot->slot_code,
                'barcode' => $slot->barcode,
                'current_wave_order_id' => $slot->current_wave_order_id,
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
