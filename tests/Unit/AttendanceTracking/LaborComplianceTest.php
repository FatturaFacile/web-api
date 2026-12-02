<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Contracts\LaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Enums\AnomalyCode;
use Modules\AttendanceTracking\Domain\Enums\AnomalySeverity;
use Modules\AttendanceTracking\Domain\Enums\ComplianceStatus;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Services\FrontierTeleworkMonitor;
use Modules\AttendanceTracking\Domain\Services\ItalianLaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Services\LaborComplianceResolver;
use Modules\AttendanceTracking\Domain\Services\OvertimeSplitter;
use Modules\AttendanceTracking\Domain\Services\SwissLaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborInput;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborVerdict;

/**
 * @param  array<string, mixed>  $overrides  named arguments of LaborInput
 */
function atLaborInput(array $overrides = []): LaborInput
{
    return new LaborInput(...array_merge([
        'jurisdiction' => Jurisdiction::Switzerland,
        'regime' => SecoRegime::FullArt73,
        'workDate' => CarbonImmutable::parse('2027-01-19', 'UTC'),
        'workMode' => WorkMode::OnSiteOffice,
        'workedMinutes' => 480,
        'breakMinutes' => 60,
        'firstInAt' => CarbonImmutable::parse('2027-01-19 07:00:00', 'UTC'),
        'lastOutAt' => CarbonImmutable::parse('2027-01-19 16:00:00', 'UTC'),
        'previousShiftEndAt' => CarbonImmutable::parse('2027-01-18 16:00:00', 'UTC'),
        'missingClockOut' => false,
        'weekMinutesBefore' => 0,
        'rollingWindowMinutesBefore' => 0,
        'weeklyContractualMinutes' => 2520,
        'swissMaxWeeklyLegalMinutes' => 2700,
        'autoDeductMandatoryBreak' => false,
        'mealVoucherEligible' => false,
        'mealVoucherMinWorkedMinutes' => 360,
        'crossBorderCommuter' => false,
        'teleworkMaxPercentage' => 25.0,
        'teleworkDaysYtd' => 0,
        'workingDaysYtd' => 1,
        'outsideGeofence' => false,
    ], $overrides));
}

/**
 * @return list<string>
 */
function atCodes(LaborVerdict $verdict): array
{
    return array_map(static fn ($anomaly): string => $anomaly->code->value, $verdict->anomalies);
}

function atSwiss(): SwissLaborComplianceEvaluator
{
    return new SwissLaborComplianceEvaluator(new FrontierTeleworkMonitor);
}

function atItalian(): ItalianLaborComplianceEvaluator
{
    return new ItalianLaborComplianceEvaluator(new FrontierTeleworkMonitor);
}

test('the Swiss mandatory break follows art. 15 ArG at every threshold', function (): void {
    foreach ([[0, 0], [330, 0], [331, 15], [420, 15], [421, 30], [540, 30], [541, 60], [720, 60]] as [$worked, $required]) {
        expect(SwissLaborComplianceEvaluator::requiredBreakMinutes($worked))->toBe($required, "worked {$worked}");
    }
});

test('a Swiss day with too short a break is a violation with the numbers of the shortfall', function (): void {
    $verdict = atSwiss()->evaluate(atLaborInput(['workedMinutes' => 480, 'breakMinutes' => 20]));

    expect(atCodes($verdict))->toBe([AnomalyCode::ChArgArt15BreakShortfall->value])
        ->and($verdict->status())->toBe(ComplianceStatus::Violation)
        ->and($verdict->requiredBreakMinutes)->toBe(30)
        ->and($verdict->anomalies[0]->params)->toMatchArray(['required_minutes' => 30, 'recorded_minutes' => 20, 'shortfall_minutes' => 10]);

    expect(atCodes(atSwiss()->evaluate(atLaborInput(['workedMinutes' => 480, 'breakMinutes' => 30]))))->toBe([]);
});

