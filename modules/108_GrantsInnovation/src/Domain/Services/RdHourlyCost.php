<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Services;

use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;

/**
 * Actual hourly employer cost of an employee and the anti double funding rule.
 *
 *   hourly cost = (gross salary + employer social contributions (INPS / INAIL, AHV / BVG ...) + TFR accrual + 13th / 14th month accruals) / worked hours
 *
 * The Innosuisse cap limits the applied rate (min of actual cost and cap). The hours an employee books on all the projects of a month may never exceed the
 * hours worked in that month (attendance / LUL), so the same hour is never funded twice.
 */
final class RdHourlyCost
{
    /** TFR accrual of the Italian law: annual remuneration divided by 13.5; applied to the monthly gross it gives the monthly accrual. */
    private const float TFR_DIVISOR = 13.5;

    /**
     * @return array{gross_salary: float, social_contributions: float, tfr_accrual: float, extra_month_accruals: float, total_cost: float, worked_hours: float, hourly_cost: float}
     */
    public function hourlyCost(float $gross, float $socialContributions, ?float $tfrAccrual, ?float $extraMonthAccruals, float $workedHours, int $extraMonths = 1): array
    {
        if ($workedHours <= 0) {
            throw GrantsDomainException::because('worked_hours_missing');
        }

        // Monthly gross, so 1/12 of it accrues for every extra month (13th, 14th) the contract pays.
        $tfr = $tfrAccrual ?? round($gross / self::TFR_DIVISOR, 2);
        $extra = $extraMonthAccruals ?? round($gross / 12 * max(0, min(2, $extraMonths)), 2);
        $total = round($gross + $socialContributions + $tfr + $extra, 2);

        return [
            'gross_salary' => round($gross, 2),
            'social_contributions' => round($socialContributions, 2),
            'tfr_accrual' => round($tfr, 2),
            'extra_month_accruals' => round($extra, 2),
            'total_cost' => $total,
            'worked_hours' => round($workedHours, 2),
            'hourly_cost' => round($total / $workedHours, 4),
        ];
    }

    public function appliedRate(float $actualHourlyCost, ?float $cap): float
    {
        return round($cap === null ? $actualHourlyCost : min($actualHourlyCost, $cap), 4);
    }

    public function eligibleCost(float $hours, float $appliedRate): float
    {
        return round($hours * $appliedRate, 2);
    }

    /**
     * Hours still bookable in the month after the ones already logged on all the projects.
     */
    public function remainingHours(float $alreadyLogged, float $workedHours): float
    {
        return round($workedHours - $alreadyLogged, 2);
    }

    /**
     * @throws GrantsDomainException when the booking goes beyond 100 percent of the worked hours
     */
    public function assertWithinAttendance(float $alreadyLogged, float $newHours, float $workedHours): void
    {
        if ($workedHours <= 0) {
            throw GrantsDomainException::because('worked_hours_missing');
        }

        if (round($alreadyLogged + $newHours, 2) > round($workedHours, 2)) {
            throw GrantsDomainException::because('double_dipping_exceeded', [
                'logged' => round($alreadyLogged, 2), 'requested' => round($newHours, 2), 'worked' => round($workedHours, 2), 'remaining' => max(0.0, $this->remainingHours($alreadyLogged, $workedHours)),
            ]);
        }
    }
}
