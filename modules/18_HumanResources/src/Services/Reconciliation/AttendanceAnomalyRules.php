<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Reconciliation;

use Carbon\CarbonImmutable;
use Modules\HumanResources\Services\TimeTracking\ItalyComplianceCalculator;
use Modules\HumanResources\Services\TimeTracking\SwitzerlandComplianceCalculator;

/**
 * The anomaly rules of the payroll reconciliation as pure functions of plain arrays: no database, no clock. The service
 * loads the records of an employee, calls the rules and attaches the employee to what they return. Every result is
 * `{code, severity, date, details}`; dates are local calendar days (Y-m-d).
 *
 * @phpstan-type RuleResult array{code: string, severity: string, date: string|null, details: array<string, mixed>}
 */
final class AttendanceAnomalyRules
{
    /**
     * Unpaired punches: a clock-in never closed by a clock-out, and a clock-out without a clock-in. Breaks do not close a
     * working period. A clock-in still open on `$today` (or later) is the employee still at work, not an anomaly.
     *
     * @param  list<array{at: CarbonImmutable, type: string}>  $events  local instants; type is In, Out, BreakStart or BreakEnd
     * @return list<RuleResult>
     */
    public static function unpairedPunches(array $events, string $from, string $to, string $today): array
    {
        usort($events, static fn (array $a, array $b): int => $a['at'] <=> $b['at']);

        $found = [];
        $state = 'off';
        $openSince = null;

        foreach ($events as $event) {
            switch ($event['type']) {
                case 'In':
                    if ($state !== 'off' && $openSince !== null) {
                        $found[] = self::punchIssue(AnomalyCode::MissingClockOut, $openSince, 'clock_in_followed_by_clock_in');
                    }

                    $state = 'working';
                    $openSince = $event['at'];
                    break;
                case 'Out':
                    if ($state === 'off') {
                        $found[] = self::punchIssue(AnomalyCode::OrphanClockOut, $event['at'], 'clock_out_without_clock_in');
                    }

                    $state = 'off';
                    $openSince = null;
                    break;
                case 'BreakStart':
                    $state = $state === 'working' ? 'break' : $state;
                    break;
                case 'BreakEnd':
                    $state = $state === 'break' ? 'working' : $state;
                    break;
            }
        }

        if ($state !== 'off' && $openSince !== null && $openSince->format('Y-m-d') < $today) {
            $found[] = self::punchIssue(AnomalyCode::MissingClockOut, $openSince, 'clock_in_without_clock_out');
        }

        return array_values(array_filter(
            $found,
            static fn (array $issue): bool => $issue['date'] !== null && $issue['date'] >= $from && $issue['date'] <= $to,
        ));
    }

    /**
     * Days with a published working shift and no worked time and no absence, in the past.
     *
     * @param  list<array{date: string, planned_minutes: int|null, worked_minutes: int, absence: string|null}>  $days
     * @return list<RuleResult>
     */
    public static function scheduledWithoutRecord(array $days, string $today): array
    {
        $found = [];

        foreach ($days as $day) {
            if ($day['date'] < $today && ($day['planned_minutes'] ?? 0) > 0 && $day['worked_minutes'] === 0 && $day['absence'] === null) {
                $found[] = self::result(AnomalyCode::ScheduledWithoutRecord, $day['date'], ['planned_minutes' => $day['planned_minutes']]);
            }
        }

        return $found;
    }

    /**
     * Swiss daily rest (art. 15a ArG / OLL 1): below the violation threshold is blocking, below the reduced threshold a warning.
     *
     * @param  list<array{date: string, rest_before_minutes: int|null}>  $days
     * @return list<RuleResult>
     */
    public static function swissDailyRest(array $days, int $violationMinutes, int $reducedMinutes): array
    {
        $found = [];

        foreach ($days as $day) {
            $rest = $day['rest_before_minutes'];

            if ($rest === null) {
                continue;
            }

            $details = ['rest_minutes' => $rest, 'rule' => 'ArG art. 15a'];

            if ($rest < $violationMinutes) {
                $found[] = self::result(AnomalyCode::DailyRestViolation, $day['date'], $details + ['threshold_minutes' => $violationMinutes]);
            } elseif ($rest < $reducedMinutes) {
                $found[] = self::result(AnomalyCode::DailyRestReduced, $day['date'], $details + ['threshold_minutes' => $reducedMinutes]);
            }
        }

        return $found;
    }

