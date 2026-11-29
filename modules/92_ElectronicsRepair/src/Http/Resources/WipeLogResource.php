<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\WipeLog;

/**
 * One entry of the credential audit trail.
 *
 * @mixin WipeLog
 */
final class WipeLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'ticket_id' => $this->ticket_id,
            'event' => $this->event->value,
            'trigger' => $this->trigger->value,
            'had_passcode' => $this->had_passcode,
            'had_pattern' => $this->had_pattern,
            'proof_hash' => $this->proof_hash,
            'actor_id' => $this->actor_id,
            'occurred_at' => $this->occurred_at?->toIso8601String(),
        ];
    }
}
