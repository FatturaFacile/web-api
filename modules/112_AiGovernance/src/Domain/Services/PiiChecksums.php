<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Services;

/**
 * Check digits of the identifiers the detector recognises. A candidate that fails its check digit is not an identifier (an order number, a
 * reference), which keeps the false positives out of the prompts.
 */
final class PiiChecksums
{
    /** Length of the IBAN per country (ISO 13616) for the countries of the cross border business of the platform and their neighbours. */
    private const array IBAN_LENGTHS = [
        'CH' => 21, 'LI' => 21, 'IT' => 27, 'DE' => 22, 'FR' => 27, 'AT' => 20, 'ES' => 24, 'GB' => 22, 'NL' => 18, 'BE' => 16, 'LU' => 20,
        'PT' => 25, 'IE' => 22, 'SM' => 27, 'MC' => 27, 'DK' => 18, 'SE' => 24, 'NO' => 15, 'FI' => 18, 'PL' => 28, 'CZ' => 24, 'HU' => 28,
        'GR' => 27, 'MT' => 31, 'CY' => 28, 'HR' => 21, 'SI' => 19, 'SK' => 24, 'RO' => 24, 'BG' => 22,
    ];

    /** @var array<string, int> */
    private const array CF_ODD = [
        '0' => 1, '1' => 0, '2' => 5, '3' => 7, '4' => 9, '5' => 13, '6' => 15, '7' => 17, '8' => 19, '9' => 21,
        'A' => 1, 'B' => 0, 'C' => 5, 'D' => 7, 'E' => 9, 'F' => 13, 'G' => 15, 'H' => 17, 'I' => 19, 'J' => 21, 'K' => 2, 'L' => 4, 'M' => 18,
        'N' => 20, 'O' => 11, 'P' => 3, 'Q' => 6, 'R' => 8, 'S' => 12, 'T' => 14, 'U' => 16, 'V' => 10, 'W' => 22, 'X' => 25, 'Y' => 24, 'Z' => 23,
    ];

    /**
     * Expected length of the IBAN of a country, null for a country the table does not know.
     */
    public static function ibanLength(string $countryCode): ?int
    {
        return self::IBAN_LENGTHS[strtoupper($countryCode)] ?? null;
    }

    /**
     * ISO 13616 IBAN: shape, length of the country and the mod 97 check.
     */
    public static function ibanValid(string $iban): bool
    {
        $iban = strtoupper((string) preg_replace('/\s+/', '', $iban));

        if (preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$/', $iban) !== 1) {
            return false;
        }

        $expected = self::ibanLength(substr($iban, 0, 2));

        if (($expected !== null && strlen($iban) !== $expected) || strlen($iban) > 34) {
            return false;
        }

        $rearranged = substr($iban, 4).substr($iban, 0, 4);
        $remainder = 0;

        foreach (str_split($rearranged) as $char) {
            $digits = ctype_alpha($char) ? (string) (ord($char) - 55) : $char;

            foreach (str_split($digits) as $digit) {
                $remainder = ($remainder * 10 + (int) $digit) % 97;
            }
        }

        return $remainder === 1;
    }

    /**
     * Swiss AHV / AVS number: 756 + 9 digits, the last one the EAN-13 check digit.
     */
    public static function avsValid(string $number): bool
    {
        $digits = (string) preg_replace('/\D/', '', $number);

        return strlen($digits) === 13 && str_starts_with($digits, '756') && self::ean13($digits);
    }

    public static function ean13(string $digits): bool
    {
        if (preg_match('/^\d{13}$/', $digits) !== 1) {
            return false;
        }

        $sum = 0;

        for ($i = 0; $i < 12; $i++) {
            $sum += (int) $digits[$i] * ($i % 2 === 0 ? 1 : 3);
        }

        return (10 - $sum % 10) % 10 === (int) $digits[12];
    }

    /**
     * Swiss UID (CHE + 9 digits): modulo 11 check digit with the weights 5 4 3 2 7 6 5 4.
     */
    public static function uidValid(string $uid): bool
    {
        $digits = (string) preg_replace('/\D/', '', $uid);

        if (strlen($digits) !== 9) {
            return false;
        }

        $weights = [5, 4, 3, 2, 7, 6, 5, 4];
        $sum = 0;

        foreach ($weights as $i => $weight) {
            $sum += (int) $digits[$i] * $weight;
        }

        $check = 11 - $sum % 11;

        if ($check === 10) {
            return false;
        }

        return ($check === 11 ? 0 : $check) === (int) $digits[8];
    }

    /**
     * Italian personal Codice Fiscale: 16 characters with the check character of the odd/even table (omocodia letters are accepted).
     */
    public static function codiceFiscaleValid(string $code): bool
    {
        $code = strtoupper(trim($code));

        if (preg_match('/^[A-Z0-9]{16}$/', $code) !== 1) {
            return false;
        }

        $sum = 0;

        for ($i = 0; $i < 15; $i++) {
            $char = $code[$i];

            if ($i % 2 === 0) {
                $sum += self::CF_ODD[$char] ?? 0;
            } else {
                $sum += ctype_digit($char) ? (int) $char : ord($char) - 65;
            }
        }

        return chr(65 + $sum % 26) === $code[15];
    }

    /**
     * Italian Partita IVA, also the numeric Codice Fiscale of a company: 11 digits, Luhn variant on the first ten.
     */
    public static function partitaIvaValid(string $number): bool
    {
        $digits = (string) preg_replace('/\D/', '', (string) preg_replace('/^\s*IT/i', '', $number));

        if (strlen($digits) !== 11 || $digits === str_repeat('0', 11)) {
            return false;
        }

        $sum = 0;

        for ($i = 0; $i < 10; $i++) {
            $digit = (int) $digits[$i];

            if ($i % 2 === 1) {
                $digit *= 2;
                $digit = $digit > 9 ? $digit - 9 : $digit;
            }

            $sum += $digit;
        }

        return (10 - $sum % 10) % 10 === (int) $digits[10];
    }

    /**
     * Luhn check of a payment card number (13 to 19 digits).
     */
    public static function luhnValid(string $number): bool
    {
        $digits = (string) preg_replace('/\D/', '', $number);
        $length = strlen($digits);

        if ($length < 13 || $length > 19 || count(array_unique(str_split($digits))) === 1) {
            return false;
        }

        $sum = 0;

        for ($i = 0; $i < $length; $i++) {
            $digit = (int) $digits[$length - 1 - $i];

            if ($i % 2 === 1) {
                $digit *= 2;
                $digit = $digit > 9 ? $digit - 9 : $digit;
            }

            $sum += $digit;
        }

        return $sum % 10 === 0;
    }
}
