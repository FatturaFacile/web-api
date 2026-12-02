<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Models\PatrolTour;

/**
 * @mixin PatrolTour
 */
final class TourResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'site_id' => $this->site_id,
            'tour_code' => $this->tour_code,
            'name' => $this->name,
            'route_description' => $this->route_description,
            'scheduled_start_time' => $this->scheduled_start_time,
            'expected_duration_minutes' => (int) $this->expected_duration_minutes,
            'recurrence' => $this->recurrence->value,
            'tolerance_minutes' => (int) $this->tolerance_minutes,
            'is_active' => $this->is_active,
            'site' => $this->whenLoaded('site', fn (): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name]),
            'checkpoints' => CheckpointResource::collection($this->whenLoaded('checkpoints')),
        ];
    }
}
