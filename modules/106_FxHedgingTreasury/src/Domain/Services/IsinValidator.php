<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

/**
 * ISIN format (ISO 6166): two letters, nine alphanumeric characters and a check digit (Luhn over the letters expanded to numbers).
 */
final class IsinValidator
{
    public static function isValid(string $isin): bool
    {
        $isin = strtoupper(trim($isin));

        if (preg_match('/^[A-Z]{2}[A-Z0-9]{9}[0-9]$/', $isin) !== 1) {
            return false;
        }

        $digits = '';

        foreach (str_split($isin) as $char) {
            $digits .= ctype_alpha($char) ? (string) (ord($char) - 55) : $char;
        }

        $sum = 0;
        $double = false;

        for ($i = strlen($digits) - 1; $i >= 0; $i--) {
            $value = (int) $digits[$i];

            if ($double) {
                $value *= 2;
                $value = $value > 9 ? $value - 9 : $value;
            }

            $sum += $value;
            $double = ! $double;
        }

        return $sum % 10 === 0;
    }
}
