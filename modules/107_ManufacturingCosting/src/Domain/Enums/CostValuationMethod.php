<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Enums;

/**
 * How the finished goods of an order are valued at settlement.
 */
enum CostValuationMethod: string
{
    case ActualCost = 'actual_cost';
    case StandardCost = 'standard_cost';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
