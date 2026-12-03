<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

use Carbon\CarbonImmutable;

/**
 * Computes the longest consecutive rest interval within a 7-day (168h) window ending at the current shift end,
 * used to verify Italian D.Lgs. 66/2003 Art. 9 (24h weekly + 11h daily = 35 consecutive hours = 2,100 minutes).
 */
final class WeeklyRestCalculator
{
    public const int WINDOW_DAYS = 7;

    /**
     * @param  list<array{start: CarbonImmutable, end: CarbonImmutable}>  $shifts  Chronological shift intervals within the 7-day window.
     */
    public function maxConsecutiveRestMinutes(array $shifts, CarbonImmutable $windowEnd): ?int
    {
        if ($shifts === []) {
            return null;
        }

        usort($shifts, static fn (array $a, array $b): int => $a['start']->getTimestamp() <=> $b['start']->getTimestamp());

        $windowStart = $windowEnd->subDays(self::WINDOW_DAYS);
        $cursor = $windowStart;
        $maxGapMinutes = 0;

        foreach ($shifts as $shift) {
            $start = $shift['start']->lessThan($windowStart) ? $windowStart : $shift['start'];
            $end = $shift['end']->greaterThan($windowEnd) ? $windowEnd : $shift['end'];

            if ($end->lessThanOrEqualTo($windowStart) || $start->greaterThanOrEqualTo($windowEnd)) {
                continue;
            }

            if ($start->greaterThan($cursor)) {
                $gap = intdiv($start->getTimestamp() - $cursor->getTimestamp(), 60);
                if ($gap > $maxGapMinutes) {
                    $maxGapMinutes = $gap;
                }
            }

            if ($end->greaterThan($cursor)) {
                $cursor = $end;
            }
        }

        if ($windowEnd->greaterThan($cursor)) {
            $trailingGap = intdiv($windowEnd->getTimestamp() - $cursor->getTimestamp(), 60);
            if ($trailingGap > $maxGapMinutes) {
                $maxGapMinutes = $trailingGap;
            }
        }

        return $maxGapMinutes;
    }
}
