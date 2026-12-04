<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Services;

/**
 * The Swiss enterprise identification number with the VAT suffix, `CHE-123.456.789 MWST` (also written TVA or IVA by language). The ninth digit is a
 * modulus 11 check digit over the first eight with the weights 5, 4, 3, 2, 7, 6, 5, 4.
 */
final class SwissUidMwst
{
    private const string Pattern = '/^CHE-(\d{3})\.(\d{3})\.(\d{3})(?: (MWST|TVA|IVA))?$/';

    /**
     * @return string|null the number in the canonical `CHE-123.456.789 MWST` form, or null when it is not a valid UID
     */
    public static function normalize(string $value): ?string
    {
        $value = strtoupper(trim($value));

        if (preg_match(self::Pattern, $value, $parts) !== 1) {
            return null;
        }

        $digits = $parts[1].$parts[2].$parts[3];

        if (! self::checkDigitMatches($digits)) {
            return null;
        }

        return 'CHE-'.$parts[1].'.'.$parts[2].'.'.$parts[3].' '.($parts[4] ?? 'MWST');
    }

    public static function isValid(string $value): bool
    {
        return self::normalize($value) !== null;
    }

    private static function checkDigitMatches(string $digits): bool
    {
        $weights = [5, 4, 3, 2, 7, 6, 5, 4];
        $sum = 0;

        foreach ($weights as $index => $weight) {
            $sum += (int) $digits[$index] * $weight;
        }

        $check = 11 - ($sum % 11);

        if ($check === 11) {
            $check = 0;
        }

        return $check !== 10 && $check === (int) $digits[8];
    }
}
