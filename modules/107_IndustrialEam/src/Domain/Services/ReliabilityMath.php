<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Services;

/**
 * Reliability arithmetic of an asset, over its breakdowns:
 *  MTBF = (total operating time - total breakdown downtime) / number of breakdowns,
 *  MTTR = total repair time / number of breakdowns,
 *  availability % = MTBF / (MTBF + MTTR) * 100 (the availability component of OEE),
 *  annual maintenance cost against the replacement value % = (parts + internal labor + external vendors over twelve months) / replacement value * 100.
 * An asset without breakdowns has an MTBF equal to its operating time, no repair time and a full availability.
 */
final class ReliabilityMath
{
    /**
     * @return array{mtbf_hours: float, mttr_minutes: float, availability_percentage: float}
     */
    public function metrics(float $operatingHours, int $breakdownCount, float $downtimeMinutes): array
    {
        $operatingHours = max(0.0, $operatingHours);
        $downtimeMinutes = max(0.0, $downtimeMinutes);

        if ($breakdownCount <= 0) {
            return ['mtbf_hours' => round($operatingHours, 2), 'mttr_minutes' => 0.0, 'availability_percentage' => 100.0];
        }

        $uptime = max(0.0, $operatingHours - $downtimeMinutes / 60);
        $mtbf = $uptime / $breakdownCount;
        $mttrHours = ($downtimeMinutes / $breakdownCount) / 60;
        $availability = $mtbf + $mttrHours > 0.0 ? $mtbf / ($mtbf + $mttrHours) * 100 : 0.0;

        return [
            'mtbf_hours' => round($mtbf, 2),
            'mttr_minutes' => round($downtimeMinutes / $breakdownCount, 2),
            'availability_percentage' => round($availability, 3),
        ];
    }

    /** Null when the replacement value is unknown (zero). */
    public function costRatio(float $annualCost, float $replacementValue): ?float
    {
        if ($replacementValue <= 0.0) {
            return null;
        }

        return round(max(0.0, $annualCost) / $replacementValue * 100, 3);
    }

    /**
     * Downtime in whole minutes between the stop and the restart of a machine (at least one minute for a stop that has been restarted).
     */
    public function downtimeMinutes(\DateTimeInterface $stoppedAt, \DateTimeInterface $restartedAt): int
    {
        $seconds = $restartedAt->getTimestamp() - $stoppedAt->getTimestamp();

        return $seconds <= 0 ? 0 : max(1, (int) ceil($seconds / 60));
    }
}
