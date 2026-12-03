<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;

/**
 * Billing periods of a subscription: they start on the billing anchor and repeat every N months (day of the month clamped at the month end).
 */
final class BillingPeriods
{
    /**
     * The period [start, end] (both days inclusive) that contains the day.
     *
     * @return array{0: CarbonImmutable, 1: CarbonImmutable}
     */
    public function containing(CarbonInterface $anchor, int $months, CarbonInterface $day): array
    {
        $anchorDay = CarbonImmutable::instance($anchor)->startOfDay();
        $target = CarbonImmutable::instance($day)->startOfDay();
        $step = max(1, $months);

        if ($target->lessThan($anchorDay)) {
            return [$anchorDay, $anchorDay->addMonthsNoOverflow($step)->subDay()];
        }

        $index = intdiv((int) $anchorDay->diffInMonths($target), $step);
        $start = $anchorDay->addMonthsNoOverflow($index * $step);

        while ($start->greaterThan($target)) {
            $index--;
            $start = $anchorDay->addMonthsNoOverflow($index * $step);
        }

        while ($anchorDay->addMonthsNoOverflow(($index + 1) * $step)->lessThanOrEqualTo($target)) {
            $index++;
            $start = $anchorDay->addMonthsNoOverflow($index * $step);
        }

        return [$start, $anchorDay->addMonthsNoOverflow(($index + 1) * $step)->subDay()];
    }

    /**
     * First day of the period that follows the one containing the day.
     */
    public function nextStart(CarbonInterface $anchor, int $months, CarbonInterface $day): CarbonImmutable
    {
        return $this->containing($anchor, $months, $day)[1]->addDay();
    }
}
