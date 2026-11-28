<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\QuoteUpdate;

/**
 * A microscope quote update. The approval token is never part of it.
 *
 * @mixin QuoteUpdate
 */
final class QuoteUpdateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'ticket_id' => $this->ticket_id,
            'finding' => $this->finding,
            'quote_delta' => $this->quote_delta,
            'status' => $this->status->value,
            'sent_channel' => $this->sent_channel?->value,
            'sent_at' => $this->sent_at?->toIso8601String(),
            'expires_at' => $this->expires_at?->toIso8601String(),
            'responded_at' => $this->responded_at?->toIso8601String(),
        ];
    }
}