test('the missing mandatory break is deducted when the employee profile says so and the finding becomes a warning', function (): void {
    $verdict = atSwiss()->evaluate(atLaborInput(['workedMinutes' => 480, 'breakMinutes' => 0, 'autoDeductMandatoryBreak' => true]));

    expect($verdict->deductedBreakMinutes)->toBe(30)
        ->and($verdict->netWorkedMinutes)->toBe(450)
        ->and($verdict->anomalies[0]->severity)->toBe(AnomalySeverity::Warning)
        ->and($verdict->status())->toBe(ComplianceStatus::Warning);
});

test('the Swiss daily rest of 11 hours is checked between two shifts', function (): void {
    $short = atSwiss()->evaluate(atLaborInput([
        'previousShiftEndAt' => CarbonImmutable::parse('2027-01-18 22:00:00', 'UTC'),
        'firstInAt' => CarbonImmutable::parse('2027-01-19 06:59:00', 'UTC'),
    ]));
    $exact = atSwiss()->evaluate(atLaborInput([
        'previousShiftEndAt' => CarbonImmutable::parse('2027-01-18 20:00:00', 'UTC'),
        'firstInAt' => CarbonImmutable::parse('2027-01-19 07:00:00', 'UTC'),
    ]));

    expect(atCodes($short))->toBe([AnomalyCode::ChArgDailyRestUnder11h->value])
        ->and($short->anomalies[0]->params)->toMatchArray(['rest_minutes' => 539, 'required_minutes' => 660])
        ->and(atCodes($exact))->toBe([]);
});

test('Ueberstunden and Ueberzeit are split by the contractual week and the legal cap', function (): void {
    $verdict = atSwiss()->evaluate(atLaborInput(['workedMinutes' => 600, 'breakMinutes' => 60, 'weekMinutesBefore' => 2500]));

    // Week total 3100: 180 above the contract (2520) up to the cap (2700) are Ueberstunden, 400 above the cap are Ueberzeit.
    expect($verdict->ueberstundenMinutes)->toBe(180)
        ->and($verdict->ueberzeitMinutes)->toBe(400)
        ->and(atCodes($verdict))->toContain(AnomalyCode::ChArgWeeklyMaxExceeded->value)
        ->and($verdict->status())->toBe(ComplianceStatus::Violation);
});

test('a week of 50 hours for the sectors with the higher legal cap raises no weekly finding', function (): void {
    $verdict = atSwiss()->evaluate(atLaborInput(['workedMinutes' => 480, 'weekMinutesBefore' => 2400, 'swissMaxWeeklyLegalMinutes' => 3000, 'weeklyContractualMinutes' => 2400]));

    expect(atCodes($verdict))->toBe([])->and($verdict->ueberstundenMinutes)->toBe(480)->and($verdict->ueberzeitMinutes)->toBe(0);
});

test('the simplified recording of art. 73b judges the weekly cap but never the breaks or the rest', function (): void {
    $verdict = atSwiss()->evaluate(atLaborInput([
        'regime' => SecoRegime::SimplifiedArt73b, 'workedMinutes' => 600, 'breakMinutes' => 0, 'firstInAt' => null, 'lastOutAt' => null, 'previousShiftEndAt' => null, 'weekMinutesBefore' => 2400,
    ]));

    expect(atCodes($verdict))->toBe([AnomalyCode::ChArgWeeklyMaxExceeded->value])->and($verdict->requiredBreakMinutes)->toBe(60);
});

test('the waiver of art. 73a keeps no hours judgement but still reports the telework quota', function (): void {
    $quiet = atSwiss()->evaluate(atLaborInput(['regime' => SecoRegime::WaiverArt73a, 'workedMinutes' => 900, 'breakMinutes' => 0, 'weekMinutesBefore' => 3000]));
    $remote = atSwiss()->evaluate(atLaborInput([
        'regime' => SecoRegime::WaiverArt73a, 'crossBorderCommuter' => true, 'workMode' => WorkMode::RemoteSmartWorking, 'teleworkDaysYtd' => 8, 'workingDaysYtd' => 20,
    ]));

    expect(atCodes($quiet))->toBe([])->and($quiet->ueberstundenMinutes)->toBe(0)->and($quiet->ueberzeitMinutes)->toBe(0)
        ->and(atCodes($remote))->toBe([AnomalyCode::FrontaliereTelework25PctThresholdWarning->value]);
});

