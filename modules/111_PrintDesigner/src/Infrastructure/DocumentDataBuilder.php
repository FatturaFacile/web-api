<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Infrastructure;

use App\Models\Contact;
use App\Models\Tenant;
use Illuminate\Support\Facades\Lang;
use Modules\PrintDesigner\Domain\Services\Compliance\ItFatturaPaCourtesyCopyDdtStrategy;

/**
 * Shared pieces of the render data of every document: the recipient, the company, the legal notices.
 */
final class DocumentDataBuilder
{
    /**
     * @return array<string, string|null>
     */
    public function customer(?Contact $contact): array
    {
        if ($contact === null) {
            return array_fill_keys(['Name', 'VatNumber', 'TaxCode', 'SdiCode', 'Pec', 'Address', 'Zip', 'City', 'Country', 'Email'], null);
        }

        $contact->loadMissing('addresses');
        $address = $contact->addresses->firstWhere('is_default', true) ?? $contact->addresses->first();
        $name = trim((string) $contact->company_name) !== '' ? (string) $contact->company_name : trim($contact->first_name.' '.$contact->last_name);

        return [
            'Name' => $name,
            'VatNumber' => $contact->vat_number,
            'TaxCode' => $contact->fiscal_code,
            'SdiCode' => $contact->sdi_code,
            'Pec' => $contact->pec,
            'Address' => $address === null ? null : trim($address->street.' '.$address->house_number),
            'Zip' => $address?->postal_code,
            'City' => $address?->city,
            'Country' => strtoupper((string) ($address === null ? $contact->country : $address->country)),
            'Email' => $contact->email,
        ];
    }

    /**
     * @return array<string, string|null>
     */
    public function company(Tenant $tenant): array
    {
        $company = (array) ($tenant->settings['preferences']['company'] ?? []);
        $street = trim((string) ($company['street'] ?? $company['address_line_1'] ?? ''));

        return [
            'Name' => (string) ($tenant->legal_name ?: $tenant->name),
            'VatNumber' => $tenant->vat_number,
            'Address' => $street === '' ? null : $street,
            'Zip' => isset($company['postal_code']) ? (string) $company['postal_code'] : null,
            'City' => isset($company['city']) ? (string) $company['city'] : null,
            'Country' => strtoupper((string) ($company['country'] ?? $tenant->country)),
            'Phone' => isset($company['phone']) ? (string) $company['phone'] : null,
            'Email' => isset($company['email']) ? (string) $company['email'] : null,
        ];
    }

    /**
     * The legal notices in the language of the recipient. The courtesy disclaimer is the Italian legal text in every language.
     *
     * @return array<string, string>
     */
    public function legal(string $language): array
    {
        return [
            'CourtesyDisclaimer' => ItFatturaPaCourtesyCopyDdtStrategy::DISCLAIMER,
            'SplitPaymentNotice' => Lang::get('print_designer.render.split_payment_notice', [], $language),
            'StampDutyNotice' => Lang::get('print_designer.render.stamp_duty_notice', [], $language),
        ];
    }
}
