<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Services;

/**
 * Integer cents arithmetic helpers: the statements are built in cents so that Assets = Liabilities + Equity holds to the cent.
 */
final class Money
{
    public static function cents(float|int|string|null $amount): int
    {
        return (int) round(((float) $amount) * 100.0);
    }

    public static function decimal(int $cents): float
    {
        return round($cents / 100.0, 2);
    }

    /** Rounds a float number of cents to whole cents, half away from zero. */
    public static function round(float $cents): int
    {
        return (int) round($cents);
    }
}
