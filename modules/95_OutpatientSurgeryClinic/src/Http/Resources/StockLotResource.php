<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\ImplantStockLot;

/**
 * @mixin ImplantStockLot
 */
final class StockLotResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'gtin' => $this->gtin,
            'lot_number' => $this->lot_number,
            'serial_number' => $this->serial_number,
            'expiry_date' => $this->expiry_date?->toDateString(),
            'device_name' => $this->device_name,
            'manufacturer' => $this->manufacturer,
            'supplier' => $this->supplier,
            'is_consignment' => (bool) $this->is_consignment,
            'quantity_on_hand' => (int) $this->quantity_on_hand,
            'unit_cost' => (float) $this->unit_cost,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
