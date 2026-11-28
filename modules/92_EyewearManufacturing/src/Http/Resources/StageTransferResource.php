<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Application\Services\ContactLabel;
use Modules\EyewearManufacturing\Models\StageTransfer;

/**
 * @mixin StageTransfer
 */
final class StageTransferResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'lot_id' => $this->lot_id,
            'from_stage_id' => $this->from_stage_id,
            'to_stage_id' => $this->to_stage_id,
            'from_contact_id' => $this->from_contact_id,
            'to_contact_id' => $this->to_contact_id,
            'from_name' => $this->relationLoaded('fromContact') ? ContactLabel::of($this->fromContact) : null,
            'to_name' => $this->relationLoaded('toContact') ? ContactLabel::of($this->toContact) : null,
            'quantity' => $this->quantity,
            'scrap_quantity' => $this->scrap_quantity,
            'ddt_type' => $this->ddt_type->value,
            'ddt_number' => $this->ddt_number,
            'issued_at' => $this->issued_at?->toIso8601String(),
            'notes' => $this->notes,
        ];
    }
}