test('a shift without a clock out and a punch outside the geofence are warnings', function (): void {
    $verdict = atSwiss()->evaluate(atLaborInput(['missingClockOut' => true, 'outsideGeofence' => true, 'lastOutAt' => null]));

    expect(atCodes($verdict))->toBe([AnomalyCode::MissingClockOut->value, AnomalyCode::OutsideGeofence->value])
        ->and($verdict->status())->toBe(ComplianceStatus::Warning)
        ->and(AnomalyCode::MissingClockOut->needsReview())->toBeTrue()
        ->and(AnomalyCode::ChArgWeeklyMaxExceeded->needsReview())->toBeFalse();
});

test('the Italian break of 10 minutes is due above six hours', function (): void {
    $italian = static fn (array $overrides): LaborVerdict => atItalian()->evaluate(atLaborInput(['jurisdiction' => Jurisdiction::Italy, 'regime' => null] + $overrides));

    expect(atCodes($italian(['workedMinutes' => 360, 'breakMinutes' => 0])))->toBe([])
        ->and(atCodes($italian(['workedMinutes' => 361, 'breakMinutes' => 0])))->toBe([AnomalyCode::ItDlgs66Break6hMissing->value])
        ->and(atCodes($italian(['workedMinutes' => 480, 'breakMinutes' => 10])))->toBe([])
        ->and($italian(['workedMinutes' => 361, 'breakMinutes' => 0, 'autoDeductMandatoryBreak' => true])->deductedBreakMinutes)->toBe(10);
});

test('the Italian daily rest of 11 consecutive hours is a violation when shorter', function (): void {
    $verdict = atItalian()->evaluate(atLaborInput([
        'jurisdiction' => Jurisdiction::Italy, 'regime' => null,
        'previousShiftEndAt' => CarbonImmutable::parse('2027-01-18 21:00:00', 'UTC'), 'firstInAt' => CarbonImmutable::parse('2027-01-19 07:00:00', 'UTC'),
    ]));

    expect(atCodes($verdict))->toBe([AnomalyCode::ItDlgs66Rest11hViolation->value])->and($verdict->anomalies[0]->params)->toMatchArray(['rest_minutes' => 600]);
});

test('the Italian average week of 48 hours is measured over the four month reference period', function (): void {
    $italian = static fn (int $rolling): LaborVerdict => atItalian()->evaluate(atLaborInput(['jurisdiction' => Jurisdiction::Italy, 'regime' => null, 'rollingWindowMinutesBefore' => $rolling]));

    // (50000 + 480) minutes over 120 days = 2945 minutes a week on average (rounded): above 2880.
    expect(atCodes($italian(50000)))->toBe([AnomalyCode::ItDlgs66Weekly48hAvgExceeded->value])
        ->and($italian(50000)->anomalies[0]->params)->toMatchArray(['average_weekly_minutes' => 2945, 'maximum_minutes' => 2880])
        ->and(atCodes($italian(40000)))->toBe([]);
});

test('the Italian overtime is what exceeds the contractual week', function (): void {
    $verdict = atItalian()->evaluate(atLaborInput(['jurisdiction' => Jurisdiction::Italy, 'regime' => null, 'weekMinutesBefore' => 2300, 'weeklyContractualMinutes' => 2400, 'workedMinutes' => 480]));

    expect($verdict->italianOvertimeMinutes)->toBe(380)->and($verdict->ueberstundenMinutes)->toBe(0)->and($verdict->ueberzeitMinutes)->toBe(0);
});

test('the meal voucher needs the entitlement, enough worked time and a day away from home', function (): void {
    $italian = static fn (array $overrides): bool => atItalian()->evaluate(atLaborInput(array_merge(['jurisdiction' => Jurisdiction::Italy, 'regime' => null, 'mealVoucherEligible' => true], $overrides)))->mealVoucherEligible;

    expect($italian(['workedMinutes' => 400, 'breakMinutes' => 30]))->toBeTrue()
        ->and($italian(['workedMinutes' => 359, 'breakMinutes' => 30]))->toBeFalse()
        ->and($italian(['workedMinutes' => 480, 'breakMinutes' => 30, 'workMode' => WorkMode::RemoteSmartWorking]))->toBeFalse()
        ->and($italian(['workedMinutes' => 480, 'breakMinutes' => 30, 'workMode' => WorkMode::FieldClientSite]))->toBeTrue()
        ->and($italian(['workedMinutes' => 480, 'breakMinutes' => 30, 'mealVoucherEligible' => false]))->toBeFalse();
});

