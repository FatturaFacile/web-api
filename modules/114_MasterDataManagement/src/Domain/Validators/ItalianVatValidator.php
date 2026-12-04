<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Validators;

/**
 * Italian Partita IVA: eleven digits whose last digit is the Luhn variant check digit (digits in even positions are doubled, 9 is
 * subtracted from doubles above 9). The same checksum protects the eleven digit fiscal code of legal entities.
 */
final class ItalianVatValidator
{
    /**
     * @return string|null the eleven digits (an optional IT prefix and any separator removed), or null when the number is invalid
     */
    public static function normalize(?string $value): ?string
    {
        $clean = strtoupper((string) preg_replace('/[\s.\-]/', '', (string) $value));
        $clean = (string) preg_replace('/^IT/', '', $clean);

        return preg_match('/^\d{11}$/', $clean) === 1 && self::checksumMatches($clean) ? $clean : null;
    }

    public static function isValid(?string $value): bool
    {
        return self::normalize($value) !== null;
    }

    public static function checksumMatches(string $elevenDigits): bool
    {
        if (preg_match('/^\d{11}$/', $elevenDigits) !== 1 || str_starts_with($elevenDigits, '0000000')) {
            return false;
        }

        $sum = 0;
        for ($index = 0; $index < 10; $index++) {
            $digit = (int) $elevenDigits[$index];
            if ($index % 2 === 1) {
                $digit *= 2;
                if ($digit > 9) {
                    $digit -= 9;
                }
            }
            $sum += $digit;
        }

        return (10 - ($sum % 10)) % 10 === (int) $elevenDigits[10];
    }
}
