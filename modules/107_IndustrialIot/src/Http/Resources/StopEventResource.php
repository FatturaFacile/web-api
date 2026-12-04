<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialIot\Models\MachineStopEvent;

/**
 * @mixin MachineStopEvent
 */
final class StopEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'gateway_id' => $this->gateway_id,
            'gateway_name' => $this->gateway?->name,
            'work_center_id' => $this->work_center_id,
            'work_order_id' => $this->work_order_id,
            'started_at' => $this->started_at->toIso8601String(),
            'ended_at' => $this->ended_at?->toIso8601String(),
            'duration_seconds' => $this->ended_at === null ? max($this->duration_seconds, (int) $this->started_at->diffInSeconds(now(), true)) : $this->duration_seconds,
            'is_micro_stop' => $this->is_micro_stop,
            'stop_category' => $this->stop_category->value,
            'operator_reason_code' => $this->operator_reason_code,
            'operator_notes' => $this->operator_notes,
            'requires_operator_reason' => $this->requires_operator_reason,
        ];
    }
}
