<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Services;

use DateTimeImmutable;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmOutcome;
use Modules\PrivateSecurityVigilance\Domain\Enums\BillingCycle;

/**
 * Period and amounts of the vigilance contract invoices.
 *
 * Monthly contracts bill every month; quarterly ones bill in the last month of a calendar quarter (March, June, September, December) for the quarter;
 * annual ones bill in the month of their start date for the twelve months that start there. The callout allowance (franchigia) is per billing period:
 * the first callouts of the period, in the order of their closing, are covered by the recurring fee; every following one is an extra callout billed at
 * the unit price, plus the false alarm surcharge when the alarm was caused by the customer. Amounts are computed in integer cents.
 */
final class VigilanceBillingCalculator
{
    /**
     * @return array{start: DateTimeImmutable, end: DateTimeImmutable}|null null when the cycle does not bill in that month
     */
    public function period(BillingCycle $cycle, DateTimeImmutable $contractStart, int $year, int $month): ?array
    {
        $first = (new DateTimeImmutable)->setDate($year, $month, 1)->setTime(0, 0);

        return match ($cycle) {
            BillingCycle::MONTHLY => ['start' => $first, 'end' => $first->modify('last day of this month')],
            BillingCycle::QUARTERLY => $month % 3 === 0
                ? ['start' => $first->modify('-2 months'), 'end' => $first->modify('last day of this month')]
                : null,
            BillingCycle::ANNUAL => $month === (int) $contractStart->format('n')
                ? ['start' => $first, 'end' => $first->modify('+11 months')->modify('last day of this month')]
                : null,
        };
    }

    /**
     * The billing period of the contract that contains a day (the window of the callout allowance of that day).
     *
     * @return array{start: DateTimeImmutable, end: DateTimeImmutable}
     */
    public function periodContaining(BillingCycle $cycle, DateTimeImmutable $contractStart, DateTimeImmutable $day): array
    {
        $first = $day->setTime(0, 0)->modify('first day of this month');

        return match ($cycle) {
            BillingCycle::MONTHLY => ['start' => $first, 'end' => $first->modify('last day of this month')],
            BillingCycle::QUARTERLY => (function () use ($first): array {
                $start = $first->modify('-'.(((int) $first->format('n') - 1) % 3).' months');

                return ['start' => $start, 'end' => $start->modify('+2 months')->modify('last day of this month')];
            })(),
            BillingCycle::ANNUAL => (function () use ($first, $contractStart): array {
                $anniversary = $first->setDate((int) $first->format('Y'), (int) $contractStart->format('n'), 1);
                $start = $anniversary > $first ? $anniversary->modify('-1 year') : $anniversary;

                return ['start' => $start, 'end' => $start->modify('+11 months')->modify('last day of this month')];
            })(),
        };
    }

    /**
     * Whether the contract is in force for at least one day of the period.
     */
    public function overlaps(DateTimeImmutable $contractStart, ?DateTimeImmutable $contractEnd, DateTimeImmutable $from, DateTimeImmutable $to): bool
    {
        return $contractStart->setTime(0, 0) <= $to && ($contractEnd === null || $contractEnd->setTime(23, 59, 59) >= $from);
    }

    /**
     * @param  list<array{id: string, outcome: string|null, billed: bool}>  $callouts  every closed callout of the period, in the order of their closing
     * @return array{covered: list<string>, extra: list<array{id: string, false_alarm: bool}>} the billed ones are counted against the allowance but never returned as extra
     */
    public function allocate(array $callouts, int $freePerPeriod): array
    {
        $covered = [];
        $extra = [];

        foreach ($callouts as $index => $callout) {
            if ($index < $freePerPeriod) {
                $covered[] = $callout['id'];

                continue;
            }

            if (! $callout['billed']) {
                $extra[] = ['id' => $callout['id'], 'false_alarm' => $callout['outcome'] === AlarmOutcome::FALSE_ALARM_USER->value];
            }
        }

        return ['covered' => $covered, 'extra' => $extra];
    }

    public function cents(float|int|string $amount): int
    {
        return (int) round(((float) $amount) * 100);
    }
}
