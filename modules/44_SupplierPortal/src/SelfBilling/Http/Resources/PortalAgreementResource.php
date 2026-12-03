<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;

/**
 * An agreement as its supplier sees it on the portal: the terms and its own acceptance, never the internal approval
 * trail, the users of the company or the internal notes.
 *
 * @mixin SelfBillingAgreement
 */
final class PortalAgreementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'agreement_number' => $this->agreement_number,
            'status' => $this->status,
            'fiscal_regime' => $this->fiscal_regime,
            'document_type' => $this->document_type,
            'source_type' => $this->source_type,
            'frequency' => $this->frequency,
            'effective_from' => $this->effective_from->toDateString(),
            'effective_to' => $this->effective_to?->toDateString(),
            'currency' => $this->currency,
            'document_language' => $this->document_language,
            'payment_terms_days' => $this->payment_terms_days,
            'numbering_prefix' => $this->series_prefix,
            'is_accepted' => $this->isAccepted(),
            'accepted_at' => $this->accepted_at?->toIso8601String(),
            'acceptance_signed_on' => $this->acceptance_signed_on?->toDateString(),
            'acceptance_reference' => $this->acceptance_reference,
            'can_accept' => $this->accepted_at === null && in_array($this->status, ['PENDING_APPROVAL', 'ACTIVE', 'SUSPENDED'], true),
        ];
    }
}
