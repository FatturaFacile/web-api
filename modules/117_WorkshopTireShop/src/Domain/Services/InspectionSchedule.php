<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Services;

use Carbon\CarbonImmutable;

/**
 * Chain of periodic inspection dates of a vehicle: the first one `firstYears` after the first registration, then the `thenYears` intervals in order (the
 * last interval repeats). Swiss passenger cars (MFK) are 5-3-2: 5 years, then 3, then every 2. Italian passenger cars (revisione MCTC) are 4-2.
 *
 * The dates are cumulative from the registration date (never from the previous date), and a registration on 29 February falls on 28 February in the years
 * without a leap day, so the chain does not drift.
 */
final readonly class InspectionSchedule
{
    /** Guard against a misconfigured zero interval. */
    private const int MaxSteps = 200;

    /**
     * @param  list<int>  $thenYears
     */
    public function __construct(private int $firstYears, private array $thenYears)
    {
    }

    /**
     * The first date of the chain that is not before the reference date.
     */
    public function nextDueOnOrAfter(CarbonImmutable $firstRegistration, CarbonImmutable $reference): CarbonImmutable
    {
        $registration = $firstRegistration->startOfDay();
        $reference = $reference->startOfDay();
        $totalYears = max(1, $this->firstYears);
        $due = $registration->addYearsNoOverflow($totalYears);

        for ($step = 0; $step < self::MaxSteps && $due->lessThan($reference); $step++) {
            $interval = $this->thenYears === [] ? 1 : $this->thenYears[min($step, count($this->thenYears) - 1)];
            $totalYears += max(1, $interval);
            $due = $registration->addYearsNoOverflow($totalYears);
        }

        return $due;
    }

    /**
     * The first dates of the chain, for display and tests.
     *
     * @return list<CarbonImmutable>
     */
    public function firstDates(CarbonImmutable $firstRegistration, int $count): array
    {
        $registration = $firstRegistration->startOfDay();
        $totalYears = max(1, $this->firstYears);
        $dates = [$registration->addYearsNoOverflow($totalYears)];

        for ($step = 0; $step < $count - 1; $step++) {
            $interval = $this->thenYears === [] ? 1 : $this->thenYears[min($step, count($this->thenYears) - 1)];
            $totalYears += max(1, $interval);
            $dates[] = $registration->addYearsNoOverflow($totalYears);
        }

        return $dates;
    }
}
