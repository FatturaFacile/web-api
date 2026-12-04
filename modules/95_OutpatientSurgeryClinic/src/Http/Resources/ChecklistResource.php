<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\WhoSafetyChecklist;

/**
 * @mixin WhoSafetyChecklist
 */
final class ChecklistResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'surgical_procedure_id' => $this->surgical_procedure_id,
            'phase' => $this->phase->value,
            'items' => $this->items,
            'status' => $this->status->value,
            'completed_at' => $this->completed_at?->toIso8601String(),
            'signed_by' => $this->signed_by,
            'signature_hash' => $this->signature_hash,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
