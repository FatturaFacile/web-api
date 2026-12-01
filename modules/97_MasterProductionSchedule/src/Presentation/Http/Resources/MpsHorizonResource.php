<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;

/**
 * @mixin MpsPlanningHorizon
 */
final class MpsHorizonResource extends JsonResource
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
            'is_active' => $this->is_active,
            'horizon_start' => $this->horizon_start->toDateString(),
            'horizon_end' => $this->horizon_end->toDateString(),
            'anchor_date' => $this->anchor_date->toDateString(),
            'bucket_granularity' => $this->bucket_granularity->value,
            'frozen_time_fence_days' => $this->frozen_time_fence_days,
            'slushy_time_fence_days' => $this->slushy_time_fence_days,
            'liquid_time_fence_days' => $this->liquid_time_fence_days,
            'net_demand_consumption_rule' => $this->net_demand_consumption_rule->value,
            'consumption_backward_buckets' => $this->consumption_backward_buckets,
            'consumption_forward_buckets' => $this->consumption_forward_buckets,
            'working_calendar_id' => $this->working_calendar_id,
            'last_import_at' => $this->last_import_at?->toIso8601String(),
            'last_recalculated_at' => $this->last_recalculated_at?->toIso8601String(),
            'released_at' => $this->released_at?->toIso8601String(),
            'schedules_count' => $this->whenCounted('schedules'),
        ];
    }
}
