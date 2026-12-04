<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SandboxProvisioning\Models\SandboxOutboundSinkholeLog;

/**
 * One intercepted outbound message of a sandbox, as the sink-hole drawer shows it.
 *
 * @mixin SandboxOutboundSinkholeLog
 */
final class SinkholeLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'channel' => $this->channel->value,
            'destination' => $this->destination,
            'subject' => $this->subject,
            'payload' => $this->payload,
            'status' => $this->status,
            'occurred_at' => $this->occurred_at->toIso8601String(),
        ];
    }
}
