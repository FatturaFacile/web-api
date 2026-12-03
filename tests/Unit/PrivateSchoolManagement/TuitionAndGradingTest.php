<?php

declare(strict_types=1);

use Modules\PrivateSchoolManagement\Services\GradingScaleService;
use Modules\PrivateSchoolManagement\Services\TuitionCalculationService;

it('calculates net annual tuition and Italian virtual stamp duty above 77.47 EUR', function (): void {
    $service = new TuitionCalculationService;

    $net = $service->calculateNetAnnualTotalCents(1000000, 100000, 50000, 200000, 50000);
    expect($net)->toBe(1100000);

    expect($service->computeStampDutyCents(7747, 'IT'))->toBe(0);
    expect($service->computeStampDutyCents(7748, 'IT'))->toBe(200);
    expect($service->computeStampDutyCents(50000, 'CH'))->toBe(0);

    expect($service->resolveVatExemptionCode('IT'))->toBe('IT_ART10_N20');
    expect($service->resolveVatExemptionCode('CH'))->toBe('CH_ART21_LIVA');
});

it('normalizes grades across IT, CH, IB, and A-Level scales and computes weighted averages', function (): void {
    $grading = new GradingScaleService;

    expect($grading->normalizeScore('it_decimal', '8.5'))->toBe(8.5);
    expect($grading->normalizeScore('ch_half_point', '5.5'))->toBe(5.5);
    expect($grading->normalizeScore('ib_diploma', '7'))->toBe(7.0);
    expect($grading->normalizeScore('a_level', 'A*'))->toBe(100.0);

    $avg = $grading->calculateWeightedAverage([
        ['numeric_score' => 8.0, 'weight' => 2.0],
        ['numeric_score' => 6.0, 'weight' => 1.0],
    ]);
    expect($avg)->toBe(7.33);
});
