<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\SolarOm\Application\Services\ThermographyReportParser;
use Modules\SolarOm\Domain\Enums\ComplianceStatus;
use Modules\SolarOm\Domain\Enums\DefectType;
use Modules\SolarOm\Domain\Enums\IecClass;
use Modules\SolarOm\Domain\Enums\WorkOrderPriority;
use Modules\SolarOm\Domain\Enums\WorkOrderType;
use Modules\SolarOm\Domain\Services\ComplianceCalendar;
use Modules\SolarOm\Domain\Services\ThermographyClassifier;
use Modules\SolarOm\Domain\Services\WashingCertifier;
use Modules\SolarOm\Exceptions\SolarOmException;

$asOf = static fn (): CarbonImmutable => CarbonImmutable::parse('2026-11-28');

it('recurs the SPI relay test five years after the last completion or the commissioning', function () use ($asOf): void {
    $calendar = new ComplianceCalendar;
    $rule = ['country' => 'IT', 'every_years' => 5];

    expect($calendar->nextDue($rule, null, CarbonImmutable::parse('2022-03-15'), $asOf())->toDateString())->toBe('2027-03-15')
        ->and($calendar->nextDue($rule, CarbonImmutable::parse('2024-06-01'), CarbonImmutable::parse('2022-03-15'), $asOf())->toDateString())->toBe('2029-06-01')
        ->and($calendar->nextDue(['country' => 'IT', 'every_years' => 3], null, CarbonImmutable::parse('2022-04-12'), $asOf())->toDateString())->toBe('2025-04-12');
});

it('falls the ADM declaration on 31 March and the licence fee on 16 December of each year', function () use ($asOf): void {
    $calendar = new ComplianceCalendar;
    $declaration = ['country' => 'IT', 'annual' => '03-31'];
    $fee = ['country' => 'IT', 'annual' => '12-16'];

    expect($calendar->nextDue($declaration, null, null, $asOf())->toDateString())->toBe('2026-03-31')
        ->and($calendar->nextDue($declaration, CarbonImmutable::parse('2026-02-10'), null, $asOf())->toDateString())->toBe('2027-03-31')
        ->and($calendar->nextDue($declaration, CarbonImmutable::parse('2025-04-02'), null, $asOf())->toDateString())->toBe('2027-03-31')
        ->and($calendar->nextDue($fee, null, null, $asOf())->toDateString())->toBe('2026-12-16');
});

it('opens the next cycle after a completion without skipping a year when the declaration was late', function (): void {
    $calendar = new ComplianceCalendar;
    $declaration = ['country' => 'IT', 'annual' => '03-31'];

    expect($calendar->nextAfterCompletion($declaration, CarbonImmutable::parse('2026-03-31'), CarbonImmutable::parse('2026-04-17'))->toDateString())->toBe('2027-03-31')
        ->and($calendar->nextAfterCompletion($declaration, CarbonImmutable::parse('2026-03-31'), CarbonImmutable::parse('2026-02-10'))->toDateString())->toBe('2027-03-31')
        ->and($calendar->nextAfterCompletion($declaration, CarbonImmutable::parse('2024-03-31'), CarbonImmutable::parse('2026-11-01'))->toDateString())->toBe('2027-03-31')
        ->and($calendar->nextAfterCompletion(['country' => 'IT', 'every_years' => 5], CarbonImmutable::parse('2026-01-01'), CarbonImmutable::parse('2026-06-10'))->toDateString())->toBe('2031-06-10');
});

it('grades an obligation overdue, expiring soon, compliant or submitted and counts the days left', function () use ($asOf): void {
    $calendar = new ComplianceCalendar;

    expect($calendar->status(CarbonImmutable::parse('2026-03-31'), false, $asOf(), 60))->toBe(ComplianceStatus::Overdue)
        ->and($calendar->status(CarbonImmutable::parse('2026-12-16'), false, $asOf(), 60))->toBe(ComplianceStatus::ExpiringSoon)
        ->and($calendar->status(CarbonImmutable::parse('2027-03-31'), false, $asOf(), 60))->toBe(ComplianceStatus::Compliant)
        ->and($calendar->status(CarbonImmutable::parse('2026-03-31'), true, $asOf(), 60))->toBe(ComplianceStatus::Submitted)
        ->and($calendar->daysLeft(CarbonImmutable::parse('2026-12-16'), $asOf()))->toBe(18)
        ->and($calendar->daysLeft(CarbonImmutable::parse('2026-03-31'), $asOf()))->toBe(-242);
});

it('applies the ADM rules only to Italian plants with the officina elettrica licence and the Swiss rules to Swiss plants', function (): void {
    $calendar = new ComplianceCalendar;
    $adm = ['country' => 'IT', 'every_years' => 3, 'needs_officina_elettrica' => true];
    $spi = ['country' => 'IT', 'every_years' => 5];
    $oibt = ['country' => 'CH', 'every_years' => 5];

    expect($calendar->applies($adm, 'IT', true))->toBeTrue()
        ->and($calendar->applies($adm, 'IT', false))->toBeFalse()
        ->and($calendar->applies($spi, 'IT', false))->toBeTrue()
        ->and($calendar->applies($spi, 'CH', true))->toBeFalse()
        ->and($calendar->applies($oibt, 'CH', false))->toBeTrue();
});

