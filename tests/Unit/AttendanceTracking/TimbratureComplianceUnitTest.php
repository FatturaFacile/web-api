<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\AnomalyCode;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\TrackingMode;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Domain\Services\FrontierTeleworkMonitor;
use Modules\AttendanceTracking\Domain\Services\ItalianLaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Services\RetentionPolicyService;
use Modules\AttendanceTracking\Domain\Services\SwissLaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Services\WeeklyRestCalculator;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborInput;

it('enforces Swiss ArG Art. 15 mandatory break thresholds (15m >5.5h, 30m >7h, 60m >9h)', function (): void {
    expect(SwissLaborComplianceEvaluator::requiredBreakMinutes(330))->toBe(0)
        ->and(SwissLaborComplianceEvaluator::requiredBreakMinutes(331))->toBe(15)
        ->and(SwissLaborComplianceEvaluator::requiredBreakMinutes(420))->toBe(15)
        ->and(SwissLaborComplianceEvaluator::requiredBreakMinutes(421))->toBe(30)
        ->and(SwissLaborComplianceEvaluator::requiredBreakMinutes(540))->toBe(30)
        ->and(SwissLaborComplianceEvaluator::requiredBreakMinutes(541))->toBe(60);

    $evaluator = new SwissLaborComplianceEvaluator(new FrontierTeleworkMonitor);

    $verdict = $evaluator->evaluate(new LaborInput(
        jurisdiction: Jurisdiction::Switzerland,
        regime: SecoRegime::FullArt73,
        workDate: CarbonImmutable::parse('2027-01-19', 'UTC'),
        workMode: WorkMode::OnSiteOffice,
        workedMinutes: 450,
        breakMinutes: 20,
        firstInAt: CarbonImmutable::parse('2027-01-19 07:00:00', 'UTC'),
        lastOutAt: CarbonImmutable::parse('2027-01-19 14:50:00', 'UTC'),
        previousShiftEndAt: null,
        missingClockOut: false,
        weekMinutesBefore: 0,
        rollingWindowMinutesBefore: 0,
        weeklyContractualMinutes: 2520,
        swissMaxWeeklyLegalMinutes: 2700,
        autoDeductMandatoryBreak: false,
        mealVoucherEligible: false,
        mealVoucherMinWorkedMinutes: 360,
        crossBorderCommuter: false,
        teleworkMaxPercentage: 25.0,
        teleworkDaysYtd: 0,
        workingDaysYtd: 1,
        outsideGeofence: false,
    ));

    expect($verdict->requiredBreakMinutes)->toBe(30)
        ->and($verdict->anomalies)->toHaveCount(1)
        ->and($verdict->anomalies[0]->code)->toBe(AnomalyCode::ChArgArt15BreakShortfall)
        ->and($verdict->anomalies[0]->params['shortfall_minutes'])->toBe(10);
});

it('maps tracking modes cleanly to Swiss OLL 1 Art. 73, 73a, and 73b regimes', function (): void {
    expect(TrackingMode::StandardDetailed->toSecoRegime())->toBe(SecoRegime::FullArt73)
        ->and(TrackingMode::SimplifiedDailyTotal->toSecoRegime())->toBe(SecoRegime::SimplifiedArt73b)
        ->and(TrackingMode::ExemptWaiver->toSecoRegime())->toBe(SecoRegime::WaiverArt73a)
        ->and(TrackingMode::fromSecoRegime(SecoRegime::SimplifiedArt73b))->toBe(TrackingMode::SimplifiedDailyTotal)
        ->and(TrackingMode::fromSecoRegime(SecoRegime::WaiverArt73a))->toBe(TrackingMode::ExemptWaiver)
        ->and(TrackingMode::fromSecoRegime(null))->toBe(TrackingMode::StandardDetailed);
});

it('enforces the minimum 5-year statutory retention lock (Art. 46 LL / Art. 73 OLL 1)', function (): void {
    $retention = new RetentionPolicyService;
    $now = CarbonImmutable::parse('2027-06-15', 'UTC');

    expect($retention->effectiveRetentionYears(null))->toBe(5)
        ->and($retention->effectiveRetentionYears(2))->toBe(5)
        ->and($retention->effectiveRetentionYears(10))->toBe(10)
        ->and($retention->isProtected(CarbonImmutable::parse('2024-01-01', 'UTC'), $now))->toBeTrue()
        ->and($retention->isProtected(CarbonImmutable::parse('2022-06-15', 'UTC'), $now))->toBeFalse();

    expect(static fn () => $retention->guardDeletable(CarbonImmutable::parse('2024-01-01', 'UTC'), $now))
        ->toThrow(AttendanceException::class);

    // Records older than 5 years pass without throwing.
    $retention->guardDeletable(CarbonImmutable::parse('2020-01-01', 'UTC'), $now);
    expect(true)->toBeTrue();
});

