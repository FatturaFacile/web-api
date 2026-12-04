<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Quality;

/**
 * Pure check-digit algorithms of the identifiers the data quality engine validates: IBAN (ISO 13616 mod 97), Italian partita IVA
 * (Luhn variant), Italian codice fiscale (control character), Swiss UID / IDI (mod 11).
 */
final class Checksums
{
    private const array CfOdd = [
        '0' => 1, '1' => 0, '2' => 5, '3' => 7, '4' => 9, '5' => 13, '6' => 15, '7' => 17, '8' => 19, '9' => 21,
        'A' => 1, 'B' => 0, 'C' => 5, 'D' => 7, 'E' => 9, 'F' => 13, 'G' => 15, 'H' => 17, 'I' => 19, 'J' => 21,
        'K' => 2, 'L' => 4, 'M' => 18, 'N' => 20, 'O' => 11, 'P' => 3, 'Q' => 6, 'R' => 8, 'S' => 12, 'T' => 14,
        'U' => 16, 'V' => 10, 'W' => 22, 'X' => 25, 'Y' => 24, 'Z' => 23,
    ];

    public static function iban(string $iban): bool
    {
        $iban = strtoupper(str_replace(' ', '', $iban));

        if (preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$/', $iban) !== 1) {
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
     * @param  string  $digits  the 11 digits of the partita IVA (without the IT prefix)
     */
    public static function italianVat(string $digits): bool
    {
        if (preg_match('/^\d{11}$/', $digits) !== 1) {
            return false;
        }

        $sum = 0;

        for ($index = 0; $index < 10; $index++) {
            $digit = (int) $digits[$index];

            if ($index % 2 === 1) {
                $digit *= 2;
                $digit = $digit > 9 ? $digit - 9 : $digit;
            }

            $sum += $digit;
        }

        return (10 - $sum % 10) % 10 === (int) $digits[10];
    }

    public static function italianFiscalCode(string $code): bool
    {
        $code = strtoupper($code);

        if (preg_match('/^[A-Z]{6}[0-9LMNPQRSTUV]{2}[A-EHLMPR-T][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]$/', $code) !== 1) {
            return false;
        }

        $sum = 0;

        for ($index = 0; $index < 15; $index++) {
            $char = $code[$index];

            if ($index % 2 === 0) {
                $sum += self::CfOdd[$char];

                continue;
            }

            $sum += ctype_digit($char) ? (int) $char : ord($char) - 65;
        }

        return chr(65 + $sum % 26) === $code[15];
    }

    /**
     * @param  string  $digits  the 9 digits of the UID (CHE-123.456.789 without separators and prefix)
     */
    public static function swissUid(string $digits): bool
    {
        if (preg_match('/^\d{9}$/', $digits) !== 1) {
            return false;
        }

        $weights = [5, 4, 3, 2, 7, 6, 5, 4];
        $sum = 0;

        foreach ($weights as $index => $weight) {
            $sum += $weight * (int) $digits[$index];
        }

        $check = 11 - $sum % 11;
        $check = $check === 11 ? 0 : $check;

        return $check !== 10 && $check === (int) $digits[8];
    }
}
