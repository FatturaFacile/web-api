<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;

/**
 * @mixin CollectionRemittanceItem
 */
final class RemittanceItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $customer = $this->relationLoaded('customer') ? $this->customer : null;

        return [
            'id' => $this->id,
            'batch_id' => $this->batch_id,
            'installment_id' => $this->installment_id,
            'customer_id' => $this->customer_id,
            'customer_name' => $customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name.' '.$customer->last_name)),
            'mandate_id' => $this->mandate_id,
            'mandate_reference' => $this->mandate_reference,
            'sequence_type' => $this->sequence_type?->value,
            'amount' => (string) $this->amount,
            'advance_amount' => (string) $this->advance_amount,
            'due_date' => $this->due_date->toDateString(),
            'debtor_iban' => $this->debtor_iban,
            'debtor_abi' => $this->debtor_abi,
            'debtor_cab' => $this->debtor_cab,
            'qrr_reference' => $this->qrr_reference,
            'end_to_end_id' => $this->end_to_end_id,
            'refund_window_ends_at' => $this->refund_window_ends_at?->toDateString(),
            'status' => $this->status->value,
            'settlement_journal_entry_id' => $this->settlement_journal_entry_id,
            'settled_at' => $this->settled_at?->toIso8601String(),
        ];
    }
}
