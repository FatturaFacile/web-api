<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Services;

/**
 * Overall Equipment Effectiveness over a period: Availability = run / planned production time, Performance = ideal cycle time * produced parts /
 * run time (capped at 100), Quality = good / produced, Total = A * P * Q / 10 000. Percentages are rounded to two decimals.
 */
final class OeeCalculator
{
    /**
     * @return array{availability_pct: float, performance_pct: float, quality_pct: float, total_oee_pct: float}
     */
    public static function compute(int $plannedSeconds, int $runSeconds, int $goodParts, int $scrapParts, float $nominalCycleSeconds): array
    {
        $runSeconds = max(0, min($runSeconds, $plannedSeconds));
        $produced = max(0, $goodParts) + max(0, $scrapParts);

        $availability = $plannedSeconds > 0 ? $runSeconds / $plannedSeconds * 100 : 0.0;
        $performance = $runSeconds > 0 && $nominalCycleSeconds > 0 ? min(100.0, $nominalCycleSeconds * $produced / $runSeconds * 100) : 0.0;
        $quality = $produced > 0 ? max(0, $goodParts) / $produced * 100 : 0.0;
        $total = $availability * $performance * $quality / 10000;

        return [
            'availability_pct' => round($availability, 2),
            'performance_pct' => round($performance, 2),
            'quality_pct' => round($quality, 2),
            'total_oee_pct' => round($total, 2),
        ];
    }

    /** Specific energy: kWh per good unit (0 while nothing good was produced). */
    public static function kwhPerUnit(float $kwh, int $goodParts): float
    {
        return $goodParts > 0 ? round($kwh / $goodParts, 6) : 0.0;
    }

    public static function energyCost(float $kwh, float $ratePerKwh): float
    {
        return round($kwh * $ratePerKwh, 4);
    }
}
