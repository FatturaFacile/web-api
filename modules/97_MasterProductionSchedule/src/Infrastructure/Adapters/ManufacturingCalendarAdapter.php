<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Adapters;

use Carbon\CarbonImmutable;
use Modules\Manufacturing\Enums\CalendarDayType;
use Modules\Manufacturing\Models\MfgWorkingCalendar;
use Modules\Manufacturing\Services\ProductionEngineering\WorkingCalendarResolver;
use Modules\MasterProductionSchedule\Domain\Contracts\WorkingCalendarPort;
use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketPeriod;

/**
 * Working days from the factory calendars of the manufacturing module: weekly shifts minus planned shutdowns and the public
 * holidays of the calendar's country and region (Swiss cantons, Italian national and patron saint days). A calendar without
 * shifts counts Monday to Friday minus the holidays; no calendar at all counts Monday to Friday.
 */
final class ManufacturingCalendarAdapter implements WorkingCalendarPort
{
    public function __construct(private readonly WorkingCalendarResolver $resolver) {}

    public function workingDays(string $tenantId, ?string $calendarId, array $periods): array
    {
        $days = [];
        foreach ($this->workingDates($tenantId, $calendarId, $periods) as $index => $dates) {
            $days[$index] = count($dates);
        }

        return $days;
    }

    /**
     * The working dates (Y-m-d) of each bucket index.
     *
     * @param  list<BucketPeriod>  $periods
     * @return array<int, list<string>>
     */
    public function workingDates(string $tenantId, ?string $calendarId, array $periods): array
    {
        $calendar = $this->calendar($tenantId, $calendarId);
        $result = [];

        foreach ($periods as $period) {
            $dates = [];
            for ($day = $period->start; $day <= $period->end; $day = $day->addDay()) {
                if ($this->isWorking($calendar, $day)) {
                    $dates[] = $day->toDateString();
                }
            }
            $result[$period->index] = $dates;
        }

        return $result;
    }

    private function calendar(string $tenantId, ?string $calendarId): ?MfgWorkingCalendar
    {
        $query = MfgWorkingCalendar::query()->where('tenant_id', $tenantId);

        return $calendarId !== null
            ? (clone $query)->whereKey($calendarId)->first()
            : (clone $query)->orderByDesc('is_default')->orderBy('code')->first();
    }

    private function isWorking(?MfgWorkingCalendar $calendar, CarbonImmutable $day): bool
    {
        if (! $calendar instanceof MfgWorkingCalendar) {
            return ! $day->isWeekend();
        }

        $resolved = $this->resolver->resolveDay($calendar, $day);
        if ($resolved['day_type'] !== CalendarDayType::WorkingShift) {
            return false;
        }

        return $calendar->shifts->isEmpty() ? ! $day->isWeekend() : $resolved['available_minutes'] > 0;
    }
}
