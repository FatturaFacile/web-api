<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;

/**
 * A queued downlink command as the edge collector receives it: the native protocol command it has to write to the controller.
 *
 * @mixin MachineDownlinkDispatch
 */
final class CollectorCommandResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'gateway_id' => $this->gateway_id,
            'protocol_used' => $this->protocol_used->value,
            'part_program_code' => $this->part_program_code,
            'command_payload' => $this->command_payload,
            'dispatched_at' => $this->dispatched_at->toIso8601String(),
        ];
    }
}
