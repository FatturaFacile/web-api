<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Enums;

/**
 * Kind of vehicle expense recorded in the expense and fuel log.
 */
enum ExpenseCategory: string
{
    case FuelOrEvCharging = 'fuel_or_ev_charging';
    case HighwayToll = 'highway_toll';
    case Maintenance = 'maintenance';
    case LeaseInstallment = 'lease_installment';
    case Insurance = 'insurance';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
