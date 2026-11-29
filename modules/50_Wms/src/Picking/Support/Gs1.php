<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Support;

use InvalidArgumentException;

/**
 * GS1 helpers of the shipping labels: the mod-10 check digit and the SSCC-18 serial shipping container code
 * (extension digit, company prefix, serial reference, check digit).
 */
final class Gs1
{
    public static function checkDigit(string $digits): int
    {
        if ($digits === '' || ! ctype_digit($digits)) {
            throw new InvalidArgumentException('The check digit is computed from digits only.');
        }

        $sum = 0;
        $weight = 3;

        for ($index = strlen($digits) - 1; $index >= 0; $index--) {
            $sum += (int) $digits[$index] * $weight;
            $weight = $weight === 3 ? 1 : 3;
        }

        return (10 - $sum % 10) % 10;
    }

    /**
     * An SSCC-18: extension digit 0, the company prefix (digits, 7 to 9 of them) and a serial reference that fills the
     * remaining positions, then the check digit.
     */
    public static function sscc(string $companyPrefix, int $serial, int $extension = 0): string
    {
        if (! ctype_digit($companyPrefix) || strlen($companyPrefix) < 7 || strlen($companyPrefix) > 9) {
            throw new InvalidArgumentException('The GS1 company prefix must be 7 to 9 digits.');
        }

        $serialLength = 16 - strlen($companyPrefix);

        if ($serial < 0 || strlen((string) $serial) > $serialLength) {
            throw new InvalidArgumentException('The serial reference does not fit the SSCC.');
        }

        $body = $extension.$companyPrefix.str_pad((string) $serial, $serialLength, '0', STR_PAD_LEFT);

        return $body.self::checkDigit($body);
    }

    public static function isValidSscc(string $sscc): bool
    {
        return strlen($sscc) === 18 && ctype_digit($sscc) && self::checkDigit(substr($sscc, 0, 17)) === (int) $sscc[17];
    }
}
