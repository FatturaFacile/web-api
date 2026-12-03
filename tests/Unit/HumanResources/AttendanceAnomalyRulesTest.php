<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\HumanResources\Services\Reconciliation\AnomalyCode;
use Modules\HumanResources\Services\Reconciliation\AttendanceAnomalyRules;

function recPunch(string $at, string $type): array
{
    return ['at' => CarbonImmutable::parse($at, 'Europe/Zurich'), 'type' => $type];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function recOvertimeFacts(array $overrides = []): array
{
    return [
        'jurisdiction' => 'CH',
        'tiers' => [],
        'month_overtime_minutes' => 0,
        'target_surplus_minutes' => 0,
        'statutory_year_minutes' => null,
        'statutory_cap_minutes' => null,
        'year_to_date_overtime_minutes' => null,
        'it_annual_limit_minutes' => 15000,
        'monthly_limit_minutes' => null,
        'without_rule_minimum_minutes' => 60,
        ...$overrides,
    ];
}

test('complete punch pairs and breaks raise nothing', function (): void {
    $events = [
        recPunch('2026-10-05 08:00', 'In'), recPunch('2026-10-05 12:00', 'BreakStart'),
        recPunch('2026-10-05 12:30', 'BreakEnd'), recPunch('2026-10-05 17:00', 'Out'),
    ];

    expect(AttendanceAnomalyRules::unpairedPunches($events, '2026-10-01', '2026-10-31', '2026-11-06'))->toBe([]);
});

test('a clock-in never closed is a blocking missing clock-out on its day', function (): void {
    $found = AttendanceAnomalyRules::unpairedPunches([recPunch('2026-10-06 08:00', 'In')], '2026-10-01', '2026-10-31', '2026-11-06');

    expect($found)->toHaveCount(1)
        ->and($found[0]['code'])->toBe('missing_clock_out')
        ->and($found[0]['severity'])->toBe('blocking')
        ->and($found[0]['date'])->toBe('2026-10-06')
        ->and($found[0]['details']['at'])->toBe('08:00');
});

test('a clock-in followed by another clock-in leaves the first one open', function (): void {
    $found = AttendanceAnomalyRules::unpairedPunches([
        recPunch('2026-10-06 08:00', 'In'), recPunch('2026-10-07 08:00', 'In'), recPunch('2026-10-07 17:00', 'Out'),
    ], '2026-10-01', '2026-10-31', '2026-11-06');

    expect($found)->toHaveCount(1)->and($found[0]['date'])->toBe('2026-10-06');
});

test('a clock-out without a clock-in is a blocking orphan clock-out', function (): void {
    $found = AttendanceAnomalyRules::unpairedPunches([recPunch('2026-10-07 17:00', 'Out')], '2026-10-01', '2026-10-31', '2026-11-06');

    expect($found)->toHaveCount(1)
        ->and($found[0]['code'])->toBe('orphan_clock_out')
        ->and($found[0]['severity'])->toBe('blocking');
});

test('a clock-in still open today is the employee at work and an open night shift at month end is not flagged', function (): void {
    expect(AttendanceAnomalyRules::unpairedPunches([recPunch('2026-10-30 08:00', 'In')], '2026-10-01', '2026-10-31', '2026-10-30'))->toBe([]);

    $nightShift = [recPunch('2026-10-31 22:00', 'In'), recPunch('2026-11-01 06:00', 'Out')];
    expect(AttendanceAnomalyRules::unpairedPunches($nightShift, '2026-10-01', '2026-10-31', '2026-11-06'))->toBe([]);
});

test('anomalies outside the month are dropped', function (): void {
    $found = AttendanceAnomalyRules::unpairedPunches([recPunch('2026-09-30 08:00', 'In')], '2026-10-01', '2026-10-31', '2026-11-06');

    expect($found)->toBe([]);
});

test('a scheduled past day without worked time or absence is blocking, a future or absent one is not', function (): void {
    $days = [
        ['date' => '2026-10-05', 'planned_minutes' => 480, 'worked_minutes' => 0, 'absence' => null],
        ['date' => '2026-10-06', 'planned_minutes' => 480, 'worked_minutes' => 450, 'absence' => null],
        ['date' => '2026-10-07', 'planned_minutes' => 480, 'worked_minutes' => 0, 'absence' => 'vacation'],
        ['date' => '2026-10-08', 'planned_minutes' => null, 'worked_minutes' => 0, 'absence' => null],
        ['date' => '2026-11-10', 'planned_minutes' => 480, 'worked_minutes' => 0, 'absence' => null],
    ];

    $found = AttendanceAnomalyRules::scheduledWithoutRecord($days, '2026-11-06');

    expect($found)->toHaveCount(1)
        ->and($found[0]['code'])->toBe('scheduled_without_record')
        ->and($found[0]['severity'])->toBe('blocking')
        ->and($found[0]['date'])->toBe('2026-10-05');
});

test('the Swiss daily rest is blocking under 8 hours and a warning under 11', function (): void {
    $found = AttendanceAnomalyRules::swissDailyRest([
        ['date' => '2026-10-05', 'rest_before_minutes' => 420],
        ['date' => '2026-10-06', 'rest_before_minutes' => 600],
        ['date' => '2026-10-07', 'rest_before_minutes' => 700],
        ['date' => '2026-10-08', 'rest_before_minutes' => null],
    ], 480, 660);

    expect(array_column($found, 'code'))->toBe(['daily_rest_violation', 'daily_rest_reduced'])
        ->and(array_column($found, 'severity'))->toBe(['blocking', 'warning'])
        ->and($found[0]['details']['threshold_minutes'])->toBe(480);
});

test('a Swiss week above the legal maximum is a warning dated no earlier than the month', function (): void {
    $found = AttendanceAnomalyRules::swissWeeklyLimit([
        ['week_start' => '2026-09-28', 'worked_minutes' => 2900, 'legal_maximum_minutes' => 2700],
        ['week_start' => '2026-10-05', 'worked_minutes' => 2700, 'legal_maximum_minutes' => 2700],
    ], '2026-10-01');

    expect($found)->toHaveCount(1)
        ->and($found[0]['severity'])->toBe('warning')
        ->and($found[0]['date'])->toBe('2026-10-01')
        ->and($found[0]['details']['week_start'])->toBe('2026-09-28');
});

test('the Swiss mandatory break comes from the compliance calculator', function (): void {
    $found = AttendanceAnomalyRules::swissBreaks('user-1', [
        ['date' => '2026-10-05', 'worked_minutes' => 480, 'break_minutes' => 0],
        ['date' => '2026-10-06', 'worked_minutes' => 480, 'break_minutes' => 30],
        ['date' => '2026-10-07', 'worked_minutes' => 300, 'break_minutes' => 0],
    ]);

    expect($found)->toHaveCount(1)
        ->and($found[0]['code'])->toBe('break_missing')
        ->and($found[0]['date'])->toBe('2026-10-05')
        ->and($found[0]['details']['required_break_minutes'])->toBe(30)
        ->and($found[0]['details']['worked_minutes'])->toBe(480);
});

test('the Italian daily rest under 11 hours between two days is a blocking violation', function (): void {
    $found = AttendanceAnomalyRules::italianDailyRest('user-1', [
        ['date' => '2026-10-05', 'first_in' => CarbonImmutable::parse('2026-10-05 14:00'), 'last_out' => CarbonImmutable::parse('2026-10-05 23:00')],
        ['date' => '2026-10-06', 'first_in' => CarbonImmutable::parse('2026-10-06 07:00'), 'last_out' => CarbonImmutable::parse('2026-10-06 15:00')],
        ['date' => '2026-10-07', 'first_in' => CarbonImmutable::parse('2026-10-07 08:00'), 'last_out' => CarbonImmutable::parse('2026-10-07 16:00')],
    ]);

    expect($found)->toHaveCount(1)
        ->and($found[0]['code'])->toBe('daily_rest_violation')
        ->and($found[0]['severity'])->toBe('blocking')
        ->and($found[0]['date'])->toBe('2026-10-06')
        ->and($found[0]['details']['rest_minutes'])->toBe(480)
        ->and($found[0]['details']['threshold_minutes'])->toBe(660);
});

test('the Italian weekly average above 48 hours is blocking', function (): void {
    $days = [];

    for ($day = 5; $day <= 11; $day++) {
        $days[] = ['date' => sprintf('2026-10-%02d', $day), 'worked_minutes' => 600];
    }

    $found = AttendanceAnomalyRules::italianWeeklyAverage('user-1', $days);

    expect($found)->toHaveCount(1)
        ->and($found[0]['code'])->toBe('weekly_48h_average_exceeded')
        ->and($found[0]['details']['average_weekly_minutes'])->toBe(4200)
        ->and($found[0]['details']['limit_minutes'])->toBe(2880);

    $light = array_map(static fn (array $day): array => ['date' => $day['date'], 'worked_minutes' => 400], $days);
    expect(AttendanceAnomalyRules::italianWeeklyAverage('user-1', $light))->toBe([]);
});

test('overtime above the Swiss statutory cap is blocking and the Italian annual limit too', function (): void {
    $ch = AttendanceAnomalyRules::overtime(recOvertimeFacts(['statutory_year_minutes' => 10300, 'statutory_cap_minutes' => 10200]));
    $it = AttendanceAnomalyRules::overtime(recOvertimeFacts(['jurisdiction' => 'IT', 'year_to_date_overtime_minutes' => 15100]));
    $within = AttendanceAnomalyRules::overtime(recOvertimeFacts(['statutory_year_minutes' => 10200, 'statutory_cap_minutes' => 10200]));

    expect(array_column($ch, 'code'))->toBe(['statutory_overtime_cap_exceeded'])
        ->and($ch[0]['severity'])->toBe('blocking')
        ->and(array_column($it, 'code'))->toBe(['overtime_annual_limit_exceeded'])
        ->and($it[0]['details']['limit_minutes'])->toBe(15000)
        ->and($within)->toBe([]);
});

test('a configured monthly limit warns and a surplus without any overtime rule warns', function (): void {
    $monthly = AttendanceAnomalyRules::overtime(recOvertimeFacts([
        'tiers' => [['rule_code' => 'D1', 'minutes' => 700, 'wage_type_code' => '1500']],
        'month_overtime_minutes' => 700,
        'monthly_limit_minutes' => 600,
    ]));
    $withoutRule = AttendanceAnomalyRules::overtime(recOvertimeFacts(['target_surplus_minutes' => 90]));
    $tiny = AttendanceAnomalyRules::overtime(recOvertimeFacts(['target_surplus_minutes' => 30]));

    expect(array_column($monthly, 'code'))->toBe(['overtime_monthly_limit_exceeded'])
        ->and($monthly[0]['severity'])->toBe('warning')
        ->and(array_column($withoutRule, 'code'))->toBe(['overtime_without_rule'])
        ->and($tiny)->toBe([]);
});

test('an overtime tier without a wage type is flagged per rule', function (): void {
    $found = AttendanceAnomalyRules::overtime(recOvertimeFacts([
        'tiers' => [
            ['rule_code' => 'D1', 'minutes' => 60, 'wage_type_code' => null],
            ['rule_code' => 'D2', 'minutes' => 30, 'wage_type_code' => '1500'],
        ],
        'month_overtime_minutes' => 90,
    ]));

    expect($found)->toHaveCount(1)
        ->and($found[0]['code'])->toBe('overtime_rule_without_wage_type')
        ->and($found[0]['details']['rule_code'])->toBe('D1');
});

test('overlapping leave requests are blocking and approved leave over worked days is a warning', function (): void {
    $requests = [
        ['id' => 'a', 'start' => '2026-10-12', 'end' => '2026-10-16', 'status' => 'approved'],
        ['id' => 'b', 'start' => '2026-10-15', 'end' => '2026-10-20', 'status' => 'pending_approval'],
        ['id' => 'c', 'start' => '2026-10-26', 'end' => '2026-10-27', 'status' => 'approved'],
    ];
    $found = AttendanceAnomalyRules::leaveOverlaps($requests, ['2026-10-13' => 480, '2026-10-14' => 0, '2026-10-30' => 480], '2026-10-01', '2026-10-31');

    expect(array_column($found, 'code'))->toBe(['leave_overlap', 'leave_overlaps_attendance'])
        ->and($found[0]['severity'])->toBe('blocking')
        ->and($found[0]['date'])->toBe('2026-10-15')
        ->and($found[0]['details']['request_ids'])->toBe(['a', 'b'])
        ->and($found[1]['severity'])->toBe('warning')
        ->and($found[1]['details'])->toBe(['request_id' => 'a', 'dates' => ['2026-10-13']]);
});

test('each anomaly code has the documented severity', function (): void {
    $blocking = [
        AnomalyCode::MissingClockOut, AnomalyCode::OrphanClockOut, AnomalyCode::ScheduledWithoutRecord, AnomalyCode::PendingLeaveApproval,
        AnomalyCode::LeaveOverlap, AnomalyCode::DailyRestViolation, AnomalyCode::Weekly48hAverageExceeded,
        AnomalyCode::StatutoryOvertimeCapExceeded, AnomalyCode::OvertimeAnnualLimitExceeded,
    ];

    foreach (AnomalyCode::cases() as $code) {
        expect($code->severity())->toBe(in_array($code, $blocking, true) ? 'blocking' : 'warning');
    }
});
