<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Validators;

/**
 * Swiss enterprise identification number (UID, CHE-123.456.789) with the modulo 11 check digit of the Federal Statistical Office:
 * weights 5,4,3,2,7,6,5,4 on the first eight digits; the check digit is 11 - (sum mod 11), 11 becomes 0 and 10 is never issued.
 * A VAT number is the UID followed by MWST, TVA or IVA (language of the register).
 */
final class SwissUidValidator
{
    private const array WEIGHTS = [5, 4, 3, 2, 7, 6, 5, 4];

    /**
     * @return string|null the canonical form CHE-123.456.789, or null when the format or the check digit is wrong
     */
    public static function normalize(?string $value): ?string
    {
        $digits = self::digits($value);

        return $digits === null || ! self::checksumMatches($digits) ? null : self::format($digits);
    }

    public static function isValid(?string $value): bool
    {
        return self::normalize($value) !== null;
    }

    /**
     * True when the text has the shape of a UID (CHE and nine digits), whatever its check digit.
     */
    public static function looksLikeUid(?string $value): bool
    {
        return self::digits($value) !== null;
    }

    public static function hasVatSuffix(?string $value): bool
    {
        return preg_match('/\d\s*(MWST|TVA|IVA|UST)\s*$/', strtoupper(trim((string) $value))) === 1;
    }

    /**
     * Validates a Swiss VAT number: a valid UID plus a MWST/TVA/IVA suffix.
     */
    public static function isValidVat(?string $value): bool
    {
        return self::hasVatSuffix($value) && self::isValid($value);
    }

    public static function checkDigit(string $firstEightDigits): ?int
    {
        if (preg_match('/^\d{8}$/', $firstEightDigits) !== 1) {
            return null;
        }

        $sum = 0;
        foreach (self::WEIGHTS as $index => $weight) {
            $sum += (int) $firstEightDigits[$index] * $weight;
        }

        return match ($check = 11 - ($sum % 11)) {
            11 => 0,
            10 => null,
            default => $check,
        };
    }

    /**
     * Nine digits of the UID, or null when the text is not shaped like one.
     */
    private static function digits(?string $value): ?string
    {
        $upper = strtoupper(trim((string) $value));
        $upper = (string) preg_replace('/\s*(MWST|TVA|IVA|UST)\s*$/', '', $upper);

        if (preg_match('/^CHE[\s.\-]*(\d{3})[\s.\-]*(\d{3})[\s.\-]*(\d{3})$/', $upper, $m) !== 1) {
            return null;
        }

        return $m[1].$m[2].$m[3];
    }

    private static function checksumMatches(string $nineDigits): bool
    {
        $expected = self::checkDigit(substr($nineDigits, 0, 8));

        return $expected !== null && $expected === (int) $nineDigits[8];
    }

    private static function format(string $nineDigits): string
    {
        return 'CHE-'.substr($nineDigits, 0, 3).'.'.substr($nineDigits, 3, 3).'.'.substr($nineDigits, 6, 3);
    }
}
