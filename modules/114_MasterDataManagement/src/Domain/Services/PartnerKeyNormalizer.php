<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Services;

/**
 * Canonical forms of the keys that identify a partner, so that every spelling of the same VAT number, UID, fiscal code, phone number or
 * mailbox compares equal. Only comparison keys: nothing here changes what the user stored.
 */
final class PartnerKeyNormalizer
{
    /**
     * Mailbox providers that say nothing about the company: a shared domain is never evidence of a duplicate.
     */
    private const array FREE_MAIL_DOMAINS = [
        'gmail.com', 'googlemail.com', 'outlook.com', 'hotmail.com', 'hotmail.it', 'live.com', 'yahoo.com', 'yahoo.it', 'icloud.com', 'me.com',
        'libero.it', 'virgilio.it', 'alice.it', 'tin.it', 'tiscali.it', 'fastwebnet.it', 'aruba.it', 'pec.it', 'legalmail.it', 'gmx.ch', 'gmx.net',
        'bluewin.ch', 'sunrise.ch', 'hispeed.ch', 'protonmail.com', 'proton.me', 'web.de', 'libero.com',
    ];

    /**
     * VAT number or UID reduced to its identifying digits: uppercase alphanumerics, EU country prefix and Swiss MWST/TVA/IVA suffix removed
     * (IT01234567890, 01234567890 and "IT 012 3456 7890" are one key; CHE-123.456.789 MWST becomes CHE123456789).
     */
    public static function vat(?string $value): ?string
    {
        $clean = strtoupper((string) preg_replace('/[^A-Za-z0-9]/', '', (string) $value));
        $clean = (string) preg_replace('/^(CHE\d{9})(MWST|TVA|IVA|UST)$/', '$1', $clean);

        if ($clean === '') {
            return null;
        }

        if (preg_match('/^(?!CHE)[A-Z]{2}(\d{8,})$/', $clean, $match) === 1) {
            return $match[1];
        }

        return $clean;
    }

    public static function taxCode(?string $value): ?string
    {
        $clean = strtoupper((string) preg_replace('/[^A-Za-z0-9]/', '', (string) $value));

        return $clean === '' ? null : $clean;
    }

    /**
     * Digits only, without international prefix and without the Italian or Swiss country code; numbers under six digits are not identifiers.
     */
    public static function phone(?string $value): ?string
    {
        $raw = trim((string) $value);
        $digits = (string) preg_replace('/\D/', '', $raw);
        $international = str_starts_with($raw, '+') || str_starts_with($digits, '00');

        if (str_starts_with($digits, '00')) {
            $digits = substr($digits, 2);
        }

        if ($international && (str_starts_with($digits, '39') || str_starts_with($digits, '41'))) {
            $digits = substr($digits, 2);
        }

        return strlen($digits) < 6 ? null : $digits;
    }

    /**
     * Domain of the mailbox, or null for shared providers and malformed addresses.
     */
    public static function emailDomain(?string $email): ?string
    {
        $clean = strtolower(trim((string) $email));
        $at = strrpos($clean, '@');

        if ($at === false || $at === strlen($clean) - 1) {
            return null;
        }

        $domain = substr($clean, $at + 1);

        return in_array($domain, self::FREE_MAIL_DOMAINS, true) ? null : $domain;
    }

    public static function iban(?string $value): ?string
    {
        $clean = strtoupper((string) preg_replace('/\s+/', '', (string) $value));

        return $clean === '' ? null : $clean;
    }
}
