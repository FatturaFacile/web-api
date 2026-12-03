<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Services;

/**
 * GTIN / EAN helper: normalization to the 8, 12, 13 or 14 digit forms and the zero-padded variants under which the same article can be stored.
 */
final class Gtin
{
    private const array LENGTHS = [8, 12, 13, 14];

    /**
     * Digits only, zero-padded to the shortest valid length (suppliers often drop the leading zeros).
     * Returns null when the value is empty, longer than 14 digits or made of zeros only.
     */
    public static function normalize(?string $raw): ?string
    {
        if ($raw === null) {
            return null;
        }

        $digits = preg_replace('/\D+/', '', $raw) ?? '';

        if ($digits === '' || strlen($digits) > 14 || trim($digits, '0') === '') {
            return null;
        }

        foreach (self::LENGTHS as $length) {
            if (strlen($digits) <= $length) {
                return str_pad($digits, $length, '0', STR_PAD_LEFT);
            }
        }

        return null;
    }

    /**
     * Check digit of the GS1 modulo-10 algorithm.
     */
    public static function isValid(string $gtin): bool
    {
        if (! in_array(strlen($gtin), self::LENGTHS, true) || ! ctype_digit($gtin)) {
            return false;
        }

        $sum = 0;
        $weight = 3;

        for ($index = strlen($gtin) - 2; $index >= 0; $index--) {
            $sum += (int) $gtin[$index] * $weight;
            $weight = $weight === 3 ? 1 : 3;
        }

        return ((10 - $sum % 10) % 10) === (int) $gtin[strlen($gtin) - 1];
    }

    /**
     * Every stored spelling of the same number: the stripped digits padded to 8, 12, 13 and 14 digits.
     *
     * @return list<string>
     */
    public static function variants(?string $raw): array
    {
        $normalized = self::normalize($raw);

        if ($normalized === null) {
            return [];
        }

        $core = ltrim($normalized, '0');
        $variants = [];

        foreach (self::LENGTHS as $length) {
            if (strlen($core) <= $length) {
                $variants[] = str_pad($core, $length, '0', STR_PAD_LEFT);
            }
        }

        return array_values(array_unique($variants));
    }
}
