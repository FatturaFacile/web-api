<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Treasury\Models\SddCollectionBatch;

/**
 * @mixin SddCollectionBatch
 */
final class SddCollectionBatchResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bank_account_id' => $this->bank_account_id,
            'batch_reference' => $this->batch_reference,
            'scheme' => $this->scheme,
            'collection_date' => $this->collection_date->toDateString(),
            'creditor_identifier' => $this->creditor_identifier,
            'cbi_cuc' => $this->cbi_cuc,
            'status' => $this->status,
            'currency' => $this->currency,
            'items_count' => $this->items_count,
            'total_amount' => (string) $this->total_amount,
            'message_id' => $this->message_id,
            'xml_sha256' => $this->xml_sha256,
            'prenotification_waived' => $this->prenotification_waived,
            'exported_at' => $this->exported_at?->toIso8601String(),
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'items' => $this->whenLoaded('items', fn () => $this->items->map(static fn ($item): array => [
                'id' => $item->id,
                'mandate_id' => $item->mandate_id,
                'receivable_item_id' => $item->receivable_item_id,
                'amount' => (string) $item->amount,
                'sequence_type' => $item->sequence_type,
                'end_to_end_id' => $item->end_to_end_id,
                'remittance_info' => $item->remittance_info,
                'status' => $item->status,
                'return_reason_code' => $item->return_reason_code,
                'returned_at' => $item->returned_at?->toIso8601String(),
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
