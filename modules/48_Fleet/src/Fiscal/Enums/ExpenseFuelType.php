<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Enums;

/**
 * Energy bought with a fuel card or a charging card; the ESG module books diesel and petrol as Scope 1 and electricity as Scope 2.
 */
enum ExpenseFuelType: string
{
    case Diesel = 'diesel';
    case Petrol = 'petrol';
    case Electricity = 'electricity_kwh';
    case Lpg = 'lpg';
    case Cng = 'cng';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
