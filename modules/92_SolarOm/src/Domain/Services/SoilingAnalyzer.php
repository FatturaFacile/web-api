<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Services;

/**
 * Soiling loss and the economic washing trigger.
 *
 * The clean-panel baseline is the mean of the three best temperature corrected performance ratios of the window (a comparable
 * irradiance, dry spell). Every day below the baseline loses (baseline - PR) / 100 * P_nom * H_poa kWh. When the cumulative
 * loss in money reaches the cost of washing the plant, washing pays for itself and a campaign is proposed.
 */
final class SoilingAnalyzer
{
    /**
     * @param  list<array{date: string, pr_corr: float, h_poa: float}>  $series  comparable days, oldest first
     * @return array{baseline_pr: float|null, current_pr: float|null, slope_pr_per_day: float|null, soiling_index_percent: float, cumulative_loss_kwh: float, cumulative_loss_cost: float, daily_loss_cost: float, washing_cost: float, break_even: bool, days_to_break_even: int|null}
     */
    public function analyse(array $series, float $nominalKwp, float $tariff, float $washingCost): array
    {
        $empty = ['baseline_pr' => null, 'current_pr' => null, 'slope_pr_per_day' => null, 'soiling_index_percent' => 0.0, 'cumulative_loss_kwh' => 0.0, 'cumulative_loss_cost' => 0.0, 'daily_loss_cost' => 0.0, 'washing_cost' => round($washingCost, 2), 'break_even' => false, 'days_to_break_even' => null];

        if (count($series) < 3) {
            return $empty;
        }

        $values = array_column($series, 'pr_corr');
        rsort($values);
        $baseline = array_sum(array_slice($values, 0, 3)) / 3.0;
        $cumulativeKwh = 0.0;
        $lossByDay = [];

        foreach ($series as $day) {
            $loss = max(0.0, $baseline - $day['pr_corr']) / 100.0 * $nominalKwp * $day['h_poa'];
            $cumulativeKwh += $loss;
            $lossByDay[] = $loss * $tariff;
        }

        $recent = array_slice($lossByDay, -3);
        $dailyCost = array_sum($recent) / count($recent);
        $cumulativeCost = $cumulativeKwh * $tariff;
        $current = (float) $series[array_key_last($series)]['pr_corr'];
        $breakEven = $washingCost > 0.0 && $cumulativeCost >= $washingCost;
        $daysToBreakEven = null;

        if (! $breakEven && $dailyCost > 0.0 && $washingCost > 0.0) {
            $daysToBreakEven = (int) ceil(($washingCost - $cumulativeCost) / $dailyCost);
        } elseif ($breakEven) {
            $daysToBreakEven = 0;
        }

        return [
            'baseline_pr' => round($baseline, 3),
            'current_pr' => round($current, 3),
            'slope_pr_per_day' => round($this->slope(array_column($series, 'pr_corr')), 5),
            'soiling_index_percent' => $baseline > 0.0 ? round(max(0.0, ($baseline - $current) / $baseline * 100.0), 3) : 0.0,
            'cumulative_loss_kwh' => round($cumulativeKwh, 3),
            'cumulative_loss_cost' => round($cumulativeCost, 2),
            'daily_loss_cost' => round($dailyCost, 2),
            'washing_cost' => round($washingCost, 2),
            'break_even' => $breakEven,
            'days_to_break_even' => $daysToBreakEven,
        ];
    }

    /**
     * Least squares slope of the performance ratio per day (negative while the panels get dirtier).
     *
     * @param  list<float>  $values
     */
    public function slope(array $values): float
    {
        $count = count($values);

        if ($count < 2) {
            return 0.0;
        }

        $meanX = ($count - 1) / 2.0;
        $meanY = array_sum($values) / $count;
        $numerator = 0.0;
        $denominator = 0.0;

        foreach ($values as $x => $y) {
            $numerator += ($x - $meanX) * ($y - $meanY);
            $denominator += ($x - $meanX) ** 2;
        }

        return $denominator > 0.0 ? $numerator / $denominator : 0.0;
    }
}
