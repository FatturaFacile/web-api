<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\ImplantableProsthesisLog;

/**
 * @mixin ImplantableProsthesisLog
 */
final class ImplantLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'surgical_procedure_id' => $this->surgical_procedure_id,
            'udi_barcode' => $this->udi_barcode,
            'gtin' => $this->gtin,
            'lot_number' => $this->lot_number,
            'serial_number' => $this->serial_number,
            'expiry_date' => $this->expiry_date?->toDateString(),
            'device_name' => $this->device_name,
            'manufacturer' => $this->manufacturer,
            'quantity' => (int) $this->quantity,
            'implanted_at' => $this->implanted_at->toIso8601String(),
            'is_consignment' => (bool) $this->is_consignment,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
