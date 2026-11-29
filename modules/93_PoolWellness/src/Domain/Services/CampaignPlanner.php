<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Services;

use DateTimeImmutable;

/**
 * Dates of the campaigns. A one-off campaign (spring opening, autumn winterizing) fills the working days of the window in order, a crew serving at
 * most N installations a day, with the installations of a zone kept next to each other. A weekly route repeats every week (or every second week) on
 * the weekday of the zone, so that a crew drives through one geographic zone per day.
 */
final class CampaignPlanner
{
    /**
     * @param  list<array{id: string, zone: string}>  $installations  already ordered by zone, postal code and name
     * @param  list<int>  $workingDays  ISO weekdays (1 = Monday)
     * @return array{scheduled: list<array{id: string, date: string}>, overflow: list<string>}
     */
    public function spread(array $installations, DateTimeImmutable $from, DateTimeImmutable $to, int $perDay, array $workingDays): array
    {
        $scheduled = [];
        $overflow = [];
        $day = $from;
        $used = 0;

        foreach ($installations as $installation) {
            while ($day <= $to && (! in_array((int) $day->format('N'), $workingDays, true) || $used >= $perDay)) {
                $day = $day->modify('+1 day');
                $used = 0;
            }

            if ($day > $to) {
                $overflow[] = $installation['id'];

                continue;
            }

            $scheduled[] = ['id' => $installation['id'], 'date' => $day->format('Y-m-d')];
            $used++;
        }

        return ['scheduled' => $scheduled, 'overflow' => $overflow];
    }

    /**
     * Weekday (ISO) of a zone in the weekly rounds: the zones, sorted, take the working days in turn.
     *
     * @param  list<string>  $zones
     * @param  list<int>  $workingDays
     */
    public function weekdayOfZone(string $zone, array $zones, array $workingDays): int
    {
        $sorted = array_values(array_unique($zones));
        sort($sorted);
        $index = array_search($zone, $sorted, true);

        return $workingDays[(int) $index % max(1, count($workingDays))];
    }

    /**
     * Dates of the weekly (every week) or biweekly (every second week) visits of a contract inside the window, at most $limit of them.
     *
     * @return list<string>
     */
    public function recurringDates(DateTimeImmutable $from, DateTimeImmutable $to, bool $biweekly, int $isoWeekday, int $limit): array
    {
        $dates = [];
        $monday = $this->weekStart($from);
        $step = $biweekly ? 14 : 7;

        for ($week = $monday; $week <= $to && count($dates) < $limit; $week = $week->modify("+{$step} days")) {
            $date = $week->modify('+'.($isoWeekday - 1).' days');

            if ($date >= $from && $date <= $to) {
                $dates[] = $date->format('Y-m-d');
            }
        }

        return $dates;
    }

    public function weekStart(DateTimeImmutable $date): DateTimeImmutable
    {
        return $date->modify('-'.((int) $date->format('N') - 1).' days')->setTime(0, 0);
    }
}