    /**
     * Swiss weekly maximum (art. 9 ArG): weeks above the legal maximum are statutory overtime and are flagged as warnings.
     *
     * @param  list<array{week_start: string, worked_minutes: int, legal_maximum_minutes: int}>  $weeks
     * @return list<RuleResult>
     */
    public static function swissWeeklyLimit(array $weeks, string $from): array
    {
        $found = [];

        foreach ($weeks as $week) {
            if ($week['worked_minutes'] > $week['legal_maximum_minutes']) {
                $found[] = self::result(AnomalyCode::WeeklyLimitExceeded, max($week['week_start'], $from), [
                    'week_start' => $week['week_start'],
                    'worked_minutes' => $week['worked_minutes'],
                    'legal_maximum_minutes' => $week['legal_maximum_minutes'],
                    'rule' => 'ArG art. 9',
                ]);
            }
        }

        return $found;
    }

    /**
     * Swiss mandatory breaks (art. 15 ArG), through the compliance calculator.
     *
     * @param  list<array{date: string, worked_minutes: int, break_minutes: int}>  $days
     * @return list<RuleResult>
     */
    public static function swissBreaks(string $userId, array $days): array
    {
        $records = array_map(static fn (array $day): object => (object) [
            'user_id' => $userId,
            'work_date' => $day['date'],
            'worked_minutes' => $day['worked_minutes'],
            'break_minutes' => $day['break_minutes'],
        ], $days);
        $found = [];

        foreach ((new SwitzerlandComplianceCalculator)->checkDailyBreaks($records) as $violation) {
            $found[] = self::result(AnomalyCode::BreakMissing, (string) $violation['date'], [
                'worked_minutes' => (int) round($violation['worked_hours'] * 60),
                'required_break_minutes' => $violation['required_break_minutes'],
                'actual_break_minutes' => $violation['actual_break_minutes'],
                'rule' => 'ArG art. 15',
            ]);
        }

        return $found;
    }

    /**
     * Italian daily rest (art. 7 D.Lgs. 66/2003): fewer than 11 hours between the last clock-out of a day and the first
     * clock-in of the next one, through the compliance calculator.
     *
     * @param  list<array{date: string, first_in: CarbonImmutable|null, last_out: CarbonImmutable|null}>  $days  local instants
     * @return list<RuleResult>
     */
    public static function italianDailyRest(string $userId, array $days): array
    {
        $events = [];

        foreach ($days as $day) {
            if ($day['first_in'] === null || $day['last_out'] === null) {
                continue;
            }

            $events[] = (object) ['user_id' => $userId, 'occurred_at' => $day['first_in']->format('Y-m-d H:i:s'), 'event_type' => 'In'];
            $events[] = (object) ['user_id' => $userId, 'occurred_at' => $day['last_out']->format('Y-m-d H:i:s'), 'event_type' => 'Out'];
        }

        $found = [];

        foreach ((new ItalyComplianceCalculator)->checkRestPeriods($events) as $violation) {
            $found[] = self::result(AnomalyCode::DailyRestViolation, $violation->date, [
                'rest_minutes' => (int) round($violation->actual * 60),
                'threshold_minutes' => (int) round($violation->limit * 60),
                'rule' => 'D.Lgs. 66/2003 art. 7',
            ]);
        }

        return $found;
    }

    /**
     * Italian average weekly working time (art. 4 D.Lgs. 66/2003) over the days of the period, through the calculator.
     *
     * @param  list<array{date: string, worked_minutes: int}>  $days
     * @return list<RuleResult>
     */
    public static function italianWeeklyAverage(string $userId, array $days): array
    {
        $records = array_map(static fn (array $day): object => (object) [
            'user_id' => $userId,
            'work_date' => $day['date'],
            'worked_minutes' => $day['worked_minutes'],
        ], $days);
        $found = [];

        foreach ((new ItalyComplianceCalculator)->checkWeekly48h($records) as $violation) {
            $found[] = self::result(AnomalyCode::Weekly48hAverageExceeded, $violation->date, [
                'average_weekly_minutes' => (int) round($violation->actual * 60),
                'limit_minutes' => (int) round($violation->limit * 60),
                'rule' => 'D.Lgs. 66/2003 art. 4',
            ]);
        }

        return $found;
    }

