<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Reconciliation;

use Modules\HumanResources\Support\Decimal;

/**
 * The payable-hours breakdown of an employee (or of the whole company) for a payroll month, in minutes, with the same
 * figures in decimal hours. Worked time splits into ordinary and overtime (`ordinary + overtime = worked`); night work and
 * Sunday/holiday work are classifications of the worked time, not additions to it. Absences are counted in the minutes of
 * the working days they cover. `payable = worked + credited` (the minutes credited by paid absences) and `balance =
 * payable - target`. The FTE target is the full-time monthly target of the jurisdiction times the FTE ratio.
 */
final readonly class PayableHours
{
    /**
     * @param  list<array{rule_code: string|null, basis: string|null, minutes: int, premium_percent: string|null, wage_type_code: string|null}>  $overtimeTiers
     */
    public function __construct(
        public int $workedMinutes,
        public int $ordinaryMinutes,
        public int $overtimeMinutes,
        public array $overtimeTiers,
        public int $nightMinutes,
        public int $sundayHolidayMinutes,
        public int $paidLeaveMinutes,
        public int $unpaidLeaveMinutes,
        public int $sickMinutes,
        public int $accidentMinutes,
        public int $creditedMinutes,
        public int $targetMinutes,
        public int $fteTargetMinutes,
    ) {}

    /**
     * @param  list<array{rule_code: string|null, basis: string|null, minutes: int, premium_percent: string|null, wage_type_code: string|null}>  $overtimeTiers
     * @param  array{paid: int, unpaid: int, sick: int, accident: int}  $leave
     */
    public static function compute(
        int $workedMinutes,
        array $overtimeTiers,
        int $nightMinutes,
        int $sundayHolidayMinutes,
        array $leave,
        int $creditedMinutes,
        int $targetMinutes,
        int $fteTargetMinutes,
    ): self {
        $overtime = (int) array_sum(array_column($overtimeTiers, 'minutes'));

        return new self(
            workedMinutes: $workedMinutes,
            ordinaryMinutes: max(0, $workedMinutes - $overtime),
            overtimeMinutes: $overtime,
            overtimeTiers: $overtimeTiers,
            nightMinutes: $nightMinutes,
            sundayHolidayMinutes: $sundayHolidayMinutes,
            paidLeaveMinutes: $leave['paid'],
            unpaidLeaveMinutes: $leave['unpaid'],
            sickMinutes: $leave['sick'],
            accidentMinutes: $leave['accident'],
            creditedMinutes: $creditedMinutes,
            targetMinutes: $targetMinutes,
            fteTargetMinutes: $fteTargetMinutes,
        );
    }

    /**
     * Rebuild a breakdown from its array form (a stored snapshot).
     *
     * @param  array<string, mixed>  $data  the output of toArray()
     */
    public static function fromArray(array $data): self
    {
        return new self(
            workedMinutes: (int) $data['worked_minutes'],
            ordinaryMinutes: (int) $data['ordinary_minutes'],
            overtimeMinutes: (int) $data['overtime_minutes'],
            overtimeTiers: array_values(array_map(static fn (array $tier): array => [
                'rule_code' => isset($tier['rule_code']) ? (string) $tier['rule_code'] : null,
                'basis' => isset($tier['basis']) ? (string) $tier['basis'] : null,
                'minutes' => (int) $tier['minutes'],
                'premium_percent' => isset($tier['premium_percent']) ? (string) $tier['premium_percent'] : null,
                'wage_type_code' => isset($tier['wage_type_code']) ? (string) $tier['wage_type_code'] : null,
            ], (array) ($data['overtime_tiers'] ?? []))),
            nightMinutes: (int) $data['night_minutes'],
            sundayHolidayMinutes: (int) $data['sunday_holiday_minutes'],
            paidLeaveMinutes: (int) $data['paid_leave_minutes'],
            unpaidLeaveMinutes: (int) $data['unpaid_leave_minutes'],
            sickMinutes: (int) $data['sick_minutes'],
            accidentMinutes: (int) $data['accident_minutes'],
            creditedMinutes: (int) $data['credited_minutes'],
            targetMinutes: (int) $data['target_minutes'],
            fteTargetMinutes: (int) $data['fte_target_minutes'],
        );
    }

    /**
     * The sum of several breakdowns; overtime tiers with the same rule code are merged.
     *
     * @param  list<self>  $parts
     */
    public static function sum(array $parts): self
    {
        $tiers = [];

        foreach ($parts as $part) {
            foreach ($part->overtimeTiers as $tier) {
                $key = (string) $tier['rule_code'];
                $tiers[$key] = isset($tiers[$key]) ? [...$tiers[$key], 'minutes' => $tiers[$key]['minutes'] + $tier['minutes']] : $tier;
            }
        }

        $total = static fn (callable $pick): int => (int) array_sum(array_map($pick, $parts));

        return new self(
            workedMinutes: $total(static fn (self $p): int => $p->workedMinutes),
            ordinaryMinutes: $total(static fn (self $p): int => $p->ordinaryMinutes),
            overtimeMinutes: $total(static fn (self $p): int => $p->overtimeMinutes),
            overtimeTiers: array_values($tiers),
            nightMinutes: $total(static fn (self $p): int => $p->nightMinutes),
            sundayHolidayMinutes: $total(static fn (self $p): int => $p->sundayHolidayMinutes),
            paidLeaveMinutes: $total(static fn (self $p): int => $p->paidLeaveMinutes),
            unpaidLeaveMinutes: $total(static fn (self $p): int => $p->unpaidLeaveMinutes),
            sickMinutes: $total(static fn (self $p): int => $p->sickMinutes),
            accidentMinutes: $total(static fn (self $p): int => $p->accidentMinutes),
            creditedMinutes: $total(static fn (self $p): int => $p->creditedMinutes),
            targetMinutes: $total(static fn (self $p): int => $p->targetMinutes),
            fteTargetMinutes: $total(static fn (self $p): int => $p->fteTargetMinutes),
        );
    }

    public function payableMinutes(): int
    {
        return $this->workedMinutes + $this->creditedMinutes;
    }

    public function balanceMinutes(): int
    {
        return $this->payableMinutes() - $this->targetMinutes;
    }

    /**
     * Decimal hours (2 places) of a number of minutes.
     */
    public static function hours(int $minutes): string
    {
        return Decimal::round(Decimal::div((string) $minutes, '60'));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        $minutes = [
            'worked_minutes' => $this->workedMinutes,
            'ordinary_minutes' => $this->ordinaryMinutes,
            'overtime_minutes' => $this->overtimeMinutes,
            'night_minutes' => $this->nightMinutes,
            'sunday_holiday_minutes' => $this->sundayHolidayMinutes,
            'paid_leave_minutes' => $this->paidLeaveMinutes,
            'unpaid_leave_minutes' => $this->unpaidLeaveMinutes,
            'sick_minutes' => $this->sickMinutes,
            'accident_minutes' => $this->accidentMinutes,
            'credited_minutes' => $this->creditedMinutes,
            'payable_minutes' => $this->payableMinutes(),
            'target_minutes' => $this->targetMinutes,
            'fte_target_minutes' => $this->fteTargetMinutes,
            'balance_minutes' => $this->balanceMinutes(),
        ];
        $hours = [];

        foreach ($minutes as $key => $value) {
            $hours[substr($key, 0, -strlen('_minutes')).'_hours'] = self::hours($value);
        }

        return $minutes + [
            'overtime_tiers' => array_map(static fn (array $tier): array => $tier + ['hours' => self::hours($tier['minutes'])], $this->overtimeTiers),
        ] + $hours;
    }
}
