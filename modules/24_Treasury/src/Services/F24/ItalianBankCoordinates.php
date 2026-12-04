<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

/**
 * BBAN components of an Italian IBAN (`ITkk C AAAAA BBBBB CCCCCCCCCCCC`) and the check of its CIN, the national check
 * character that the F24 flow carries on its own.
 */
final class ItalianBankCoordinates
{
    private const array ODD = [
        '0' => 1, '1' => 0, '2' => 5, '3' => 7, '4' => 9, '5' => 13, '6' => 15, '7' => 17, '8' => 19, '9' => 21,
        'A' => 1, 'B' => 0, 'C' => 5, 'D' => 7, 'E' => 9, 'F' => 13, 'G' => 15, 'H' => 17, 'I' => 19, 'J' => 21,
        'K' => 2, 'L' => 4, 'M' => 18, 'N' => 20, 'O' => 11, 'P' => 3, 'Q' => 6, 'R' => 8, 'S' => 12, 'T' => 14,
        'U' => 16, 'V' => 10, 'W' => 22, 'X' => 25, 'Y' => 24, 'Z' => 23,
    ];

    /**
     * @return array{cin: string, abi: string, cab: string, account: string}|null null when the value is not an Italian
     *                                                                            IBAN of 27 characters
     */
    public static function split(string $iban): ?array
    {
        $iban = strtoupper((string) preg_replace('/\s+/', '', $iban));

        if (preg_match('/^IT\d{2}([A-Z])(\d{5})(\d{5})([A-Z0-9]{12})$/', $iban, $matches) !== 1) {
            return null;
        }

        return ['cin' => $matches[1], 'abi' => $matches[2], 'cab' => $matches[3], 'account' => $matches[4]];
    }

    /**
     * Whether the CIN of the IBAN is the one computed from ABI, CAB and account number.
     */
    public static function hasValidCin(string $iban): bool
    {
        $parts = self::split($iban);

        return $parts !== null && self::cin($parts['abi'], $parts['cab'], $parts['account']) === $parts['cin'];
    }

    public static function cin(string $abi, string $cab, string $account): string
    {
        $sum = 0;

        foreach (str_split($abi.$cab.$account) as $position => $character) {
            $sum += $position % 2 === 0
                ? self::ODD[$character]
                : (ctype_digit($character) ? (int) $character : ord($character) - ord('A'));
        }

        return chr(ord('A') + $sum % 26);
    }
}
