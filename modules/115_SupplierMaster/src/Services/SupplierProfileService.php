<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Support\Facades\DB;
use Modules\Procurement\Enums\SupplierQualificationStatus;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierQualificationService;
use Modules\SupplierMaster\Domain\ValueObjects\CodiceFiscale;
use Modules\SupplierMaster\Domain\ValueObjects\Iban;
use Modules\SupplierMaster\Domain\ValueObjects\PartitaIva;
use Modules\SupplierMaster\Domain\ValueObjects\SwissUid;
use Modules\SupplierMaster\Models\SupplierAddress;
use Modules\SupplierMaster\Models\SupplierMasterContact;
use Modules\SupplierMaster\Models\SupplierProfile;

/**
 * Saves the dual CH/IT master data of a supplier: normalises the fiscal and banking identifiers, keeps the legacy supplier
 * fields (VAT number, tax code, currency, terms) in step, replaces the addresses and contacts and applies the
 * qualification status.
 */
final readonly class SupplierProfileService
{
    /** Qualification statuses the master data form offers, mapped on the procurement qualification statuses. */
    public const array StatusMap = [
        'draft' => SupplierQualificationStatus::Prospect,
        'pending_review' => SupplierQualificationStatus::InQualification,
        'qualified' => SupplierQualificationStatus::Qualified,
        'suspended' => SupplierQualificationStatus::Suspended,
        'blacklisted' => SupplierQualificationStatus::Blacklisted,
    ];

    private const array ProfileFields = [
        'country_code', 'legal_name', 'trade_name', 'supplier_type', 'default_payment_method', 'minimum_order_value', 'lead_time_days', 'framework_contract_id', 'price_list_id',
        'ch_vat_liable', 'ch_vat_rate', 'avs_status', 'suva_number', 'suva_status', 'legal_form', 'legal_seat', 'bic', 'clearing_number', 'qr_reference_type',
        'sdi_code', 'pec_email', 'regime_fiscale', 'split_payment', 'withholding_enabled', 'withholding_rate', 'withholding_taxable_base_percent', 'withholding_reason_code',
        'pension_fund_enabled', 'pension_fund_type', 'pension_fund_rate', 'virtual_stamp_duty',
    ];

    public function __construct(
        private SupplierQualificationService $qualification,
        private SupplierMasterAudit $audit,
    ) {}

    public function find(Supplier $supplier): ?SupplierProfile
    {
        return SupplierProfile::query()->where('supplier_id', $supplier->id)->first();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function save(Supplier $supplier, array $data, ?string $userId): SupplierProfile
    {
        return DB::transaction(function () use ($supplier, $data, $userId): SupplierProfile {
            $profile = $this->find($supplier) ?? new SupplierProfile(['supplier_id' => $supplier->id, 'created_by' => $userId, 'legal_name' => $supplier->company_name, 'country_code' => $data['country_code'] ?? 'IT']);
            $before = $profile->exists ? $profile->only(['country_code', 'legal_name', 'uid_number', 'partita_iva', 'iban']) : null;

            $profile->fill(array_intersect_key($data, array_flip(self::ProfileFields)));
            $profile->fill($this->identifiers($data, (string) $profile->country_code));
            $profile->updated_by = $userId;
            $profile->save();

            $this->syncSupplier($supplier, $profile, $data);

            if (array_key_exists('addresses', $data)) {
                $this->replaceAddresses($supplier, (array) $data['addresses']);
            }

            if (array_key_exists('contacts', $data)) {
                $this->replaceContacts($supplier, (array) $data['contacts']);
            }

            if (isset($data['qualification_status'])) {
                $this->qualification->setStatus($supplier, self::StatusMap[$data['qualification_status']], $data['qualification_review_date'] ?? null, $data['qualification_notes'] ?? null);
            }

            $this->audit->record('SUPPLIER_MASTER_DATA_SAVED', $profile, $before, $profile->only(['country_code', 'legal_name', 'uid_number', 'partita_iva', 'iban']));

            return $profile->refresh();
        });
    }

    /**
     * Stores the outcome of an online lookup (Zefix or VIES) on the profile.
     *
     * @param  array<string, mixed>  $result
     */
    public function recordLookup(Supplier $supplier, string $source, array $result): void
    {
        $profile = $this->find($supplier);

        if ($profile === null || ($result['status'] ?? null) !== 'ok') {
            return;
        }

        $payload = (array) $profile->lookup_payload;
        $payload[$source] = $result;
        $profile->lookup_payload = $payload;

        if ($source === 'zefix') {
            $profile->zefix_verified_at = now();

            if (isset($result['company']) && is_array($result['company'])) {
                $profile->legal_seat ??= $result['company']['legal_seat'] ?? null;
                $profile->legal_form ??= $result['company']['legal_form'] ?? null;
            }
        } else {
            $profile->vies_verified_at = now();
        }

        $profile->save();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function identifiers(array $data, string $country): array
    {
        $fields = [];

        if (array_key_exists('uid_number', $data)) {
            $uid = filled($data['uid_number']) ? SwissUid::tryFrom((string) $data['uid_number']) : null;
            $fields['uid_number'] = $uid?->number;
            $fields['uid_vat_suffix'] = $uid?->vatSuffix;
        }

        if (array_key_exists('partita_iva', $data)) {
            $fields['partita_iva'] = filled($data['partita_iva']) ? PartitaIva::tryFrom((string) $data['partita_iva'])?->value : null;
        }

        if (array_key_exists('codice_fiscale', $data)) {
            $fields['codice_fiscale'] = filled($data['codice_fiscale']) ? CodiceFiscale::tryFrom((string) $data['codice_fiscale'])?->value : null;
        }

        if (array_key_exists('iban', $data)) {
            $iban = filled($data['iban']) ? Iban::tryFrom((string) $data['iban']) : null;
            $fields['iban'] = $iban?->value;
            $fields['is_qr_iban'] = $iban?->isQrIban() ?? false;

            if ($iban?->isSwiss() === true && ! array_key_exists('clearing_number', $data)) {
                $fields['clearing_number'] = $iban->institutionId();
            }
        }

        if (array_key_exists('sdi_code', $data)) {
            $fields['sdi_code'] = filled($data['sdi_code']) ? strtoupper((string) $data['sdi_code']) : null;
        }

        if ($country !== 'CH') {
            $fields['is_qr_iban'] = $fields['is_qr_iban'] ?? false;
        }

        return $fields;
    }

    /**
     * Keeps the legacy supplier columns in step with the identifiers of the profile.
     *
     * @param  array<string, mixed>  $data
     */
    private function syncSupplier(Supplier $supplier, SupplierProfile $profile, array $data): void
    {
        $update = [];

        if ($profile->country_code === 'CH' && $profile->uid_number !== null) {
            $update['vat_number'] = $profile->uid_vat_suffix === null ? $profile->uid_number : $profile->uid_number.' '.$profile->uid_vat_suffix;
        } elseif ($profile->partita_iva !== null) {
            $update['vat_number'] = 'IT'.$profile->partita_iva;
        }

        if ($profile->codice_fiscale !== null) {
            $update['fiscal_code'] = $profile->codice_fiscale;
        }

        foreach (['currency', 'payment_terms_code', 'incoterms'] as $field) {
            if (array_key_exists($field, $data)) {
                $update[$field] = $data[$field];
            }
        }

        if ($update !== []) {
            Supplier::query()->whereKey($supplier->id)->update($update);
        }
    }

    /**
     * @param  list<array<string, mixed>>  $addresses
     */
    private function replaceAddresses(Supplier $supplier, array $addresses): void
    {
        SupplierAddress::query()->where('supplier_id', $supplier->id)->get()->each->delete();

        foreach ($addresses as $address) {
            SupplierAddress::query()->create(array_merge(array_intersect_key($address, array_flip(['address_type', 'street', 'postal_code', 'city', 'province', 'country_code', 'is_primary'])), ['supplier_id' => $supplier->id]));
        }
    }

    /**
     * @param  list<array<string, mixed>>  $contacts
     */
    private function replaceContacts(Supplier $supplier, array $contacts): void
    {
        SupplierMasterContact::query()->where('supplier_id', $supplier->id)->get()->each->delete();

        foreach ($contacts as $contact) {
            SupplierMasterContact::query()->create(array_merge(array_intersect_key($contact, array_flip(['contact_type', 'name', 'email', 'phone', 'job_title', 'is_primary'])), ['supplier_id' => $supplier->id]));
        }
    }
}
