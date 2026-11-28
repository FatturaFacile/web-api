<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\TicketPart;

/**
 * A spare part fitted on a ticket.
 *
 * @mixin TicketPart
 */
final class TicketPartResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'ticket_id' => $this->ticket_id,
            'variant_id' => $this->variant_id,
            'barcode' => $this->barcode,
            'description' => $this->description,
            'quality_tier' => $this->quality_tier?->value,
            'serial_or_batch' => $this->serial_or_batch,
            'quantity' => $this->quantity,
            'unit_price' => $this->unit_price,
            'line_total' => $this->lineTotal(),
            'is_defective' => $this->is_defective,
            'defect_note' => $this->defect_note,
            'stock_deducted' => $this->stock_deducted,
            'rma' => $this->whenLoaded('rmaClaim', fn () => $this->rmaClaim === null ? null : new RmaResource($this->rmaClaim)),
        ];
    }
}
