<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services;

use Carbon\CarbonImmutable;
use Modules\HumanResources\Models\EmploymentContract;

/**
 * The end of the notice period of a termination. The notice of the party that terminates wins over the general one.
 * Under Swiss CO art. 335c (basis "co_335c") a notice in months ends at the end of a month: the termination reaches the
 * other party on a day, the notice runs for the months, and the employment ends at the last day of the month reached.
 * Notices in weeks or days, and every other basis (for instance an Italian CCNL), simply add the period to the day.
 */
final class NoticePeriodCalculator
{
    public const string ByEmployer = 'employer';

    public const string ByEmployee = 'employee';

    /**
     * @return array{value: int, unit: string}|null null when the contract states no notice period
     */
    public function periodFor(EmploymentContract $contract, string $terminatedBy): ?array
    {
        $specific = $terminatedBy === self::ByEmployee
            ? [$contract->notice_period_employee_value, $contract->notice_period_employee_unit]
            : [$contract->notice_period_employer_value, $contract->notice_period_employer_unit];

        [$value, $unit] = $specific[0] !== null && $specific[1] !== null ? $specific : [$contract->notice_period_value, $contract->notice_period_unit];

        return $value === null || $unit === null ? null : ['value' => (int) $value, 'unit' => (string) $unit];
    }

    public function noticeEnd(CarbonImmutable $notifiedOn, int $value, string $unit, ?string $basis): CarbonImmutable
    {
        return match (true) {
            $unit === 'months' && $basis === 'co_335c' => $notifiedOn->addMonthsNoOverflow($value)->endOfMonth()->startOfDay(),
            $unit === 'months' => $notifiedOn->addMonthsNoOverflow($value),
            $unit === 'weeks' => $notifiedOn->addWeeks($value),
            default => $notifiedOn->addDays($value),
        };
    }
}
