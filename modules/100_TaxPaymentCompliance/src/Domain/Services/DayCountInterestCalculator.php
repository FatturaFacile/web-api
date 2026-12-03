<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\InterestRatePeriod;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\InterestSegment;

/**
 * Day-by-day simple interest over a range of days, split at every calendar year boundary (365 or 366 day year) and at every change of the annual rate.
 * Interest accrues from the day after `$from` up to and including `$to`. All amounts are integer cents.
 */
final class DayCountInterestCalculator
{
    /**
     * @param  list<InterestRatePeriod>  $rates
     * @return list<InterestSegment>
     */
    public function segments(int $principalCents, CarbonImmutable $from, CarbonImmutable $to, array $rates): array
    {
        $from = $from->startOfDay();
        $to = $to->startOfDay();

        if ($to->lessThanOrEqualTo($from) || $principalCents <= 0) {
            return [];
        }

        $segments = [];
        $day = $from->addDay();

        while ($day->lessThanOrEqualTo($to)) {
            $rate = $this->rateOn($day, $rates);
            $yearEnd = $day->endOfYear()->startOfDay();
            $end = $yearEnd->lessThan($to) ? $yearEnd : $to;

            if ($rate->to !== null && $rate->to->startOfDay()->lessThan($end)) {
                $end = $rate->to->startOfDay();
            }

            $days = (int) $day->diffInDays($end) + 1;
            $daysInYear = $day->isLeapYear() ? 366 : 365;

            $segments[] = new InterestSegment(
                year: $day->year,
                from: $day->toDateString(),
                to: $end->toDateString(),
                days: $days,
                daysInYear: $daysInYear,
                annualPercent: $rate->annualPercent,
                exactCents: $principalCents * ($rate->annualPercent / 100) * $days / $daysInYear,
            );

            $day = $end->addDay();
        }

        return $segments;
    }

    /**
     * @param  list<InterestSegment>  $segments
     */
    public function totalCents(array $segments): int
    {
        return (int) round(array_sum(array_map(static fn (InterestSegment $segment): float => $segment->exactCents, $segments)));
    }

    /**
     * @param  list<InterestRatePeriod>  $rates
     */
    private function rateOn(CarbonImmutable $day, array $rates): InterestRatePeriod
    {
        foreach ($rates as $rate) {
            if ($rate->covers($day)) {
                return $rate;
            }
        }

        throw TaxPaymentRuleViolation::because('INTEREST_RATE_MISSING', ['date' => $day->toDateString()]);
    }
}
