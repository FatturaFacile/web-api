<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosCashMovement;

/**
 * @mixin PosCashMovement
 */
final class PosCashMovementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'pos_session_id' => (string) $this->pos_session_id,
            'client_offline_uuid' => $this->client_offline_uuid,
            'user_id' => $this->user_id,
            'type' => $this->type->value,
            'amount' => PosMoney::norm((string) $this->getRawOriginal('amount')),
            'reason' => $this->reason,
            'reference' => $this->reference,
            'occurred_at' => $this->occurred_at?->toIso8601String(),
        ];
    }
}
