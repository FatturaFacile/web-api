<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Validators;

/**
 * Italian Codice Fiscale: sixteen alphanumeric characters for a person (the last one is a check letter computed from the odd/even
 * position tables, omocodia letters allowed in the digit positions) or eleven digits for an entity (same checksum as the Partita IVA).
 */
final class ItalianFiscalCodeValidator
{
    private const array ODD = [
        '0' => 1, '1' => 0, '2' => 5, '3' => 7, '4' => 9, '5' => 13, '6' => 15, '7' => 17, '8' => 19, '9' => 21,
        'A' => 1, 'B' => 0, 'C' => 5, 'D' => 7, 'E' => 9, 'F' => 13, 'G' => 15, 'H' => 17, 'I' => 19, 'J' => 21,
        'K' => 2, 'L' => 4, 'M' => 18, 'N' => 20, 'O' => 11, 'P' => 3, 'Q' => 6, 'R' => 8, 'S' => 12, 'T' => 14,
        'U' => 16, 'V' => 10, 'W' => 22, 'X' => 25, 'Y' => 24, 'Z' => 23,
    ];

    private const string PERSON_PATTERN = '/^[A-Z]{6}[0-9LMNPQRSTUV]{2}[ABCDEHLMPRST][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]$/';

    public static function normalize(?string $value): ?string
    {
        $clean = strtoupper((string) preg_replace('/[\s.\-]/', '', (string) $value));

        if (preg_match('/^\d{11}$/', $clean) === 1) {
            return ItalianVatValidator::checksumMatches($clean) ? $clean : null;
        }

        return self::personChecksumMatches($clean) ? $clean : null;
    }

    public static function isValid(?string $value): bool
    {
        return self::normalize($value) !== null;
    }

    public static function isEntityCode(?string $value): bool
    {
        return preg_match('/^\d{11}$/', (string) preg_replace('/[\s.\-]/', '', (string) $value)) === 1;
    }

    /**
     * True when the text has the shape of a fiscal code, whatever its check character.
     */
    public static function looksLikeFiscalCode(?string $value): bool
    {
        $clean = strtoupper((string) preg_replace('/[\s.\-]/', '', (string) $value));

        return preg_match(self::PERSON_PATTERN, $clean) === 1;
    }

    private static function personChecksumMatches(string $code): bool
    {
        if (preg_match(self::PERSON_PATTERN, $code) !== 1) {
            return false;
        }

        $sum = 0;
        for ($index = 0; $index < 15; $index++) {
            $char = $code[$index];
            $sum += $index % 2 === 0 ? self::ODD[$char] : (ctype_digit($char) ? (int) $char : ord($char) - 65);
        }

        return chr(65 + ($sum % 26)) === $code[15];
    }
}
