<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\AccountingEntry;

/**
 * Generated accounting entry.
 *
 * @mixin AccountingEntry
 */
final class AccountingEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_id' => $this->contract_id,
            'allocation_id' => $this->allocation_id,
            'valuation_id' => $this->valuation_id,
            'event_type' => $this->event_type->value,
            'entry_date' => $this->entry_date->toDateString(),
            'standard' => $this->standard,
            'jurisdiction' => $this->jurisdiction,
            'description' => $this->description,
            'lines' => $this->lines,
            'total_amount' => $this->total_amount,
            'status' => $this->status->value,
            'journal_entry_id' => $this->journal_entry_id,
            'posted_at' => $this->posted_at?->toIso8601String(),
        ];
    }
}
