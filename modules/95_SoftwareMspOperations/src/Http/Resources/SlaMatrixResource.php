<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Models\SlaPolicyMatrix;

/**
 * An SLA matrix with its tiers.
 *
 * @mixin SlaPolicyMatrix
 */
final class SlaMatrixResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'description' => $this->description,
            'uses_business_hours' => $this->uses_business_hours,
            'business_hours_calendar_id' => $this->business_hours_calendar_id,
            'warning_percent' => $this->warning_percent,
            'pause_statuses' => array_values((array) $this->pause_statuses),
            'penalty_cap_percent' => $this->penalty_cap_percent !== null ? (float) $this->getRawOriginal('penalty_cap_percent') : null,
            'is_default' => $this->is_default,
            'is_active' => $this->is_active,
            'tiers' => $this->whenLoaded('tiers', fn (): array => $this->tiers->sortBy('priority')->map(static fn ($tier): array => [
                'priority' => $tier->priority,
                'frt_minutes' => $tier->frt_minutes,
                'resolution_minutes' => $tier->resolution_minutes,
                'penalty_type' => $tier->penalty_type->value,
                'penalty_value' => (float) $tier->getRawOriginal('penalty_value'),
            ])->values()->all()),
        ];
    }
}
