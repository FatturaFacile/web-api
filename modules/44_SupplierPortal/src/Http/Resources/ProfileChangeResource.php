<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\SupplierProfileChange;

/**
 * @mixin SupplierProfileChange
 */
final class ProfileChangeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'supplier_id' => (string) $this->supplier_id,
            'status' => (string) $this->status,
            'current_values' => $this->current_values,
            'requested_values' => $this->requested_values,
            'reason' => $this->reason,
            'decided_at' => $this->decided_at?->toIso8601String(),
            'decision_note' => $this->decision_note,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
