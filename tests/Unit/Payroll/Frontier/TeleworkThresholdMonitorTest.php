<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Payroll\Services\Frontier\FrontierRules;
use Modules\Payroll\Services\Frontier\TeleworkLevel;
use Modules\Payroll\Services\Frontier\TeleworkThresholdMonitorService;
use Modules\Payroll\Services\Frontier\WorkLocation;

/**
 * Logs of consecutive weekdays from Monday 5 January 2026: the given fractions of remote days first, then Swiss office days
 * up to $officeDays. A window from 2026-01-05 to 2026-05-22 holds exactly 100 weekdays.
 *
 * @param  list<string>  $remoteFractions
 * @return list<array{date: string, location: WorkLocation, fraction: string}>
 */
function teleworkLogs(array $remoteFractions, int $officeDays, WorkLocation $remote = WorkLocation::ItalyRemote): array
{
    $logs = [];
    $day = CarbonImmutable::create(2026, 1, 5);

    foreach ([...array_map(static fn (string $fraction): array => [$remote, $fraction], $remoteFractions), ...array_fill(0, $officeDays, [WorkLocation::SwissOffice, '1'])] as [$location, $fraction]) {
        while ($day->isWeekend()) {
            $day = $day->addDay();
        }

        $logs[] = ['date' => $day->format('Y-m-d'), 'location' => $location, 'fraction' => $fraction];
        $day = $day->addDay();
    }

    return $logs;
}

/**
 * @param  list<array{date: string, location: WorkLocation, fraction: string}>  $logs
 * @return array<string, mixed>
 */
function summarizeTelework(array $logs, string $fte = '1', ?string $from = '2026-01-05', ?string $to = '2026-05-22'): array
{
    return (new TeleworkThresholdMonitorService)->summarize(2026, $from, $to, $fte, $logs, new FrontierRules);
}

test('the ratio sits on the thresholds of the agreement', function (array $remote, int $office, float $ratio, string $level): void {
    $summary = summarizeTelework(teleworkLogs($remote, $office));

    expect($summary['expected_working_days'])->toBe(100.0)
        ->and($summary['projected_ratio_percent'])->toBe($ratio)
        ->and($summary['level'])->toBe($level);
})->with([
    '19.9 percent is ok' => [[...array_fill(0, 19, '1'), '0.9'], 80, 19.9, 'ok'],
    '20 percent is the yellow warning' => [array_fill(0, 20, '1'), 80, 20.0, 'warning'],
    '22 percent is still a warning' => [array_fill(0, 22, '1'), 78, 22.0, 'warning'],
    '23 percent is critical' => [array_fill(0, 23, '1'), 77, 23.0, 'critical'],
    '24.9 percent is critical' => [[...array_fill(0, 24, '1'), '0.9'], 75, 24.9, 'critical'],
    '25 percent is a breach' => [array_fill(0, 25, '1'), 75, 25.0, 'breach'],
    '25.1 percent is a breach' => [[...array_fill(0, 25, '1'), '0.1'], 74, 25.1, 'breach'],
]);

test('the level is decided on the unrounded ratio', function (): void {
    $remote = [...array_fill(0, 24, '1'), '0.996'];
    $summary = summarizeTelework(teleworkLogs($remote, 75));

    expect($summary['projected_ratio_percent'])->toBe(25.0)
        ->and($summary['level'])->toBe('critical');
});

test('the allowed days and the remaining budget follow the 25 percent of the year', function (): void {
    $summary = summarizeTelework(teleworkLogs(array_fill(0, 10, '1'), 90));

    expect($summary['allowed_remote_days'])->toBe(25.0)
        ->and($summary['remaining_remote_days'])->toBe(15.0)
        ->and($summary['remote_days'])->toBe(10.0)
        ->and($summary['ch_days'])->toBe(90.0);
});

test('the remaining budget never goes below zero', function (): void {
    expect(summarizeTelework(teleworkLogs(array_fill(0, 30, '1'), 70))['remaining_remote_days'])->toBe(0.0);
});

test('the year to date ratio is the formula of the agreement on the days logged', function (): void {
    $summary = summarizeTelework(teleworkLogs(array_fill(0, 5, '1'), 15));

    expect($summary['remote_ratio_percent'])->toBe(25.0)
        ->and($summary['projected_ratio_percent'])->toBe(5.0)
        ->and($summary['level'])->toBe('ok');
});

test('business travel and leave are not remote days and leave leaves the denominator', function (): void {
    $logs = [
        ...teleworkLogs([], 70),
        ['date' => '2026-05-01', 'location' => WorkLocation::BusinessTravelCh, 'fraction' => '1'],
        ['date' => '2026-05-04', 'location' => WorkLocation::BusinessTravelOther, 'fraction' => '1'],
        ['date' => '2026-05-05', 'location' => WorkLocation::LeaveHoliday, 'fraction' => '1'],
    ];
    $summary = summarizeTelework($logs);

    expect($summary['remote_days'])->toBe(0.0)
        ->and($summary['ch_days'])->toBe(71.0)
        ->and($summary['leave_days'])->toBe(1.0)
        ->and($summary['total_working_days'])->toBe(72.0);
});

