<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ManufacturingCosting\Models\ProductionCostLedgerEntry;

/**
 * @mixin ProductionCostLedgerEntry
 */
final class LedgerEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'entry_type' => $this->entry_type->value,
            'posting_date' => $this->posting_date->toDateString(),
            'source_type' => $this->source_type,
            'source_id' => $this->source_id,
            'mfg_item_id' => $this->mfg_item_id,
            'work_center_id' => $this->work_center_id,
            'quantity' => (float) $this->quantity,
            'standard_rate' => (float) $this->standard_rate,
            'actual_rate' => (float) $this->actual_rate,
            'standard_amount' => (float) $this->standard_amount,
            'actual_amount' => (float) $this->actual_amount,
            'wip_delta' => (float) $this->wip_delta,
            'wip_balance_after' => (float) $this->wip_balance_after,
            'journal_entry_id' => $this->journal_entry_id,
            'description' => $this->description,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
