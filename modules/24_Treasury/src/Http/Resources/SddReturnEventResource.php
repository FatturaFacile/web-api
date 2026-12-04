<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Treasury\Models\SddReturnEvent;

/**
 * @mixin SddReturnEvent
 */
final class SddReturnEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'collection_item_id' => $this->sdd_collection_item_id,
            'mandate_id' => $this->mandate_id,
            'receivable_item_id' => $this->receivable_item_id,
            'reason_code' => $this->reason_code,
            'reason_description' => $this->reason_description,
            'amount' => (string) $this->amount,
            'bank_fee' => (string) $this->bank_fee,
            'source_file' => $this->source_file,
            'mandate_action' => $this->mandate_action,
            'reversal_journal_id' => $this->reversal_journal_id,
            'processed_at' => $this->processed_at->toIso8601String(),
        ];
    }
}
