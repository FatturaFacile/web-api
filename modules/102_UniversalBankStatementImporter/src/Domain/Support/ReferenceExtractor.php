<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Support;

/**
 * Finds the Swiss QR reference (27 digits, modulo 10 recursive check digit) and the ISO 11649 creditor reference (`RF` + 2 check digits + up to 21
 * characters, modulo 97) in the free text of a movement. Only references with a valid check digit are returned, so a 27 digit account or order
 * number is not mistaken for a payment reference.
 */
final class ReferenceExtractor
{
    private const array MOD10_TABLE = [0, 9, 4, 6, 8, 2, 7, 1, 3, 5];

    /**
     * @return array{qr_reference: string|null, scor_reference: string|null}
     */
    public static function find(string $text): array
    {
        return ['qr_reference' => self::findQrReference($text), 'scor_reference' => self::findScorReference($text)];
    }

    public static function findQrReference(string $text): ?string
    {
        if (preg_match_all('/(?<![\d])(?:\d{2}(?: ?\d{5}){5}|\d{27})(?![\d])/', $text, $matches) < 1) {
            return null;
        }

        foreach ($matches[0] as $candidate) {
            $digits = str_replace(' ', '', $candidate);

            if (self::isValidQrReference($digits)) {
                return $digits;
            }
        }

        return null;
    }

    public static function findScorReference(string $text): ?string
    {
        if (preg_match_all('/(?<![A-Z0-9])RF\d{2}[A-Z0-9 ]{1,40}/i', $text, $matches) < 1) {
            return null;
        }

        foreach ($matches[0] as $candidate) {
            $compact = strtoupper(str_replace(' ', '', $candidate));

            for ($length = min(25, strlen($compact)); $length >= 5; $length--) {
                $reference = substr($compact, 0, $length);

                if (self::isValidScorReference($reference)) {
                    return $reference;
                }
            }
        }

        return null;
    }

    public static function isValidQrReference(string $digits): bool
    {
        if (preg_match('/^\d{27}$/', $digits) !== 1) {
            return false;
        }

        $carry = 0;

        for ($i = 0; $i < 26; $i++) {
            $carry = self::MOD10_TABLE[($carry + (int) $digits[$i]) % 10];
        }

        return (10 - $carry) % 10 === (int) $digits[26];
    }

    public static function isValidScorReference(string $reference): bool
    {
        $reference = strtoupper($reference);

        if (preg_match('/^RF\d{2}[A-Z0-9]{1,21}$/', $reference) !== 1) {
            return false;
        }

        $rearranged = substr($reference, 4).substr($reference, 0, 4);
        $numeric = '';

        foreach (str_split($rearranged) as $char) {
            $numeric .= ctype_alpha($char) ? (string) (ord($char) - 55) : $char;
        }

        $remainder = 0;

        foreach (str_split($numeric) as $digit) {
            $remainder = ($remainder * 10 + (int) $digit) % 97;
        }

        return $remainder === 1;
    }
}
