<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Models\MspRenewalProposal;

/**
 * A renewal proposal (the quote opened for the next hour pack).
 *
 * @mixin MspRenewalProposal
 */
final class RenewalProposalResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'msp_contract_id' => $this->msp_contract_id,
            'quote_id' => $this->quote_id,
            'status' => $this->status->value,
            'trigger' => $this->trigger,
            'pack_hours' => (float) $this->getRawOriginal('pack_hours'),
            'unit_price' => (float) $this->getRawOriginal('unit_price'),
            'net_amount' => (float) $this->getRawOriginal('net_amount'),
            'currency' => $this->currency,
            'balance_at_trigger' => (float) $this->getRawOriginal('balance_at_trigger'),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
