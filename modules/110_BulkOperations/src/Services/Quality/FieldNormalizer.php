<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Quality;

use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;

/**
 * Normalization rules of the data quality engine: whitespace, casing, IBAN / QR-IBAN, Swiss UID and Italian partita IVA, codice fiscale,
 * phone numbers (E.164 style) and postal codes (CAP / NPA). Each rule is applied only when its code is part of the enabled set.
 */
final class FieldNormalizer
{
    private const array CasedNameFields = ['first_name', 'last_name', 'city'];

    private const array CodeFields = ['country', 'country_iso', 'country_of_origin', 'currency'];

    /**
     * @param  array<string, true>  $enabled  enabled normalizer codes as keys
     * @param  string|null  $country  ISO country of the record, used by the phone and postal code rules
     */
    public function normalize(BulkFieldDefinition $field, ?string $value, array $enabled, ?string $country = null): ?string
    {
        if ($value === null) {
            return null;
        }

        if (isset($enabled['trim'])) {
            $value = trim($value);
        }

        if ($value === '') {
            return null;
        }

        if (isset($enabled['collapse_spaces']) && $field->type === BulkFieldType::String) {
            $value = (string) preg_replace('/\s+/u', ' ', $value);
        }

        if ($field->type === BulkFieldType::String) {
            if (isset($enabled['uppercase_codes']) && in_array($field->name, self::CodeFields, true)) {
                $value = mb_strtoupper($value);
            }

            if (isset($enabled['title_case_names']) && in_array($field->name, self::CasedNameFields, true)) {
                $value = $this->titleCase($value);
            }

            return $value;
        }

        return match ($field->type) {
            BulkFieldType::Email => isset($enabled['lowercase_email']) ? mb_strtolower($value) : $value,
            BulkFieldType::Iban => isset($enabled['iban']) ? $this->iban($value) : $value,
            BulkFieldType::Vat => isset($enabled['vat']) ? $this->vat($value) : $value,
            BulkFieldType::FiscalCode => isset($enabled['fiscal_code']) ? $this->fiscalCode($value) : $value,
            BulkFieldType::Phone => isset($enabled['phone']) ? $this->phone($value, $country) : $value,
            BulkFieldType::PostalCode => isset($enabled['postal_code']) ? $this->postalCode($value, $country) : $value,
            default => $value,
        };
    }

    public function iban(string $value): string
    {
        return strtoupper((string) preg_replace('/[\s\-.]+/', '', $value));
    }

    /**
     * Italian partita IVA: IT + 11 digits. Swiss UID: CHE-123.456.789 with the optional MWST / TVA / IVA suffix. Other countries are
     * upper-cased without separators.
     */
    public function vat(string $value): string
    {
        $compact = strtoupper((string) preg_replace('/[\s\-.]+/', '', $value));

        if (preg_match('/^CHE(\d{9})(MWST|TVA|IVA)?$/', $compact, $match) === 1) {
            $digits = $match[1];
            $formatted = sprintf('CHE-%s.%s.%s', substr($digits, 0, 3), substr($digits, 3, 3), substr($digits, 6, 3));

            return isset($match[2]) ? $formatted.' '.$match[2] : $formatted;
        }

        if (preg_match('/^\d{11}$/', $compact) === 1) {
            return 'IT'.$compact;
        }

        return $compact;
    }

    public function fiscalCode(string $value): string
    {
        return strtoupper((string) preg_replace('/\s+/', '', $value));
    }

    /**
     * Strips the formatting; `00` becomes `+`; a number without international prefix receives the prefix of the record country
     * (Italy keeps the leading zero of a landline, Switzerland drops the trunk zero).
     */
    public function phone(string $value, ?string $country): string
    {
        $value = trim($value);
        $plus = str_starts_with($value, '+');
        $digits = (string) preg_replace('/\D+/', '', $value);

        if ($digits === '') {
            return $value;
        }

        if ($plus) {
            return '+'.$digits;
        }

        if (str_starts_with($digits, '00')) {
            return '+'.substr($digits, 2);
        }

        return match (strtoupper((string) $country)) {
            'IT' => '+39'.$digits,
            'CH' => '+41'.ltrim($digits, '0'),
            default => $digits,
        };
    }

    public function postalCode(string $value, ?string $country): string
    {
        $value = trim($value);

        return match (strtoupper((string) $country)) {
            'IT' => ctype_digit($value) ? str_pad($value, 5, '0', STR_PAD_LEFT) : $value,
            'CH', 'LI' => ctype_digit($value) ? str_pad($value, 4, '0', STR_PAD_LEFT) : $value,
            default => $value,
        };
    }

    private function titleCase(string $value): string
    {
        // Mixed case input ("McDonald", "De Luca") is a deliberate spelling and stays as it is
        if ($value !== mb_strtoupper($value) && $value !== mb_strtolower($value)) {
            return $value;
        }

        return mb_convert_case($value, MB_CASE_TITLE, 'UTF-8');
    }
}
