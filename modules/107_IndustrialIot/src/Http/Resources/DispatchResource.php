<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;

/**
 * @mixin MachineDownlinkDispatch
 */
final class DispatchResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'gateway_id' => $this->gateway_id,
            'work_order_id' => $this->work_order_id,
            'work_order_phase_id' => $this->work_order_phase_id,
            'dispatched_by_user_id' => $this->dispatched_by_user_id,
            'part_program_code' => $this->part_program_code,
            'recipe_parameters' => $this->recipe_parameters ?? [],
            'target_quantity' => (string) $this->target_quantity,
            'protocol_used' => $this->protocol_used->value,
            'dispatch_status' => $this->dispatch_status->value,
            'machine_ack_payload' => $this->machine_ack_payload,
            'dispatched_at' => $this->dispatched_at->toIso8601String(),
            'acknowledged_at' => $this->acknowledged_at?->toIso8601String(),
        ];
    }
}
