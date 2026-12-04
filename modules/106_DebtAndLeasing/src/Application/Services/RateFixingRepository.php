<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use DateTimeInterface;
use Modules\DebtAndLeasing\Domain\Enums\ReferenceBenchmark;
use Modules\DebtAndLeasing\Models\ReferenceInterestRate;

/**
 * Reads the benchmark fixings of the active company (rows without a tenant are shared reference data).
 */
final class RateFixingRepository
{
    /**
     * Fixings of a benchmark up to a date, as 'Y-m-d' => percent.
     *
     * @return array<string, string>
     */
    public function fixings(ReferenceBenchmark $benchmark, DateTimeInterface $until, string $category = ''): array
    {
        $map = [];
        $rows = ReferenceInterestRate::query()
            ->where('benchmark', $benchmark->value)
            ->where('category', $category)
            ->whereDate('fixing_date', '<=', $until->format('Y-m-d'))
            ->orderBy('fixing_date')
            ->get(['fixing_date', 'rate_percent']);
        foreach ($rows as $row) {
            $map[$row->fixing_date->toDateString()] = (string) $row->rate_percent;
        }

        return $map;
    }

    /**
     * Latest fixing on or before a date.
     */
    public function latest(ReferenceBenchmark $benchmark, DateTimeInterface $on, string $category = ''): ?string
    {
        $row = ReferenceInterestRate::query()
            ->where('benchmark', $benchmark->value)
            ->where('category', $category)
            ->whereDate('fixing_date', '<=', $on->format('Y-m-d'))
            ->orderByDesc('fixing_date')
            ->first(['rate_percent']);

        return $row === null ? null : (string) $row->rate_percent;
    }
}
