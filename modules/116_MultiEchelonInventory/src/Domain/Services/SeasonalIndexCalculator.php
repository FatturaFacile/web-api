<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

/**
 * Seasonal demand indices SI_m, m = 1..12. The average demand of each calendar month (total of the month over the years observed) is divided
 * by the mean of the twelve monthly averages and the result is normalized so that the twelve indices add up to 12.0. With less than a full
 * year of history, or no demand at all, every index is 1.0 (no seasonality is assumed). The de-seasonalized demand of a month is its average
 * divided by its index.
 */
final class SeasonalIndexCalculator
{
    public const int MIN_MONTHS_OF_HISTORY = 12;

    /**
     * @param  array<int, float|int>  $monthTotals  demand per calendar month (1..12) summed over the history
     * @param  array<int, int>  $monthOccurrences  how many times each calendar month occurs in the history (1 with exactly one year)
     * @return array{is_default: bool, months: array<int, array{seasonality_index: float, historical_avg_demand: float, de_seasonalized_demand: float}>}
     */
    public static function calculate(array $monthTotals, array $monthOccurrences, int $monthsOfHistory): array
    {
        $averages = [];
        for ($month = 1; $month <= 12; $month++) {
            $occurrences = max(0, (int) ($monthOccurrences[$month] ?? 0));
            $averages[$month] = $occurrences > 0 ? (float) ($monthTotals[$month] ?? 0.0) / $occurrences : 0.0;
        }

        $mean = array_sum($averages) / 12.0;
        $covered = count(array_filter($monthOccurrences, static fn (int $occurrences): bool => $occurrences > 0)) === 12;

        if ($monthsOfHistory < self::MIN_MONTHS_OF_HISTORY || ! $covered || $mean <= 0.0) {
            return ['is_default' => true, 'months' => self::flat($averages)];
        }

        $raw = [];
        foreach ($averages as $month => $average) {
            $raw[$month] = $average / $mean;
        }

        $sum = array_sum($raw);
        $months = [];
        foreach ($raw as $month => $index) {
            $normalized = $sum > 0.0 ? $index * 12.0 / $sum : 1.0;
            $months[$month] = [
                'seasonality_index' => round($normalized, 4),
                'historical_avg_demand' => $averages[$month],
                'de_seasonalized_demand' => $normalized > 0.0 ? $averages[$month] / $normalized : 0.0,
            ];
        }

        return ['is_default' => false, 'months' => $months];
    }

    /**
     * The seasonal factor of the month, 1.0 for a month without an index.
     *
     * @param  array<int, array{seasonality_index: float}>  $months
     */
    public static function factor(array $months, int $month): float
    {
        return (float) ($months[$month]['seasonality_index'] ?? 1.0);
    }

    /**
     * The seasonal factor over a horizon (the lead time): the day-weighted mean of the indices of the months it spans, starting at the given day.
     *
     * @param  array<int, array{seasonality_index: float}>  $months
     */
    public static function horizonFactor(array $months, \DateTimeImmutable $start, float $horizonDays): float
    {
        $days = max(1, (int) ceil($horizonDays));
        $sum = 0.0;
        for ($offset = 0; $offset < $days; $offset++) {
            $sum += self::factor($months, (int) $start->modify("+{$offset} days")->format('n'));
        }

        return $sum / $days;
    }

    /**
     * @param  array<int, float>  $averages
     * @return array<int, array{seasonality_index: float, historical_avg_demand: float, de_seasonalized_demand: float}>
     */
    private static function flat(array $averages): array
    {
        $months = [];
        foreach ($averages as $month => $average) {
            $months[$month] = ['seasonality_index' => 1.0, 'historical_avg_demand' => $average, 'de_seasonalized_demand' => $average];
        }

        return $months;
    }
}
