<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\ItalianSdi\FatturaPaBuilderService;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingParty;

/**
 * The two parties of a self-billed document: the supplier (from the supplier record and its contact and billing
 * address) and the company that issues the document on its behalf (the tenant).
 */
final readonly class SelfBillingPartyResolver
{
    /** Document languages the company documents exist in. */
    public const array Languages = ['it', 'de', 'fr', 'en'];

    public function __construct(private FatturaPaBuilderService $fatturaPa) {}

    public function supplier(Supplier $supplier): SelfBillingParty
    {
        $contact = Contact::query()->where('tenant_id', $supplier->tenant_id)->find($supplier->contact_id ?? $supplier->id);
        $address = $contact?->addresses()->where('type', 'billing')->first() ?? $contact?->addresses()->first();
        $name = (string) ($contact?->company_name ?: trim((string) $contact?->first_name.' '.(string) $contact?->last_name) ?: $supplier->company_name);
        $vat = $this->clean($supplier->vat_number ?: $contact?->vat_number);
        $uid = $this->clean($contact?->uid_number) ?? ($vat !== null && str_starts_with(strtoupper($vat), 'CHE') ? $vat : null);

        return new SelfBillingParty(
            name: $name,
            firstName: $contact?->company_name ? null : $contact?->first_name,
            lastName: $contact?->company_name ? null : $contact?->last_name,
            vatNumber: $vat,
            fiscalCode: $this->clean($supplier->fiscal_code ?: $contact?->fiscal_code),
            uid: $uid,
            street: $address?->street,
            postalCode: $address?->postal_code,
            city: $address?->city,
            province: $address?->state_canton,
            country: strtoupper((string) ($contact?->country ?: 'IT')),
            iban: $this->clean($contact?->iban),
            qrIban: $this->clean($contact?->qr_iban),
            email: $contact?->email,
            language: $this->language($contact?->document_language),
        );
    }

    public function company(Tenant $tenant): SelfBillingParty
    {
        $address = $this->fatturaPa->tenantAddress($tenant);

        return new SelfBillingParty(
            name: (string) ($tenant->legal_name ?: $tenant->name),
            firstName: null,
            lastName: null,
            vatNumber: $this->clean($tenant->vat_number),
            fiscalCode: $this->clean($tenant->fiscal_code),
            uid: $this->clean($tenant->uid_number),
            street: $address['street'],
            postalCode: $address['postal_code'],
            city: $address['city'],
            province: $address['province'],
            country: strtoupper((string) ($tenant->country ?: 'IT')),
            iban: $this->clean($tenant->iban),
            qrIban: $this->clean($tenant->qr_iban),
            email: null,
            language: null,
            sdiCode: $tenant->sdi_code,
            pec: $tenant->pec_email,
        );
    }

    /**
     * The language of the documents of an agreement: the one of the agreement, else the one of the supplier, else the
     * language of the procedure (Italian for Italy, German for Switzerland).
     */
    public function documentLanguage(?string $agreementLanguage, SelfBillingParty $supplier, string $regime): string
    {
        return $this->language($agreementLanguage) ?? $supplier->language ?? ($regime === 'CH' ? 'de' : 'it');
    }

    private function language(?string $value): ?string
    {
        $language = strtolower(substr(trim((string) $value), 0, 2));

        return in_array($language, self::Languages, true) ? $language : null;
    }

    private function clean(mixed $value): ?string
    {
        $text = trim((string) $value);

        return $text === '' ? null : $text;
    }
}
