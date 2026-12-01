<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services;

/**
 * Validates Swiss AHV/AVS (EAN-13), Italian Codice Fiscale, and IBAN (Mod-97),
 * and computes deterministic HMAC blind-index hashes for encrypted lookups.
 */
final class FiscalIdentifierValidator
{
    public function isValidSwissAhv(string $ahv): bool
    {
        $digits = preg_replace('/\D/', '', $ahv) ?? '';
        if (strlen($digits) !== 13 || ! str_starts_with($digits, '756')) {
            return false;
        }

        $sum = 0;
        for ($i = 0; $i < 12; $i++) {
            $digit = (int) $digits[$i];
            $sum += ($i % 2 === 0) ? $digit : $digit * 3;
        }
        $checkDigit = (10 - ($sum % 10)) % 10;

        return $checkDigit === (int) $digits[12];
    }

    public function isValidItalianCodiceFiscale(string $cf): bool
    {
        $normalized = strtoupper(trim($cf));
        if (preg_match('/^[A-Z]{6}[0-9LMNPQRSTUV]{2}[ABCDEHLMPRST][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]$/', $normalized) !== 1) {
            return false;
        }

        $oddMap = [
            '0' => 1, '1' => 0, '2' => 5, '3' => 7, '4' => 9, '5' => 13, '6' => 15, '7' => 17, '8' => 19, '9' => 21,
            'A' => 1, 'B' => 0, 'C' => 5, 'D' => 7, 'E' => 9, 'F' => 13, 'G' => 15, 'H' => 17, 'I' => 19, 'J' => 21,
            'K' => 2, 'L' => 4, 'M' => 18, 'N' => 20, 'O' => 11, 'P' => 3, 'Q' => 6, 'R' => 8, 'S' => 12, 'T' => 14,
            'U' => 16, 'V' => 10, 'W' => 22, 'X' => 25, 'Y' => 24, 'Z' => 23,
        ];
        $evenMap = [
            '0' => 0, '1' => 1, '2' => 2, '3' => 3, '4' => 4, '5' => 5, '6' => 6, '7' => 7, '8' => 8, '9' => 9,
            'A' => 0, 'B' => 1, 'C' => 2, 'D' => 3, 'E' => 4, 'F' => 5, 'G' => 6, 'H' => 7, 'I' => 8, 'J' => 9,
            'K' => 10, 'L' => 11, 'M' => 12, 'N' => 13, 'O' => 14, 'P' => 15, 'Q' => 16, 'R' => 17, 'S' => 18, 'T' => 19,
            'U' => 20, 'V' => 21, 'W' => 22, 'X' => 23, 'Y' => 24, 'Z' => 25,
        ];

        $sum = 0;
        for ($i = 0; $i < 15; $i++) {
            $ch = $normalized[$i];
            $sum += ($i % 2 === 0) ? ($oddMap[$ch] ?? 0) : ($evenMap[$ch] ?? 0);
        }
        $expected = chr(ord('A') + ($sum % 26));

        return $normalized[15] === $expected;
    }

    public function isValidIban(string $iban): bool
    {
        $normalized = strtoupper(preg_replace('/\s+/', '', $iban) ?? '');
        if (strlen($normalized) < 15 || strlen($normalized) > 34 || preg_match('/^[A-Z]{2}[0-9]{2}[A-Z0-9]+$/', $normalized) !== 1) {
            return false;
        }

        $rearranged = substr($normalized, 4).substr($normalized, 0, 4);
        $numeric = '';
        $len = strlen($rearranged);
        for ($i = 0; $i < $len; $i++) {
            $ch = $rearranged[$i];
            $numeric .= ctype_alpha($ch) ? (string) (ord($ch) - 55) : $ch;
        }

        $remainder = 0;
        $numLen = strlen($numeric);
        for ($i = 0; $i < $numLen; $i++) {
            $remainder = ($remainder * 10 + (int) $numeric[$i]) % 97;
        }

        return $remainder === 1;
    }

    public function blindIndex(string $value): string
    {
        $normalized = strtoupper(preg_replace('/[\s\.]+/', '', trim($value)) ?? '');

        return hash_hmac('sha256', $normalized, (string) config('app.key', 'fatturafacile-hcm-key'));
    }
}
