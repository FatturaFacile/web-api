<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\ValueObjects;

/**
 * The check letter algorithm shared by the Italian codice fiscale and the CIN of an Italian IBAN: the characters in odd
 * positions (1-based) are converted with the "odd" table, those in even positions with their natural value (digit, or
 * letter index), and the sum modulo 26 is the index of the letter.
 */
final class ItalianCheckLetter
{
    /** @var list<int> values of 0-9 and then A-Z in odd positions (0-9 and A-J share the first ten values) */
    private const array Odd = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23];

    public static function compute(string $characters): string
    {
        $sum = 0;

        foreach (str_split(strtoupper($characters)) as $index => $char) {
            $position = ctype_digit($char) ? (int) $char : ord($char) - 65;
            $sum += $index % 2 === 0 ? self::Odd[$position] : $position;
        }

        return chr(65 + $sum % 26);
    }
}
