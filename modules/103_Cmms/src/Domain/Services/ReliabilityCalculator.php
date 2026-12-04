<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Services;

use DateTimeInterface;
use Modules\Cmms\Domain\ValueObjects\ReliabilityMetrics;

/**
 * MTBF, MTTR and availability from the corrective failures of a period.
 *
 *   MTTR = Σ(restored_at − failed_at) / failures   (the repair time Σ(completed_at − started_at) / failures is reported next to it)
 *   MTBF = (scheduled operating time − downtime) / failures
 *   Availability = MTBF / (MTBF + MTTR) × 100   (100 % when nothing failed)
 *
 * The scheduled operating time of a period is its length times the daily operating hours / 24 (for a group of assets, the sum of their daily hours): the downtime of every failure is clipped to the
 * period so a failure that started before it only counts for the part that falls inside.
 */
final class ReliabilityCalculator
{
    /**
     * @param  list<array{failed_at: DateTimeInterface, restored_at: DateTimeInterface|null, started_at?: DateTimeInterface|null, completed_at?: DateTimeInterface|null}>  $failures
     */
    public function calculate(array $failures, DateTimeInterface $from, DateTimeInterface $to, float $operatingHoursPerDay = 24.0, ?DateTimeInterface $now = null): ReliabilityMetrics
    {
        $now ??= $to;
        $periodEnd = min($to->getTimestamp(), max($from->getTimestamp(), $now->getTimestamp()));
        $periodStart = $from->getTimestamp();
        $count = 0;
        $downtimeSeconds = 0;
        $repairSeconds = 0;
        $repairs = 0;

        foreach ($failures as $failure) {
            $start = $failure['failed_at']->getTimestamp();
            $end = ($failure['restored_at'] ?? null)?->getTimestamp() ?? $periodEnd;

            if ($end < $periodStart || $start > $periodEnd) {
                continue;
            }

            $count++;
            $downtimeSeconds += max(0, min($end, $periodEnd) - max($start, $periodStart));

            $started = ($failure['started_at'] ?? null)?->getTimestamp();
            $completed = ($failure['completed_at'] ?? null)?->getTimestamp();

            if ($started !== null && $completed !== null && $completed >= $started) {
                $repairSeconds += $completed - $started;
                $repairs++;
            }
        }

        $periodHours = max(0.0, ($periodEnd - $periodStart) / 3600);
        $scheduledHours = $periodHours * max(0.0, $operatingHoursPerDay) / 24;
        $downtimeHours = $downtimeSeconds / 3600;
        $operatingHours = max(0.0, $scheduledHours - $downtimeHours);

        if ($count === 0) {
            return new ReliabilityMetrics(0, 0, round($operatingHours, 2), null, null, 100.0, null);
        }

        $mttr = $downtimeHours / $count;
        $mtbf = $operatingHours / $count;
        $availability = $mtbf + $mttr > 0 ? $mtbf / ($mtbf + $mttr) * 100 : 0.0;

        return new ReliabilityMetrics(
            failuresCount: $count,
            downtimeMinutes: (int) round($downtimeSeconds / 60),
            operatingHours: round($operatingHours, 2),
            mttrHours: round($mttr, 2),
            mtbfHours: round($mtbf, 2),
            availabilityPercentage: round($availability, 2),
            activeRepairMttrHours: $repairs > 0 ? round($repairSeconds / 3600 / $repairs, 2) : null,
        );
    }
}
