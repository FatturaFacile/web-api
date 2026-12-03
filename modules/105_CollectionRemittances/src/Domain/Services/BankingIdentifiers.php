<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

/**
 * Format checks of the banking identifiers a mandate or a remittance carries: IBAN (ISO 13616 mod 97), BIC (ISO 9362), SEPA creditor
 * identifier (ISO 7064 mod 97-10 check digits) and the ABI / CAB coordinates inside an Italian IBAN.
 */
final class BankingIdentifiers
{
    public static function normalizeIban(string $iban): string
    {
        return strtoupper((string) preg_replace('/\s+/', '', $iban));
    }

    public static function isValidIban(string $iban): bool
    {
        $iban = self::normalizeIban($iban);

        if (! preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$/', $iban)) {
            return false;
        }

        return self::mod97(substr($iban, 4).substr($iban, 0, 4)) === 1;
    }

    public static function isValidBic(string $bic): bool
    {
        return (bool) preg_match('/^[A-Z]{4}[A-Z]{2}[A-Z0-9]{2}([A-Z0-9]{3})?$/', strtoupper(trim($bic)));
    }

    /**
     * SEPA creditor identifier: country (2), check digits (2), business code (3), national identifier (up to 28). The check digits are
     * computed on the national identifier with the country and `00` appended; the business code is not part of the check.
     */
    public static function isValidSepaCreditorId(string $id): bool
    {
        $id = strtoupper((string) preg_replace('/\s+/', '', $id));

        if (! preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{3}[A-Z0-9]{1,28}$/', $id)) {
            return false;
        }

        $rearranged = substr($id, 7).substr($id, 0, 2).'00';

        return 98 - self::mod97($rearranged) === (int) substr($id, 2, 2);
    }

    /**
     * ABI (bank) and CAB (branch) of an Italian IBAN (IT, 2 check digits, CIN, ABI 5, CAB 5, account 12).
     *
     * @return array{abi: string, cab: string}|null
     */
    public static function abiCabFromIban(string $iban): ?array
    {
        $iban = self::normalizeIban($iban);

        if (! str_starts_with($iban, 'IT') || strlen($iban) !== 27) {
            return null;
        }

        return ['abi' => substr($iban, 5, 5), 'cab' => substr($iban, 10, 5)];
    }

    /** Twelve digit account number of an Italian IBAN. */
    public static function accountFromIban(string $iban): ?string
    {
        $iban = self::normalizeIban($iban);

        return str_starts_with($iban, 'IT') && strlen($iban) === 27 ? substr($iban, 15, 12) : null;
    }

    /**
     * Swiss IBAN institution identifier (clearing number, positions 5-9) used by LSV+ and BDD.
     */
    public static function swissClearingFromIban(string $iban): ?string
    {
        $iban = self::normalizeIban($iban);

        return (str_starts_with($iban, 'CH') || str_starts_with($iban, 'LI')) && strlen($iban) === 21 ? substr($iban, 4, 5) : null;
    }

    /** QR-IBANs of Switzerland have an institution identifier between 30000 and 31999. */
    public static function isQrIban(string $iban): bool
    {
        $clearing = self::swissClearingFromIban($iban);

        return $clearing !== null && (int) $clearing >= 30000 && (int) $clearing <= 31999;
    }

    /** Remainder of the division by 97 of an alphanumeric string (letters count as 10 to 35), computed in chunks. */
    private static function mod97(string $value): int
    {
        $numeric = '';

        foreach (str_split($value) as $char) {
            $numeric .= ctype_alpha($char) ? (string) (ord($char) - 55) : $char;
        }

        $remainder = 0;

        foreach (str_split($numeric, 7) as $chunk) {
            $remainder = (int) (($remainder.$chunk) % 97);
        }

        return $remainder;
    }
}
