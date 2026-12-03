<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Services;

use Carbon\CarbonImmutable;

/**
 * Competence plan of a premium (piano di competenza economica): pro rata temporis by day, split by calendar month, so a policy running over several
 * fiscal years splits exactly at the year end. The policy period is [effective date, expiration date): the expiration date is the first day not
 * covered. Each month gets round(total x days / total days); the last month takes the rounding remainder, so the plan always sums to the premium.
 */
final class DeferralScheduleBuilder
{
    /**
     * @return list<array{period_start: string, period_end: string, fiscal_year: int, days: int, total_days: int, amount: string}> period_end is the last covered day
     */
    public function build(CarbonImmutable $effective, CarbonImmutable $expiration, string $total): array
    {
        $start = $effective->startOfDay();
        $end = $expiration->startOfDay();

        if ($end->lessThanOrEqualTo($start)) {
            return [];
        }

        $totalDays = (int) $start->diffInDays($end);
        $rows = [];
        $allocated = '0.00';
        $cursor = $start;

        while ($cursor->lessThan($end)) {
            $monthEnd = $cursor->endOfMonth()->startOfDay()->addDay();
            $segmentEnd = $monthEnd->lessThan($end) ? $monthEnd : $end;
            $days = (int) $cursor->diffInDays($segmentEnd);
            $amount = Money::round(bcdiv(bcmul($total, (string) $days, 8), (string) $totalDays, 8));
            $allocated = bcadd($allocated, $amount, 2);

            $rows[] = [
                'period_start' => $cursor->toDateString(),
                'period_end' => $segmentEnd->subDay()->toDateString(),
                'fiscal_year' => (int) $cursor->format('Y'),
                'days' => $days,
                'total_days' => $totalDays,
                'amount' => $amount,
            ];

            $cursor = $segmentEnd;
        }

        $remainder = bcsub(Money::round($total), $allocated, 2);

        if (bccomp($remainder, '0', 2) !== 0) {
            $last = array_key_last($rows);
            $rows[$last]['amount'] = bcadd($rows[$last]['amount'], $remainder, 2);
        }

        return $rows;
    }
}
