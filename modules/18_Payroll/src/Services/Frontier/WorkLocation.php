<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

/**
 * Where a cross-border employee worked on a day. The codes are what the API reports and the UI translates.
 */
enum WorkLocation: string
{
    case SwissOffice = 'swiss_office';
    case ItalyRemote = 'italy_remote';
    case BusinessTravelCh = 'business_travel_ch';
    case BusinessTravelOther = 'business_travel_other';
    case LeaveHoliday = 'leave_holiday';

    /**
     * Days worked on Swiss soil: the basis of the cantonal financial compensation.
     */
    public function isSwissWork(): bool
    {
        return $this === self::SwissOffice || $this === self::BusinessTravelCh;
    }

    /**
     * A day that counts as effective working time (the denominator of the teleworking ratio).
     */
    public function isEffectiveWork(): bool
    {
        return $this !== self::LeaveHoliday;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
