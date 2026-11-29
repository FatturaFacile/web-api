<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\RmaClaim;

/**
 * A supplier RMA claim of a defective part.
 *
 * @mixin RmaClaim
 */
final class RmaResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'ticket_part_id' => $this->ticket_part_id,
            'rma_number' => $this->rma_number,
            'supplier_name' => $this->supplier_name,
            'status' => $this->status->value,
            'reason' => $this->reason,
            'tracking_code' => $this->tracking_code,
            'credit_note_reference' => $this->credit_note_reference,
            'credit_amount' => $this->credit_amount,
            'shipped_at' => $this->shipped_at?->toIso8601String(),
            'resolved_at' => $this->resolved_at?->toIso8601String(),
            'ticket_number' => $this->whenLoaded('part', fn () => $this->part?->ticket?->ticket_number),
        ];
    }
}
