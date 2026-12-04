<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Projects\Models\ActiveProjectTimer;

/**
 * API representation of the running timer (schema ProjectsActiveTimer). The client ticks from started_at and
 * accumulated_seconds, corrected by the distance between its clock and server_time.
 *
 * @mixin ActiveProjectTimer
 */
final class ActiveProjectTimerResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var ActiveProjectTimer $timer */
        $timer = $this->resource;

        return [
            'id' => $timer->id,
            'project_id' => $timer->project_id,
            'project_name' => $timer->project?->name,
            'project_number' => $timer->project?->project_number,
            'wbs_node_id' => $timer->wbs_node_id,
            'wbs_name' => $timer->wbsNode?->title,
            'ticket_id' => $timer->ticket_id,
            'activity_type_code' => $timer->activity_type_code,
            'is_billable' => $timer->is_billable,
            'description' => $timer->description,
            'started_at' => $timer->started_at->toIso8601String(),
            'accumulated_seconds' => $timer->accumulated_seconds,
            'is_paused' => $timer->is_paused,
            'elapsed_seconds' => $timer->elapsedSeconds(),
            'server_time' => now()->toIso8601String(),
        ];
    }
}
