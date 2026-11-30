<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Carbon\CarbonInterface;
use Modules\ServiceManagement\Models\BusinessHoursCalendar;
use Modules\ServiceManagement\Services\Helpdesk\BusinessHoursClock;
use Modules\SoftwareMspOperations\Domain\Contracts\ElapsedMeter;

/**
 * Measures SLA time in the business hours of a helpdesk calendar (working hours and public holidays of the calendar country and region).
 */
final class BusinessHoursMeter implements ElapsedMeter
{
    public function __construct(private readonly BusinessHoursClock $clock, private readonly ?BusinessHoursCalendar $calendar) {}

    public function minutesBetween(CarbonInterface $from, CarbonInterface $to): int
    {
        if ($to->lessThanOrEqualTo($from)) {
            return 0;
        }

        return $this->clock->businessMinutesBetween($from, $to, $this->calendar);
    }
}
