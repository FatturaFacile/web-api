<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialEam\Models\EamRegisterEntry;

/**
 * @mixin EamRegisterEntry
 */
final class RegisterEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'asset_id' => (string) $this->asset_id,
            'asset_code' => $this->asset?->asset_code,
            'asset_name' => $this->asset?->name,
            'work_order_id' => $this->work_order_id,
            'work_order_number' => $this->workOrder?->work_order_number,
            'jurisdiction' => $this->jurisdiction->value,
            'regulation_reference' => $this->regulation_reference,
            'inspection_type' => $this->inspection_type,
            'checklist_snapshot' => $this->checklist_snapshot_json,
            'outcome' => $this->outcome->value,
            'next_mandatory_inspection_date' => $this->next_mandatory_inspection_date?->toDateString(),
            'inspector_name' => $this->inspector_name,
            'inspector_license_or_body' => $this->inspector_license_or_body,
            'notes' => $this->notes,
            'digital_signature_payload' => $this->digital_signature_payload,
            'previous_hash' => $this->previous_hash,
            'entry_hash' => $this->entry_hash,
            'signed_at' => $this->signed_at->toIso8601String(),
        ];
    }
}
