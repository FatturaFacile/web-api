<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Services;

use App\Models\Contact;

/**
 * The fields of a partner the MDM screens show and the merge wizard compares.
 */
final class PartnerSummary
{
    /**
     * Fields compared field by field in the merge wizard (the survivor keeps its value unless the user picks the other side).
     *
     * @var list<string>
     */
    public const array MERGEABLE_FIELDS = [
        'company_name', 'first_name', 'last_name', 'legal_type', 'legal_form', 'country', 'vat_number', 'uid_number', 'fiscal_code', 'eori_number',
        'sdi_code', 'pec', 'email', 'phone', 'iban', 'qr_iban', 'payment_terms_days', 'payment_term_id', 'price_list_id', 'document_language',
        'default_incoterm', 'rea_number_province', 'share_capital', 'vat_active_status', 'registry_source', 'registry_last_verified_at',
    ];

    /**
     * @return array<string, mixed>
     */
    public static function of(Contact $partner): array
    {
        $company = trim((string) $partner->company_name);
        $display = $company !== '' ? $company : trim(((string) $partner->first_name).' '.((string) $partner->last_name));

        return [
            'id' => (string) $partner->getKey(),
            'type' => $partner->type,
            'display_name' => $display !== '' ? $display : '-',
            'company_name' => $partner->company_name,
            'first_name' => $partner->first_name,
            'last_name' => $partner->last_name,
            'country' => $partner->country,
            'vat_number' => $partner->vat_number,
            'uid_number' => $partner->uid_number,
            'fiscal_code' => $partner->fiscal_code,
            'email' => $partner->email,
            'phone' => $partner->phone,
            'registry_last_verified_at' => $partner->registry_last_verified_at?->toIso8601String(),
        ];
    }

    /**
     * Every mergeable field of the partner, the IBANs masked down to their last four characters (the wizard compares, it never shows a full IBAN).
     *
     * @return array<string, mixed>
     */
    public static function fields(Contact $partner): array
    {
        $fields = [];
        foreach (self::MERGEABLE_FIELDS as $field) {
            $value = $partner->getAttribute($field);
            $fields[$field] = match (true) {
                $value instanceof \DateTimeInterface => $value->format(DATE_ATOM),
                in_array($field, ['iban', 'qr_iban'], true) && is_string($value) && $value !== '' => self::mask($value),
                default => $value,
            };
        }

        return $fields;
    }

    public static function mask(string $value): string
    {
        $length = strlen($value);

        return $length <= 4 ? $value : str_repeat('•', $length - 4).substr($value, -4);
    }
}
