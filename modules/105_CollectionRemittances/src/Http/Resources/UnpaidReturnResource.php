<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollectionRemittances\Models\CustomerCollectionRating;
use Modules\CollectionRemittances\Models\UnpaidReturnAndRecall;

/**
 * @mixin UnpaidReturnAndRecall
 */
final class UnpaidReturnResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $customer = $this->relationLoaded('customer') ? $this->customer : null;
        $rating = CustomerCollectionRating::query()->where('customer_id', $this->customer_id)->first();
        $note = $this->relationLoaded('penaltyDebitNote') ? $this->penaltyDebitNote : null;
        $reopened = $this->relationLoaded('reopenedInstallment') ? $this->reopenedInstallment : null;

        return [
            'id' => $this->id,
            'remittance_batch_id' => $this->remittance_batch_id,
            'batch_number' => $this->relationLoaded('batch') ? $this->batch?->batch_number : null,
            'remittance_item_id' => $this->remittance_item_id,
            'original_installment_id' => $this->original_installment_id,
            'customer_id' => $this->customer_id,
            'customer_name' => $customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name.' '.$customer->last_name)),
            'return_type' => $this->return_type->value,
            'r_transaction' => $this->r_transaction?->value,
            'return_reason_code_iso' => $this->return_reason_code_iso,
            'return_reason_source' => $this->return_reason_source,
            'return_date' => $this->return_date->toDateString(),
            'original_amount' => (string) $this->original_amount,
            'bank_unpaid_charges_amount' => (string) $this->bank_unpaid_charges_amount,
            'customer_penalty_rebill_amount' => (string) $this->customer_penalty_rebill_amount,
            'reopened_installment_id' => $this->reopened_installment_id,
            'reopened_due_date' => $reopened?->due_date->toDateString(),
            'reopened_status' => $reopened?->status,
            'penalty_debit_note_id' => $this->penalty_debit_note_id,
            'penalty_debit_note_number' => $note?->note_number,
            'penalty_debit_note_status' => $note?->status,
            'journal_entry_id' => $this->journal_entry_id,
            'input_channel' => $this->input_channel,
            'rating' => $rating === null ? null : ['score' => $rating->score, 'unpaid_count' => $rating->unpaid_count, 'risk_status' => $rating->risk_status->value],
        ];
    }
}
