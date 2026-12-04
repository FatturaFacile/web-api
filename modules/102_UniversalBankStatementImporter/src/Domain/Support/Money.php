<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Support;

/**
 * Decimal string arithmetic of the import engine (bcmath, four decimals for amounts, eight for exchange rates).
 */
final class Money
{
    public const int SCALE = 4;

    public const int RATE_SCALE = 8;

    public static function amount(string $value): string
    {
        return bcadd($value, '0', self::SCALE);
    }

    public static function rate(string $value): string
    {
        return bcadd($value, '0', self::RATE_SCALE);
    }

    public static function add(string $a, string $b): string
    {
        return bcadd($a, $b, self::SCALE);
    }

    public static function sub(string $a, string $b): string
    {
        return bcsub($a, $b, self::SCALE);
    }

    public static function abs(string $value): string
    {
        return str_starts_with($value, '-') ? self::amount(substr($value, 1)) : self::amount($value);
    }

    public static function negate(string $value): string
    {
        return bcmul($value, '-1', self::SCALE);
    }

    public static function isZero(string $value): bool
    {
        return bccomp($value, '0', self::SCALE) === 0;
    }

    public static function compare(string $a, string $b): int
    {
        return bccomp($a, $b, self::SCALE);
    }

    /**
     * Number of decimals of a currency's minor unit (BAI2 amounts carry no decimal point).
     */
    public static function minorUnits(string $currency): int
    {
        return match (strtoupper($currency)) {
            'JPY', 'KRW', 'VND', 'CLP', 'ISK', 'UGX', 'XAF', 'XOF', 'PYG', 'RWF' => 0,
            'BHD', 'KWD', 'OMR', 'JOD', 'TND', 'IQD', 'LYD' => 3,
            default => 2,
        };
    }
}
