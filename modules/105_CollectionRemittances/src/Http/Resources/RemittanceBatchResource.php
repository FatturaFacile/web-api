<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;

/**
 * @mixin CollectionRemittanceBatch
 */
final class RemittanceBatchResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'company_bank_account_id' => $this->company_bank_account_id,
            'bank_name' => $this->relationLoaded('bankAccount') ? $this->bankAccount?->bank_name : null,
            'bank_credit_line_id' => $this->bank_credit_line_id,
            'batch_number' => $this->batch_number,
            'remittance_date' => $this->remittance_date->toDateString(),
            'execution_date' => $this->execution_date->toDateString(),
            'batch_type' => $this->batch_type->value,
            'accounting_mode' => $this->accounting_mode->value,
            'status' => $this->status->value,
            'currency' => $this->currency,
            'total_amount' => (string) $this->total_amount,
            'advance_percentage' => (string) $this->advance_percentage,
            'advance_amount' => (string) $this->advance_amount,
            'credit_line_limit_used' => (string) $this->credit_line_limit_used,
            'accrued_interest_estimate' => (string) $this->accrued_interest_estimate,
            'commission_amount' => (string) $this->commission_amount,
            'grace_days' => $this->grace_days,
            'items_count' => $this->whenCounted('items'),
            'has_file' => $this->generated_file_path !== null,
            'file_name' => $this->generated_file_name,
            'files' => [
                'main' => $this->generated_file_path !== null,
                'assifact' => $this->assifact_xml_file_path !== null,
                'fatturapa_cession' => $this->fatturapa_cession_xml_path !== null,
                'cession_bordereau' => $this->cession_bordereau_path !== null,
            ],
            'presentation_journal_entry_id' => $this->presentation_journal_entry_id,
            'items' => RemittanceItemResource::collection($this->whenLoaded('items')),
            'unpaid_returns' => UnpaidReturnResource::collection($this->whenLoaded('unpaids')),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
