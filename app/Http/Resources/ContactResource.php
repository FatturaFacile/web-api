<?php

declare(strict_types=1);

namespace App\Http\Resources;

use App\Models\Contact;
use App\Models\User;
use App\Services\Security\PiiMasker;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CustomFields\Application\Services\CustomFieldPresenter;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;

/**
 * @mixin Contact
 */
class ContactResource extends JsonResource
{
    /**
     * Dynamic data masking: the clear value only for callers holding privacy.pii.unmask.
     */
    private function maskedFor(Request $request, ?string $value): ?string
    {
        if ($value === null || $value === '') {
            return $value;
        }

        $user = $request->user();
        $tenantId = $this->tenant_id !== null ? (string) $this->tenant_id : null;

        if ($user instanceof User && $user->hasTenantPermission($tenantId, PiiMasker::PERMISSION)) {
            return $value;
        }

        return (new PiiMasker)->iban($value);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            ...app(CustomFieldPresenter::class)->present(CustomFieldEntity::Customer, $this->resource),
            'id' => $this->id,
            'tenant_id' => $this->tenant_id,
            'type' => $this->type,
            'legal_type' => $this->legal_type,
            'country' => $this->country,
            'company_name' => $this->company_name,
            'first_name' => $this->first_name,
            'last_name' => $this->last_name,
            'email' => $this->email,
            'phone' => $this->phone,
            'vat_number' => $this->vat_number,
            'fiscal_code' => $this->fiscal_code,
            'uid_number' => $this->uid_number,
            'eori_number' => $this->eori_number,
            'default_incoterm' => $this->default_incoterm,
            'sdi_code' => $this->sdi_code,
            'pec' => $this->pec,
            'is_public_administration' => (bool) $this->is_public_administration,
            'is_healthcare_entity' => (bool) $this->is_healthcare_entity,
            'ipa_office_name' => $this->ipa_office_name,
            'ipa_administration_name' => $this->ipa_administration_name,
            'ipa_status' => $this->ipa_status,
            'ipa_verified_at' => $this->ipa_verified_at?->toIso8601String(),
            'nso_endpoint_id' => $this->nso_endpoint_id,
            'document_language' => $this->document_language,
            'iban' => $this->maskedFor($request, $this->iban),
            'qr_iban' => $this->maskedFor($request, $this->qr_iban),
            'payment_terms_days' => $this->payment_terms_days,
            'parent_id' => $this->parent_id,
            'hierarchy_type' => $this->hierarchy_type,
            'ebill_recipient_id' => $this->ebill_recipient_id,
            'ebill_status' => $this->ebill_status ?? 'unknown',
            'ebill_channel_type' => $this->ebill_channel_type,
            'ebill_verified_at' => $this->ebill_verified_at?->toISOString(),
            'ebill_opt_in_preferred' => (bool) $this->ebill_opt_in_preferred,
            'fiscal_verified_at' => $this->fiscal_verified_at?->toISOString(),
            'fiscal_verification_source' => $this->fiscal_verification_source,
            'registry_source' => $this->registry_source,
            'rea_number_province' => $this->rea_number_province,
            'share_capital' => $this->share_capital,
            'legal_form' => $this->legal_form,
            'vat_active_status' => $this->vat_active_status,
            'registry_last_verified_at' => $this->registry_last_verified_at?->toISOString(),
            'addresses' => ContactAddressResource::collection($this->whenLoaded('addresses')),
            'persons' => ContactPersonResource::collection($this->whenLoaded('persons')),
            'created_at' => $this->created_at?->toISOString(),
            'updated_at' => $this->updated_at?->toISOString(),
        ];
    }
}