it('classifies a thermal anomaly by its temperature difference', function (): void {
    $classifier = new ThermographyClassifier;

    expect($classifier->severity(DefectType::HotSpotDeltaTGt20c, 25.0))->toBe(IecClass::IecClass3)
        ->and($classifier->severity(DefectType::HotSpotDeltaTGt20c, 15.0))->toBe(IecClass::IecClass2)
        ->and($classifier->severity(DefectType::PidPotentialInducedDegradation, 5.0))->toBe(IecClass::IecClass1)
        ->and($classifier->severity(DefectType::PidPotentialInducedDegradation, null))->toBe(IecClass::IecClass2)
        ->and($classifier->severity(DefectType::OpenString, null))->toBe(IecClass::IecClass3)
        ->and($classifier->severity(DefectType::BrokenGlassDelaminationSnailTrails, 2.0))->toBe(IecClass::IecClass3)
        ->and($classifier->needsWorkOrder(IecClass::IecClass1))->toBeFalse()
        ->and($classifier->needsWorkOrder(IecClass::IecClass2))->toBeTrue();
});

it('maps the defect to its replacement work order, priority and warranty claim', function (): void {
    $classifier = new ThermographyClassifier;

    expect($classifier->workOrderType(DefectType::BypassDiodeShortOpenSubstring))->toBe(WorkOrderType::BypassDiodeReplacement)
        ->and($classifier->workOrderType(DefectType::JunctionBoxOverheating))->toBe(WorkOrderType::JunctionBoxRepair)
        ->and($classifier->workOrderType(DefectType::OpenString))->toBe(WorkOrderType::StringInspection)
        ->and($classifier->workOrderType(DefectType::HotSpotDeltaTGt20c))->toBe(WorkOrderType::ModuleReplacement)
        ->and($classifier->priority(IecClass::IecClass3, DefectType::JunctionBoxOverheating))->toBe(WorkOrderPriority::Critical)
        ->and($classifier->priority(IecClass::IecClass3, DefectType::BypassDiodeShortOpenSubstring))->toBe(WorkOrderPriority::High)
        ->and($classifier->priority(IecClass::IecClass2, DefectType::HotSpotDeltaTGt20c))->toBe(WorkOrderPriority::Normal)
        ->and($classifier->isWarrantyClaimable(DefectType::OpenString))->toBeFalse()
        ->and($classifier->isWarrantyClaimable(DefectType::HotSpotDeltaTGt20c))->toBeTrue();
});

it('guarantees the nameplate Pmax under a linear degradation floored at the end-of-warranty value', function () use ($asOf): void {
    $classifier = new ThermographyClassifier;

    expect($classifier->guaranteedPmaxWp(550.0, 4.0, 25))->toBe(537.9)
        ->and($classifier->guaranteedPmaxWp(550.0, 30.0, 25))->toBe(480.7)
        ->and($classifier->ageYears(CarbonImmutable::parse('2022-03-15'), $asOf()))->toBe(4.71)
        ->and($classifier->ageYears(null, $asOf()))->toBe(0.0);
});

it('verifies a washing by the 7 day pre against post performance ratio and prices the recovery', function (): void {
    $certifier = new WashingCertifier;
    $result = $certifier->verify([78.0, 78.0, 78.0], [83.0, 83.0, 83.0], [5.0, 5.0, 5.0], 1000.0, 0.1, 100.0, 30);

    expect($result['gain_percent'])->toBe(6.41)
        ->and($result['pr_pre'])->toBe(78.0)
        ->and($result['pr_post'])->toBe(83.0)
        ->and($result['recovered_kwh_per_day'])->toBe(250.0)
        ->and($result['recovered_kwh'])->toBe(7500.0)
        ->and($result['payback_days'])->toBe(4.0)
        ->and($certifier->verify([], [83.0], [5.0], 1000.0, 0.1, 100.0, 30)['enough_data'])->toBeFalse();
});

it('checks the demineralised water conductivity against the limit', function (): void {
    $certifier = new WashingCertifier;

    expect($certifier->waterQualityOk(12.5, 50.0))->toBeTrue()
        ->and($certifier->waterQualityOk(60.0, 50.0))->toBeFalse()
        ->and($certifier->waterQualityOk(null, 50.0))->toBeNull();
});

it('parses a radiometric CSV with semicolons and converts the numbers', function (): void {
    $csv = "string_code;table_code;module_position_number;serial_number;defect_type;max_temp_c;delta_t_c;latitude;longitude\nINV-01-M1-S1;T-01-A;13;;hot_spot_delta_t_gt_20c;71.5;24.5;41.2;14.5\nINV-01-M1-S2;;;SN-9;open_string;;;;\n";
    $rows = (new ThermographyReportParser)->parse(null, $csv);

    expect($rows)->toHaveCount(2)
        ->and($rows[0]['module_position_number'])->toBe(13)
        ->and($rows[0]['delta_t_c'])->toBe(24.5)
        ->and($rows[0]['serial_number'])->toBeNull()
        ->and($rows[1]['serial_number'])->toBe('SN-9')
        ->and($rows[1]['delta_t_c'])->toBeNull()
        ->and($rows[1]['defect_type'])->toBe('open_string');
});

it('refuses an empty report and an unknown defect type with the row', function (): void {
    $parser = new ThermographyReportParser;

    expect(fn () => $parser->parse(null, '  '))->toThrow(SolarOmException::class)
        ->and(fn () => $parser->parse([['defect_type' => 'ok'], ['defect_type' => 'melted']], null))->toThrow(SolarOmException::class);

    try {
        $parser->parse([['defect_type' => 'open_string'], ['defect_type' => 'melted']], null);
    } catch (SolarOmException $exception) {
        expect($exception->errorCode())->toBe('thermography_defect_type_invalid')->and($exception->context())->toBe(['row' => 2, 'value' => 'melted']);
    }
});
