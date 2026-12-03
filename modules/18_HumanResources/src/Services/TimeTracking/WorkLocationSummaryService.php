<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\TimeTracking;

use Modules\HumanResources\Enums\WorkLocation;
use Modules\HumanResources\Models\TimeClockEvent;
use Modules\HumanResources\Models\TimeDailyRecord;

/**
 * Counts the worked days of an employee by work location for a period, for the working time report. A day counts once:
 * with the location of its daily record when set, otherwise the location of the first clock event of the local day
 * that carries one; a day with records but no location is "unspecified". Remote work days are the home based ones
 * (remote and smart working).
 */
final class WorkLocationSummaryService
{
    /**
     * @return array<string, int>
     */
    public function daysByLocation(string $employeeId, string $from, string $to): array
    {
        $days = [];

        $records = TimeDailyRecord::query()->where('user_id', $employeeId)->whereDate('work_date', '>=', $from)->whereDate('work_date', '<=', $to)->get();

        foreach ($records as $record) {
            $days[substr((string) $record->work_date, 0, 10)] = $record->work_location?->value;
        }

        $events = TimeClockEvent::query()->where('user_id', $employeeId)->betweenLocalDays($from, $to)->orderBy('occurred_at')->orderBy('created_at')->get();

        foreach ($events as $event) {
            $day = SwissWorkingTimeRules::toLocal($event->occurred_at)->format('Y-m-d');

            if (! array_key_exists($day, $days) || $days[$day] === null) {
                $days[$day] = $event->work_location->value ?? ($days[$day] ?? null);
            }
        }

        $counts = array_fill_keys(WorkLocation::values(), 0) + ['unspecified' => 0];

        foreach ($days as $location) {
            $counts[$location ?? 'unspecified']++;
        }

        return $counts + [
            'remote_work_days' => $counts[WorkLocation::Remote->value] + $counts[WorkLocation::SmartWorking->value],
            'total_days' => count($days),
        ];
    }
}
