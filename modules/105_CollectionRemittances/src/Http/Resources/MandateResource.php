<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollectionRemittances\Models\DirectDebitMandate;

/**
 * @mixin DirectDebitMandate
 */
final class MandateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $customer = $this->relationLoaded('customer') ? $this->customer : null;

        return [
            'id' => $this->id,
            'customer_id' => $this->customer_id,
            'customer_name' => $customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name.' '.$customer->last_name)),
            'company_bank_account_id' => $this->company_bank_account_id,
            'scheme_type' => $this->scheme_type->value,
            'unique_mandate_reference' => $this->unique_mandate_reference,
            'creditor_identifier' => $this->creditor_identifier,
            'debtor_iban' => $this->debtor_iban,
            'debtor_bic' => $this->debtor_bic,
            'debtor_name' => $this->debtor_name,
            'debtor_address' => $this->debtor_address,
            'sequence_type' => $this->sequence_type->value,
            'status' => $this->status->value,
            'signed_at' => $this->signed_at?->toDateString(),
            'has_signed_document' => $this->signed_mandate_document_path !== null,
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'revocation_reason' => $this->revocation_reason,
            'last_collection_date' => $this->last_collection_date?->toDateString(),
            'esr_qrr_reference_prefix' => $this->esr_qrr_reference_prefix,
            'bank_mandate_registered' => $this->bank_mandate_registered,
            'debtor_is_business' => $this->debtor_is_business,
            'ebill_direct_debit_active' => $this->ebill_direct_debit_active,
            'ebill_transition_status' => $this->ebill_transition_status,
            'is_collectable' => $this->isCollectable(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