test('the cross-border telework quota warns from 20 percent and reports a violation above 25 percent', function (): void {
    $monitor = new FrontierTeleworkMonitor;
    $remote = static fn (int $telework, int $working, array $overrides = []): ?string => $monitor->check(atLaborInput(array_merge([
        'crossBorderCommuter' => true, 'workMode' => WorkMode::RemoteSmartWorking, 'teleworkDaysYtd' => $telework, 'workingDaysYtd' => $working,
    ], $overrides)))?->severity->value;

    expect($remote(3, 20))->toBeNull()
        ->and($remote(4, 20))->toBe('warning')
        ->and($remote(5, 20))->toBe('warning')
        ->and($remote(6, 20))->toBe('violation')
        ->and($remote(9, 9))->toBeNull('too few working days to read a ratio')
        ->and($remote(8, 20, ['crossBorderCommuter' => false]))->toBeNull()
        ->and($remote(8, 20, ['workMode' => WorkMode::OnSiteOffice]))->toBeNull()
        ->and($remote(6, 20, ['teleworkMaxPercentage' => 40.0]))->toBeNull('a 40 percent quota warns only from 32 percent')
        ->and($remote(7, 20, ['teleworkMaxPercentage' => 40.0]))->toBe('warning');
});

test('the overtime splitter makes the days add up to the weekly figures in any order', function (): void {
    $days = [480, 600, 600, 600, 600];
    $before = 0;
    $contractual = 0;
    $statutory = 0;
    $italian = 0;

    foreach ($days as $minutes) {
        [$c, $s] = OvertimeSplitter::swiss($before, $minutes, 2400, 2700);
        $contractual += $c;
        $statutory += $s;
        $italian += OvertimeSplitter::italian($before, $minutes, 2400);
        $before += $minutes;
    }

    // The week adds up to 2880 minutes: 300 above the contract up to the cap of 2700, 180 above the cap; 480 above the Italian contractual week.
    expect($contractual)->toBe(300)->and($statutory)->toBe(180)->and($italian)->toBe(480);
});

test('the resolver gives every jurisdiction its evaluator', function (): void {
    $monitor = new FrontierTeleworkMonitor;
    $resolver = new LaborComplianceResolver([new SwissLaborComplianceEvaluator($monitor), new ItalianLaborComplianceEvaluator($monitor)]);

    expect($resolver->for(Jurisdiction::Switzerland))->toBeInstanceOf(SwissLaborComplianceEvaluator::class)
        ->and($resolver->for(Jurisdiction::Italy))->toBeInstanceOf(ItalianLaborComplianceEvaluator::class);
});

test('a stricter evaluator tagged after the default one is the one the resolver uses', function (): void {
    $monitor = new FrontierTeleworkMonitor;
    $stricter = new class implements LaborComplianceEvaluator
    {
        public function jurisdiction(): Jurisdiction
        {
            return Jurisdiction::Italy;
        }

        public function evaluate(LaborInput $input): LaborVerdict
        {
            return new LaborVerdict([], 0, 0, 0, 0, 0, 0, false);
        }
    };

    $resolver = new LaborComplianceResolver([new ItalianLaborComplianceEvaluator($monitor), $stricter]);

    expect($resolver->for(Jurisdiction::Italy))->toBe($stricter);
});

test('the waiver of art. 73a needs a salary above CHF 120,000', function (): void {
    expect(SecoRegime::WAIVER_MIN_ANNUAL_SALARY)->toBe(120000)
        ->and(SecoRegime::FullArt73->recordsPunches())->toBeTrue()
        ->and(SecoRegime::SimplifiedArt73b->recordsPunches())->toBeFalse()
        ->and(SecoRegime::SimplifiedArt73b->recordsDuration())->toBeTrue()
        ->and(SecoRegime::WaiverArt73a->recordsDuration())->toBeFalse();
});
