<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Enums;

/**
 * Tax regime applied to the vehicle: the strategy of the country calculates the fringe benefit and the deductibility.
 */
enum FiscalJurisdiction: string
{
    case Italy = 'IT';
    case Switzerland = 'CH';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
