<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Enums;

use Carbon\CarbonImmutable;

/**
 * How often the scheduler generates a run for an agreement. MANUAL agreements are only billed on demand.
 */
enum Frequency: string
{
    case Manual = 'MANUAL';
    case Weekly = 'WEEKLY';
    case Monthly = 'MONTHLY';
    case Quarterly = 'QUARTERLY';

    /**
     * The day of the next automatic run after a run on $from, null for manual agreements.
     */
    public function nextRunAfter(CarbonImmutable $from): ?CarbonImmutable
    {
        return match ($this) {
            self::Manual => null,
            self::Weekly => $from->addWeek(),
            self::Monthly => $from->addMonthNoOverflow(),
            self::Quarterly => $from->addMonthsNoOverflow(3),
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $frequency): string => $frequency->value, self::cases());
    }
}
