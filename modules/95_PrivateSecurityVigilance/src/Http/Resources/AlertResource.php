<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Models\OperationalAlert;

/**
 * @mixin OperationalAlert
 */
final class AlertResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'alert_type' => $this->alert_type->value,
            'severity' => $this->severity->value,
            'title_key' => $this->title_key,
            'message' => $this->message,
            'context' => $this->context,
            'reference_type' => $this->reference_type,
            'reference_id' => $this->reference_id,
            'acknowledged_by' => $this->acknowledged_by,
            'acknowledged_at' => $this->acknowledged_at?->toIso8601String(),
            'resolution_notes' => $this->resolution_notes,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
