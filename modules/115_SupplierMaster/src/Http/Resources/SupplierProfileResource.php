<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Models\SupplierAddress;
use Modules\SupplierMaster\Models\SupplierMasterContact;
use Modules\SupplierMaster\Models\SupplierProfile;
use Modules\SupplierMaster\Services\SupplierRegistryQuery;

/**
 * Master data of a supplier: the procurement supplier, the CH/IT profile, the addresses and the contacts.
 *
 * @property array{supplier: Supplier, profile: ?SupplierProfile, addresses: iterable<SupplierAddress>, contacts: iterable<SupplierMasterContact>} $resource
 */
final class SupplierProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var Supplier $supplier */
        $supplier = $this->resource['supplier'];
        /** @var SupplierProfile|null $profile */
        $profile = $this->resource['profile'];

        return [
            'supplier_id' => (string) $supplier->id,
            'supplier_code' => (string) $supplier->supplier_code,
            'company_name' => (string) $supplier->company_name,
            'currency' => (string) $supplier->currency,
            'payment_terms_code' => $supplier->payment_terms_code,
            'incoterms' => $supplier->incoterms,
            'vat_number' => $supplier->vat_number,
            'fiscal_code' => $supplier->fiscal_code,
            'qualification_status' => (string) $supplier->qualification_status,
            'master_status' => SupplierRegistryQuery::masterStatus((string) $supplier->qualification_status),
            'qualification_review_date' => $supplier->qualification_review_date?->toDateString(),
            'rating_score' => $supplier->rating_score === null ? null : (float) $supplier->rating_score,
            'rating_tier' => $supplier->rating_score === null ? null : (string) $supplier->rating,
            'profile' => $profile === null ? null : [
                'country_code' => $profile->country_code,
                'legal_name' => $profile->legal_name,
                'trade_name' => $profile->trade_name,
                'supplier_type' => $profile->supplier_type,
                'default_payment_method' => $profile->default_payment_method,
                'minimum_order_value' => $profile->minimum_order_value,
                'lead_time_days' => $profile->lead_time_days,
                'framework_contract_id' => $profile->framework_contract_id,
                'price_list_id' => $profile->price_list_id,
                'uid_number' => $profile->uid_number,
                'uid_vat_suffix' => $profile->uid_vat_suffix,
                'ch_vat_liable' => $profile->ch_vat_liable,
                'ch_vat_rate' => $profile->ch_vat_rate,
                'avs_status' => $profile->avs_status,
                'suva_number' => $profile->suva_number,
                'suva_status' => $profile->suva_status,
                'legal_form' => $profile->legal_form,
                'legal_seat' => $profile->legal_seat,
                'iban' => $profile->iban,
                'is_qr_iban' => $profile->is_qr_iban,
                'qr_reference_type' => $profile->qr_reference_type,
                'bic' => $profile->bic,
                'clearing_number' => $profile->clearing_number,
                'partita_iva' => $profile->partita_iva,
                'codice_fiscale' => $profile->codice_fiscale,
                'sdi_code' => $profile->sdi_code,
                'pec_email' => $profile->pec_email,
                'regime_fiscale' => $profile->regime_fiscale,
                'split_payment' => $profile->split_payment,
                'withholding_enabled' => $profile->withholding_enabled,
                'withholding_rate' => $profile->withholding_rate,
                'withholding_taxable_base_percent' => $profile->withholding_taxable_base_percent,
                'withholding_reason_code' => $profile->withholding_reason_code,
                'pension_fund_enabled' => $profile->pension_fund_enabled,
                'pension_fund_type' => $profile->pension_fund_type,
                'pension_fund_rate' => $profile->pension_fund_rate,
                'virtual_stamp_duty' => $profile->virtual_stamp_duty,
                'zefix_verified_at' => $profile->zefix_verified_at?->toIso8601String(),
                'vies_verified_at' => $profile->vies_verified_at?->toIso8601String(),
            ],
            'addresses' => collect($this->resource['addresses'])->map(static fn (SupplierAddress $address): array => $address->only(['id', 'address_type', 'street', 'postal_code', 'city', 'province', 'country_code', 'is_primary']))->values()->all(),
            'contacts' => collect($this->resource['contacts'])->map(static fn (SupplierMasterContact $contact): array => $contact->only(['id', 'contact_type', 'name', 'email', 'phone', 'job_title', 'is_primary']))->values()->all(),
        ];
    }
}