test('a part-time worker has the working days pro-rated', function (): void {
    $summary = summarizeTelework(teleworkLogs(array_fill(0, 15, '1'), 45), '0.6');

    expect($summary['expected_working_days'])->toBe(60.0)
        ->and($summary['projected_ratio_percent'])->toBe(25.0)
        ->and($summary['level'])->toBe('breach');
});

test('the working days of a mid-year hire and termination are pro-rated', function (): void {
    $service = new TeleworkThresholdMonitorService;

    expect($service->expectedWorkingDays(2026, null, null, '1'))->toBe('261.00')
        ->and($service->expectedWorkingDays(2026, '2026-07-01', null, '1'))->toBe('132.00')
        ->and($service->expectedWorkingDays(2026, null, '2026-06-30', '1'))->toBe('129.00')
        ->and($service->expectedWorkingDays(2026, '2026-07-01', null, '0.5'))->toBe('66.00')
        ->and($service->expectedWorkingDays(2026, '2025-03-01', '2027-03-01', '1'))->toBe('261.00')
        ->and($service->expectedWorkingDays(2026, '2026-07-01', '2026-06-01', '1'))->toBe('0.00');
});

test('a worker hired in July has the ratio on the days of the employment', function (): void {
    $summary = summarizeTelework(teleworkLogs(array_fill(0, 33, '1'), 99), '1', '2026-07-01', null);

    expect($summary['expected_working_days'])->toBe(132.0)
        ->and($summary['projected_ratio_percent'])->toBe(25.0)
        ->and($summary['level'])->toBe('breach');
});

test('days of another year are left out', function (): void {
    $logs = [['date' => '2025-12-31', 'location' => WorkLocation::ItalyRemote, 'fraction' => '1']];

    expect(summarizeTelework($logs)['remote_days'])->toBe(0.0);
});

test('a worker without any log is ok', function (): void {
    $summary = summarizeTelework([]);

    expect($summary['remote_ratio_percent'])->toBe(0.0)
        ->and($summary['projected_ratio_percent'])->toBe(0.0)
        ->and($summary['level'])->toBe('ok');
});

test('the thresholds can be changed by the parameters', function (): void {
    $service = new TeleworkThresholdMonitorService;
    $rules = new FrontierRules(warningPercent: '10', criticalPercent: '15', breachPercent: '20');

    expect($service->level('9.99', $rules))->toBe(TeleworkLevel::Ok)
        ->and($service->level('10', $rules))->toBe(TeleworkLevel::Warning)
        ->and($service->level('15', $rules))->toBe(TeleworkLevel::Critical)
        ->and($service->level('20', $rules))->toBe(TeleworkLevel::Breach);
});

test('a request that stays under the threshold is approved', function (): void {
    $summary = summarizeTelework(teleworkLogs(array_fill(0, 10, '1'), 40));
    $outcome = (new TeleworkThresholdMonitorService)->validateRequest($summary, '5', new FrontierRules);

    expect($outcome['approved'])->toBeTrue()
        ->and($outcome['projected_ratio_percent'])->toBe(15.0)
        ->and($outcome['level_after'])->toBe('ok')
        ->and($outcome['warnings'])->toBe([])
        ->and($outcome['risks'])->toBe([]);
});

test('a request that gets near the threshold is approved with a warning', function (): void {
    $summary = summarizeTelework(teleworkLogs(array_fill(0, 18, '1'), 32));
    $outcome = (new TeleworkThresholdMonitorService)->validateRequest($summary, '3', new FrontierRules);

    expect($outcome['approved'])->toBeTrue()
        ->and($outcome['level_after'])->toBe('warning')
        ->and($outcome['warnings'])->toBe(['telework_near_threshold']);
});

test('a request that pushes the ratio to 25 percent is refused with the risks of the breach', function (): void {
    $summary = summarizeTelework(teleworkLogs(array_fill(0, 20, '1'), 30));
    $outcome = (new TeleworkThresholdMonitorService)->validateRequest($summary, '5', new FrontierRules);

    expect($outcome['approved'])->toBeFalse()
        ->and($outcome['projected_ratio_percent'])->toBe(25.0)
        ->and($outcome['level_after'])->toBe('breach')
        ->and($outcome['warnings'])->toBe(['telework_over_threshold'])
        ->and($outcome['risks'])->toBe(['frontier_status_loss', 'permanent_establishment', 'social_security_coordination']);
});

test('the risks are those of a breach only', function (): void {
    $service = new TeleworkThresholdMonitorService;

    expect($service->risksOf(TeleworkLevel::Breach))->toHaveCount(3)
        ->and($service->risksOf(TeleworkLevel::Critical))->toBe([])
        ->and(TeleworkLevel::Breach->severity())->toBeGreaterThan(TeleworkLevel::Critical->severity());
});

test('the work locations tell Swiss work and effective work', function (): void {
    expect(WorkLocation::SwissOffice->isSwissWork())->toBeTrue()
        ->and(WorkLocation::BusinessTravelCh->isSwissWork())->toBeTrue()
        ->and(WorkLocation::ItalyRemote->isSwissWork())->toBeFalse()
        ->and(WorkLocation::LeaveHoliday->isEffectiveWork())->toBeFalse()
        ->and(WorkLocation::BusinessTravelOther->isEffectiveWork())->toBeTrue()
        ->and(WorkLocation::values())->toContain('italy_remote', 'leave_holiday');
});
