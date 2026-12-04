<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\ValueObjects;

/** Conversions between decimal amounts (strings in the database and API) and integer cents used by every calculation. */
final class Cents
{
    public static function from(string|int|float|null $amount): int
    {
        return (int) round(((float) ($amount ?? 0)) * 100);
    }

    public static function format(int $cents): string
    {
        return number_format($cents / 100, 2, '.', '');
    }
}
