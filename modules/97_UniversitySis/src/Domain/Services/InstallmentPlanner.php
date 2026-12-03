<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Carbon\CarbonImmutable;

/**
 * Splits an amount in cents into installments (the remainder goes to the first one, so the parts always add up) and spaces the due dates.
 */
final class InstallmentPlanner
{
    /**
     * @return list<int>
     */
    public function split(int $cents, int $count): array
    {
        $count = max(1, $count);
        $base = intdiv($cents, $count);
        $parts = array_fill(0, $count, $base);
        $parts[0] += $cents - $base * $count;

        return $parts;
    }

    /**
     * @return list<CarbonImmutable>
     */
    public function dueDates(CarbonImmutable $first, int $count, int $intervalMonths): array
    {
        $dates = [];

        for ($i = 0; $i < max(1, $count); $i++) {
            $dates[] = $first->addMonthsNoOverflow($i * max(1, $intervalMonths));
        }

        return $dates;
    }

    /**
     * First due date of an academic year "YYYY/YYYY" for a "MM-DD" setting: the month belongs to the starting year from September, to the next one before.
     */
    public function firstDue(string $academicYear, string $monthDay): CarbonImmutable
    {
        [$startYear] = array_map('intval', explode('/', $academicYear.'/0'));
        $month = (int) substr($monthDay, 0, 2);

        return CarbonImmutable::createFromFormat('Y-m-d', sprintf('%d-%s', $month >= 8 ? $startYear : $startYear + 1, $monthDay))->startOfDay();
    }
}
