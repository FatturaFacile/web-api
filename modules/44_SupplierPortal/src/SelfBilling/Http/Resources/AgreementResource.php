<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;

/**
 * A self-billing agreement as the buyer sees it, with the approval trail and the acceptance evidence.
 *
 * @mixin SelfBillingAgreement
 */
final class AgreementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'agreement_number' => $this->agreement_number,
            'supplier_id' => $this->supplier_id,
            'supplier_name' => $this->whenLoaded('supplier', fn () => $this->supplier?->company_name),
            'status' => $this->status,
            'fiscal_regime' => $this->fiscal_regime,
            'document_type' => $this->document_type,
            'source_type' => $this->source_type,
            'frequency' => $this->frequency,
            'effective_from' => $this->effective_from->toDateString(),
            'effective_to' => $this->effective_to?->toDateString(),
            'series' => [
                'prefix' => $this->series_prefix,
                'next_number' => $this->series_next_number,
                'year' => $this->series_year,
                'yearly_reset' => $this->series_yearly_reset,
                'padding' => $this->series_padding,
            ],
            'currency' => $this->currency,
            'document_language' => $this->document_language,
            'supplier_fiscal_regime' => $this->supplier_fiscal_regime,
            'default_vat_rate' => $this->default_vat_rate,
            'default_vat_nature' => $this->default_vat_nature,
            'vat_legal_reference' => $this->vat_legal_reference,
            'payment_terms_days' => $this->payment_terms_days,
            'payment_terms_code' => $this->payment_terms_code,
            'acceptance' => [
                'is_accepted' => $this->isAccepted(),
                'source' => $this->acceptance_source,
                'signed_on' => $this->acceptance_signed_on?->toDateString(),
                'reference' => $this->acceptance_reference,
                'has_document' => $this->acceptance_document_path !== null,
                'accepted_at' => $this->accepted_at?->toIso8601String(),
                'accepted_ip' => $this->accepted_ip,
                'accepted_by' => $this->accepted_by_label,
            ],
            'created_by' => $this->created_by,
            'submitted_by' => $this->submitted_by,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'decided_by' => $this->decided_by,
            'decided_at' => $this->decided_at?->toIso8601String(),
            'status_reason' => $this->status_reason,
            'last_period_to' => $this->last_period_to?->toDateString(),
            'next_run_on' => $this->next_run_on?->toDateString(),
            'last_run_at' => $this->last_run_at?->toIso8601String(),
            'notes' => $this->notes,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
