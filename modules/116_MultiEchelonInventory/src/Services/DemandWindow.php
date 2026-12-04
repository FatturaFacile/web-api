<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use Carbon\CarbonImmutable;
use Modules\MultiEchelonInventory\Domain\Services\DemandStatistics;
use Modules\MultiEchelonInventory\Domain\ValueObjects\DemandProfile;

/**
 * Turns the sparse daily outbound totals of one item (in one warehouse, or merged over the company) into the statistics of a window of whole days:
 * the daily profile (mean and deviation per day, the input of the safety stock), the monthly profile (the series the XYZ coefficient of variation
 * and the intermittence are measured on), the totals the ABC metric is built from and the non-zero days Croston's method needs.
 */
final class DemandWindow
{
    /**
     * @param  array<string, array{qty: float, value: float, picks: int}>  $days  'Y-m-d' => totals, only the days with demand
     * @return array{qty: float, value: float, picks: int, daily: DemandProfile, monthly: DemandProfile, days: array<string, float>, period_days: int, from: CarbonImmutable, to: CarbonImmutable}
     */
    public static function analyze(array $days, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $fromKey = $from->toDateString();
        $toKey = $to->toDateString();
        $periodDays = max(1, (int) $from->startOfDay()->diffInDays($to->startOfDay()) + 1);

        $monthly = [];
        for ($cursor = $from->startOfMonth(); $cursor->lte($to); $cursor = $cursor->addMonthNoOverflow()) {
            $monthly[$cursor->format('Y-m')] = 0.0;
        }

        $nonZero = [];
        $qty = 0.0;
        $value = 0.0;
        $picks = 0;
        foreach ($days as $date => $cell) {
            $key = (string) $date;
            if ($key < $fromKey || $key > $toKey || $cell['qty'] <= 0.0) {
                continue;
            }

            $nonZero[$key] = $cell['qty'];
            $monthly[substr($key, 0, 7)] = ($monthly[substr($key, 0, 7)] ?? 0.0) + $cell['qty'];
            $qty += $cell['qty'];
            $value += $cell['value'];
            $picks += $cell['picks'];
        }

        return [
            'qty' => $qty,
            'value' => $value,
            'picks' => $picks,
            'daily' => DemandStatistics::profileFromSparse(array_values($nonZero), $periodDays),
            'monthly' => DemandStatistics::profile(array_values($monthly)),
            'days' => $nonZero,
            'period_days' => $periodDays,
            'from' => $from->startOfDay(),
            'to' => $to->startOfDay(),
        ];
    }

    /**
     * The dense daily series of a window (zeros included), oldest first.
     *
     * @param  array<string, float>  $nonZeroDays
     * @return list<float>
     */
    public static function dailySeries(array $nonZeroDays, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $series = [];
        for ($cursor = $from->startOfDay(); $cursor->lte($to); $cursor = $cursor->addDay()) {
            $series[] = $nonZeroDays[$cursor->toDateString()] ?? 0.0;
        }

        return $series;
    }

    /**
     * Adds the days of several warehouses into one series.
     *
     * @param  list<array<string, array{qty: float, value: float, picks: int}>>  $perWarehouse
     * @return array<string, array{qty: float, value: float, picks: int}>
     */
    public static function merge(array $perWarehouse): array
    {
        $merged = [];
        foreach ($perWarehouse as $days) {
            foreach ($days as $date => $cell) {
                $slot = $merged[$date] ?? ['qty' => 0.0, 'value' => 0.0, 'picks' => 0];
                $merged[$date] = ['qty' => $slot['qty'] + $cell['qty'], 'value' => $slot['value'] + $cell['value'], 'picks' => $slot['picks'] + $cell['picks']];
            }
        }

        return $merged;
    }

    /**
     * Demand per calendar month and how often each calendar month occurs, over the whole days of a window starting at its first demand (the months
     * before the first sale are not zero demand, they are unknown).
     *
     * @param  array<string, array{qty: float, value: float, picks: int}>  $days
     * @return array{totals: array<int, float>, occurrences: array<int, int>, months: int}
     */
    public static function calendarMonths(array $days, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $totals = array_fill(1, 12, 0.0);
        $occurrences = array_fill(1, 12, 0);
        $first = null;
        foreach ($days as $date => $cell) {
            if ($cell['qty'] > 0.0 && (string) $date >= $from->toDateString() && (string) $date <= $to->toDateString() && ($first === null || (string) $date < $first)) {
                $first = (string) $date;
            }
        }

        if ($first === null) {
            return ['totals' => $totals, 'occurrences' => $occurrences, 'months' => 0];
        }

        $start = CarbonImmutable::parse($first)->startOfMonth();
        $count = 0;
        for ($cursor = $start; $cursor->lte($to); $cursor = $cursor->addMonthNoOverflow()) {
            $occurrences[(int) $cursor->format('n')]++;
            $count++;
        }

        foreach ($days as $date => $cell) {
            if ($cell['qty'] > 0.0 && (string) $date >= $start->toDateString() && (string) $date <= $to->toDateString()) {
                $totals[(int) substr((string) $date, 5, 2)] += $cell['qty'];
            }
        }

        return ['totals' => $totals, 'occurrences' => $occurrences, 'months' => $count];
    }
}