it('computes longest consecutive weekly rest in a 7-day rolling window (D.Lgs. 66/2003 Art. 9)', function (): void {
    $calculator = new WeeklyRestCalculator;

    // 7 consecutive daily shifts (08:00-17:00): every gap is 15h (900m) < 35h (2100m).
    $sevenConsecutive = [];
    for ($d = 18; $d <= 24; $d++) {
        $sevenConsecutive[] = [
            'start' => CarbonImmutable::parse("2027-01-{$d} 07:00:00", 'UTC'),
            'end' => CarbonImmutable::parse("2027-01-{$d} 16:00:00", 'UTC'),
        ];
    }

    $maxRestSevenDays = $calculator->maxConsecutiveRestMinutes(
        $sevenConsecutive,
        CarbonImmutable::parse('2027-01-24 16:00:00', 'UTC'),
    );

    // 5 shifts Mon-Fri: trailing/leading rest in 7-day window is >= 35h (2100m).
    $fiveDays = array_slice($sevenConsecutive, 0, 5);
    $maxRestFiveDays = $calculator->maxConsecutiveRestMinutes(
        $fiveDays,
        CarbonImmutable::parse('2027-01-22 16:00:00', 'UTC'),
    );

    expect($maxRestSevenDays)->toBe(900)
        ->and($maxRestFiveDays)->toBeGreaterThanOrEqual(ItalianLaborComplianceEvaluator::WEEKLY_REST_MINUTES);
});

it('flags Italian D.Lgs. 66/2003 Art. 4 (48h avg), Art. 5 (annual cap), Art. 7 (11h rest), and Art. 9 (35h weekly rest)', function (): void {
    $evaluator = new ItalianLaborComplianceEvaluator(new FrontierTeleworkMonitor);

    $verdict = $evaluator->evaluate(new LaborInput(
        jurisdiction: Jurisdiction::Italy,
        regime: null,
        workDate: CarbonImmutable::parse('2027-01-24', 'UTC'),
        workMode: WorkMode::OnSiteOffice,
        workedMinutes: 600,
        breakMinutes: 30,
        firstInAt: CarbonImmutable::parse('2027-01-24 06:00:00', 'UTC'),
        lastOutAt: CarbonImmutable::parse('2027-01-24 16:30:00', 'UTC'),
        previousShiftEndAt: CarbonImmutable::parse('2027-01-23 22:00:00', 'UTC'), // only 8h rest (< 11h)
        missingClockOut: false,
        weekMinutesBefore: 2400, // all 600m today are overtime
        rollingWindowMinutesBefore: 50000, // > 48h weekly average across 120d
        weeklyContractualMinutes: 2400,
        swissMaxWeeklyLegalMinutes: 2700,
        autoDeductMandatoryBreak: false,
        mealVoucherEligible: true,
        mealVoucherMinWorkedMinutes: 360,
        crossBorderCommuter: false,
        teleworkMaxPercentage: 25.0,
        teleworkDaysYtd: 0,
        workingDaysYtd: 10,
        outsideGeofence: false,
        ytdOvertimeMinutesBefore: 14700, // 14700 + 600 = 15300 > 15000 (250h cap)
        annualOvertimeCapMinutes: 15000,
        maxConsecutiveRestMinutesLast7Days: 900, // 15h < 35h
    ));

    $codes = array_map(static fn ($a): string => $a->code->value, $verdict->anomalies);

    expect($codes)->toContain(AnomalyCode::ItDlgs66Rest11hViolation->value)
        ->toContain(AnomalyCode::ItDlgs66Weekly48hAvgExceeded->value)
        ->toContain(AnomalyCode::ItDlgs66AnnualOvertimeCapExceeded->value)
        ->toContain(AnomalyCode::ItDlgs66WeeklyRest35hViolation->value);
});
