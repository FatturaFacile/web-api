<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Services;

use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;

/**
 * Exact money arithmetic on integer minor units (cents / Rappen), half-up rounding, no floating point. Amounts travel as decimal strings ("1234.50").
 * A VAT rate is an integer number of thousandths of a percent (7.700 % = 7700). Swiss francs round the VAT to the 0.05 CHF coin.
 */
final class Money
{
    /** Divisor that turns "minor units x thousandths of a percent" into minor units. */
    public const int RATE_DIVISOR = 100_000;

    public static function toMinor(string $amount): int
    {
        if (preg_match('/^(-)?(\d+)(?:\.(\d{1,6}))?$/', trim($amount), $parts) !== 1) {
            throw TaxEngineException::because('invalid_amount', ['value' => $amount]);
        }

        $fraction = str_pad(substr(($parts[3] ?? '').'00', 0, 2), 2, '0');
        $rest = substr($parts[3] ?? '', 2);
        $minor = ((int) $parts[2]) * 100 + (int) $fraction;

        if ($rest !== '' && (int) $rest[0] >= 5) {
            $minor++;
        }

        return $parts[1] === '-' ? -$minor : $minor;
    }

    public static function fromMinor(int $minor): string
    {
        $sign = $minor < 0 ? '-' : '';
        $absolute = abs($minor);

        return sprintf('%s%d.%02d', $sign, intdiv($absolute, 100), $absolute % 100);
    }

    /**
     * Rate in thousandths of a percent from a decimal string ("8.100" = 8100).
     */
    public static function rateMilli(string $rate): int
    {
        if (preg_match('/^(\d+)(?:\.(\d{1,6}))?$/', trim($rate), $parts) !== 1) {
            throw TaxEngineException::because('invalid_rate', ['value' => $rate]);
        }

        return ((int) $parts[1]) * 1000 + (int) str_pad(substr($parts[2] ?? '', 0, 3), 3, '0');
    }

    public static function rateString(int $rateMilli): string
    {
        return sprintf('%d.%03d', intdiv($rateMilli, 1000), $rateMilli % 1000);
    }

    /**
     * Half-up (away from zero) integer division.
     */
    public static function divideHalfUp(int $numerator, int $denominator): int
    {
        if ($denominator === 0) {
            throw TaxEngineException::because('invalid_amount', ['value' => 'division by zero']);
        }

        $sign = ($numerator < 0) !== ($denominator < 0) ? -1 : 1;
        $n = abs($numerator);
        $d = abs($denominator);

        return $sign * intdiv(2 * $n + $d, 2 * $d);
    }

    /**
     * VAT of a net amount (minor units) at a rate in thousandths of a percent, rounded to the cent.
     */
    public static function vatOf(int $netMinor, int $rateMilli): int
    {
        return self::divideHalfUp($netMinor * $rateMilli, self::RATE_DIVISOR);
    }

    /**
     * VAT rounded for the currency: the 0.05 coin for Swiss francs, the cent otherwise.
     */
    public static function roundVat(int $vatMinor, string $currency): int
    {
        return strtoupper($currency) === 'CHF' ? self::divideHalfUp($vatMinor, 5) * 5 : $vatMinor;
    }

    /**
     * Net amount of a gross amount at a rate (the amount is VAT inclusive).
     */
    public static function netOfGross(int $grossMinor, int $rateMilli): int
    {
        return self::divideHalfUp($grossMinor * self::RATE_DIVISOR, self::RATE_DIVISOR + $rateMilli);
    }
}
