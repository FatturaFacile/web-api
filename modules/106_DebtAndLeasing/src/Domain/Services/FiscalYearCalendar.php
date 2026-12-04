<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Services;

use DateTimeImmutable;

/**
 * Fiscal years identified by the calendar year in which they end (the year ends on the last day of `$endMonth`).
 */
final readonly class FiscalYearCalendar
{
    public function __construct(private int $endMonth = 12) {}

    public function yearOf(DateTimeImmutable $date): int
    {
        $year = (int) $date->format('Y');

        return (int) $date->format('n') <= $this->endMonth ? $year : $year + 1;
    }

    public function start(int $fiscalYear): DateTimeImmutable
    {
        $previousEnd = $this->end($fiscalYear - 1);

        return $previousEnd->modify('+1 day');
    }

    public function end(int $fiscalYear): DateTimeImmutable
    {
        return (new DateTimeImmutable(sprintf('%04d-%02d-01', $fiscalYear, $this->endMonth)))->modify('last day of this month')->setTime(0, 0);
    }

    /**
     * Inclusive days of [from, to] falling in the fiscal year.
     */
    public function overlapDays(int $fiscalYear, DateTimeImmutable $from, DateTimeImmutable $to): int
    {
        $start = max($from, $this->start($fiscalYear));
        $end = min($to, $this->end($fiscalYear));
        if ($end < $start) {
            return 0;
        }

        return (int) $start->diff($end)->days + 1;
    }

    /**
     * @return list<int> every fiscal year touched by [from, to]
     */
    public function yearsBetween(DateTimeImmutable $from, DateTimeImmutable $to): array
    {
        $years = [];
        for ($year = $this->yearOf($from); $year <= $this->yearOf($to); $year++) {
            $years[] = $year;
        }

        return $years;
    }
}
