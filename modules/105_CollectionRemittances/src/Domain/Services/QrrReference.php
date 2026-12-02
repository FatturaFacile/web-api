<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use InvalidArgumentException;

/**
 * The 27 digit Swiss QR reference (QRR) and ESR reference number: 26 digits followed by the modulo 10 recursive check digit.
 */
final class QrrReference
{
    /** Carry table of the recursive modulo 10 (SIX, ISO 7064-like). */
    private const array TABLE = [0, 9, 4, 6, 8, 2, 7, 1, 3, 5];

    /**
     * Check digit of a numeric string.
     */
    public static function checkDigit(string $digits): int
    {
        if ($digits === '' || ! ctype_digit($digits)) {
            throw new InvalidArgumentException('The reference body must be numeric.');
        }

        $carry = 0;

        foreach (str_split($digits) as $digit) {
            $carry = self::TABLE[($carry + (int) $digit) % 10];
        }

        return (10 - $carry) % 10;
    }

    /**
     * Builds the 27 digit reference from a numeric prefix (the mandate or customer prefix) and a serial: the body is left padded with zeros to 26 digits.
     */
    public static function build(string $prefix, string $serial): string
    {
        $body = preg_replace('/\D/', '', $prefix.$serial) ?? '';

        if ($body === '' || strlen($body) > 26) {
            throw new InvalidArgumentException('The reference body must have 1 to 26 digits.');
        }

        $body = str_pad($body, 26, '0', STR_PAD_LEFT);

        return $body.self::checkDigit($body);
    }

    public static function isValid(string $reference): bool
    {
        $reference = (string) preg_replace('/\s+/', '', $reference);

        return strlen($reference) === 27 && ctype_digit($reference) && self::checkDigit(substr($reference, 0, 26)) === (int) $reference[26];
    }

    /** Printable form: groups of five from the right. */
    public static function format(string $reference): string
    {
        return trim(strrev(chunk_split(strrev($reference), 5, ' ')));
    }
}
