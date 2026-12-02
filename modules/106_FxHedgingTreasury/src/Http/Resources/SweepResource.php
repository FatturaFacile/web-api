<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\DailySweepJournalEntry;

/**
 * Daily sweep journal line.
 *
 * @mixin DailySweepJournalEntry
 */
final class SweepResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'pool_id' => $this->pool_id,
            'participant_id' => $this->participant_id,
            'run_id' => $this->run_id,
            'sweep_date' => $this->sweep_date->toDateString(),
            'status' => $this->status->value,
            'direction' => $this->direction->value,
            'is_virtual' => $this->is_virtual,
            'balance_before' => $this->balance_before,
            'transfer_amount' => $this->transfer_amount,
            'balance_after' => $this->balance_after,
            'applied_rate' => $this->applied_rate === null ? null : (string) $this->applied_rate,
            'safe_harbour_status' => $this->safe_harbour_status,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
