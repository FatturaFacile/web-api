<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Contracts;

use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketPeriod;

/**
 * Factory calendars (Mod 061 working calendars with the Swiss cantonal holidays and the Italian national and patron saint
 * days of Mod 074).
 */
interface WorkingCalendarPort
{
    /**
     * Working days per bucket index. Without a calendar id the tenant's default calendar applies, and without any calendar
     * Monday to Friday count.
     *
     * @param  list<BucketPeriod>  $periods
     * @return array<int, int>
     */
    public function workingDays(string $tenantId, ?string $calendarId, array $periods): array;
}