    /**
     * Overtime above the configured limits or inconsistent with the overtime rules of the company.
     *
     * @param  array{
     *     jurisdiction: string,
     *     tiers: list<array{rule_code: string|null, minutes: int, wage_type_code: string|null}>,
     *     month_overtime_minutes: int,
     *     target_surplus_minutes: int,
     *     statutory_year_minutes: int|null,
     *     statutory_cap_minutes: int|null,
     *     year_to_date_overtime_minutes: int|null,
     *     it_annual_limit_minutes: int,
     *     monthly_limit_minutes: int|null,
     *     without_rule_minimum_minutes: int
     * }  $facts
     * @return list<RuleResult>
     */
    public static function overtime(array $facts): array
    {
        $found = [];

        if ($facts['jurisdiction'] === 'CH' && $facts['statutory_year_minutes'] !== null && $facts['statutory_cap_minutes'] !== null
            && $facts['statutory_year_minutes'] > $facts['statutory_cap_minutes']) {
            $found[] = self::result(AnomalyCode::StatutoryOvertimeCapExceeded, null, [
                'year_minutes' => $facts['statutory_year_minutes'],
                'cap_minutes' => $facts['statutory_cap_minutes'],
                'rule' => 'ArG art. 12',
            ]);
        }

        if ($facts['jurisdiction'] === 'IT' && $facts['year_to_date_overtime_minutes'] !== null
            && $facts['year_to_date_overtime_minutes'] > $facts['it_annual_limit_minutes']) {
            $found[] = self::result(AnomalyCode::OvertimeAnnualLimitExceeded, null, [
                'year_minutes' => $facts['year_to_date_overtime_minutes'],
                'limit_minutes' => $facts['it_annual_limit_minutes'],
                'rule' => 'D.Lgs. 66/2003 art. 5',
            ]);
        }

        if ($facts['monthly_limit_minutes'] !== null && $facts['month_overtime_minutes'] > $facts['monthly_limit_minutes']) {
            $found[] = self::result(AnomalyCode::OvertimeMonthlyLimitExceeded, null, [
                'month_minutes' => $facts['month_overtime_minutes'],
                'limit_minutes' => $facts['monthly_limit_minutes'],
            ]);
        }

        if ($facts['tiers'] === [] && $facts['target_surplus_minutes'] >= max(1, $facts['without_rule_minimum_minutes'])) {
            $found[] = self::result(AnomalyCode::OvertimeWithoutRule, null, ['surplus_minutes' => $facts['target_surplus_minutes']]);
        }

        foreach ($facts['tiers'] as $tier) {
            if ($tier['minutes'] > 0 && trim((string) $tier['wage_type_code']) === '') {
                $found[] = self::result(AnomalyCode::OvertimeRuleWithoutWageType, null, ['rule_code' => $tier['rule_code'], 'minutes' => $tier['minutes']]);
            }
        }

        return $found;
    }

    /**
     * Leave requests overlapping each other (blocking) and approved leave on days that also have worked time (warning).
     *
     * @param  list<array{id: string, start: string, end: string, status: string}>  $requests  leave requests of the employee
     * @param  array<string, int>  $workedMinutesByDate  worked minutes by local day
     * @return list<RuleResult>
     */
    public static function leaveOverlaps(array $requests, array $workedMinutesByDate, string $from, string $to): array
    {
        usort($requests, static fn (array $a, array $b): int => [$a['start'], $a['id']] <=> [$b['start'], $b['id']]);
        $found = [];
        $count = count($requests);

        for ($i = 0; $i < $count; $i++) {
            for ($j = $i + 1; $j < $count; $j++) {
                $start = max($requests[$i]['start'], $requests[$j]['start']);
                $end = min($requests[$i]['end'], $requests[$j]['end']);

                if ($start <= $end) {
                    $found[] = self::result(AnomalyCode::LeaveOverlap, max($start, $from), [
                        'request_ids' => [$requests[$i]['id'], $requests[$j]['id']],
                        'overlap_from' => $start,
                        'overlap_to' => $end,
                    ]);
                }
            }
        }

        foreach ($requests as $request) {
            if ($request['status'] !== 'approved') {
                continue;
            }

            $dates = [];

            foreach ($workedMinutesByDate as $date => $minutes) {
                if ($minutes > 0 && $date >= max($request['start'], $from) && $date <= min($request['end'], $to)) {
                    $dates[] = (string) $date;
                }
            }

            if ($dates !== []) {
                sort($dates);
                $found[] = self::result(AnomalyCode::LeaveOverlapsAttendance, $dates[0], ['request_id' => $request['id'], 'dates' => $dates]);
            }
        }

        return $found;
    }

    /**
     * @return RuleResult
     */
    private static function punchIssue(AnomalyCode $code, CarbonImmutable $at, string $reason): array
    {
        return self::result($code, $at->format('Y-m-d'), ['at' => $at->format('H:i'), 'reason' => $reason]);
    }

    /**
     * @param  array<string, mixed>  $details
     * @return RuleResult
     */
    private static function result(AnomalyCode $code, ?string $date, array $details): array
    {
        return ['code' => $code->value, 'severity' => $code->severity(), 'date' => $date, 'details' => $details];
    }
}
