<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BillsPortfolio\Models\ProtestDossier;

/**
 * @mixin ProtestDossier
 */
final class DossierResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'case_number' => $this->case_number,
            'portfolio_effect_id' => $this->portfolio_effect_id,
            'effect' => $this->whenLoaded('effect', fn (): array => [
                'id' => $this->effect->id,
                'protocol_number' => $this->effect->protocol_number,
                'effect_number' => $this->effect->effect_number,
                'effect_type' => $this->effect->effect_type->value,
                'status' => $this->effect->status->value,
                'due_date' => $this->effect->due_date->toDateString(),
                'drawee_name' => $this->effect->drawee_name,
            ]),
            'customer_id' => $this->customer_id,
            'customer_name' => $this->whenLoaded('customer', fn (): ?string => $this->customer === null ? null : (string) ($this->customer->company_name ?: trim($this->customer->first_name.' '.$this->customer->last_name))),
            'kind' => $this->kind->value,
            'reason_code' => $this->reason_code,
            'reason' => $this->reason,
            'event_date' => $this->event_date->toDateString(),
            'notary_name' => $this->notary_name,
            'nominal_amount' => (string) $this->nominal_amount,
            'bank_fees_amount' => (string) $this->bank_fees_amount,
            'protest_fees_amount' => (string) $this->protest_fees_amount,
            'default_interest_amount' => (string) $this->default_interest_amount,
            'total_recharged_amount' => (string) $this->total_recharged_amount,
            'fees_vat_exempt' => $this->fees_vat_exempt,
            'credit_block_applied' => $this->credit_block_applied,
            'recovery_status' => $this->recovery_status->value,
            'journal_entry_id' => $this->journal_entry_id,
            'reopened_installment_ids' => $this->reopened_installment_ids ?? [],
            'penalty_debit_note_id' => $this->penalty_debit_note_id,
            'previous_status' => $this->previous_status,
            'closed_at' => $this->closed_at?->toDateString(),
            'notes' => $this->notes,
        ];
    }
}
