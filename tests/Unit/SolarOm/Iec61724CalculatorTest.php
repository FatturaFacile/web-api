<?php

declare(strict_types=1);

use Modules\SolarOm\Domain\Services\Iec61724Calculator;

it('corrects the power for the module temperature against 25 degrees with the Pmax coefficient', function (): void {
    $calculator = new Iec61724Calculator;

    expect($calculator->temperatureFactor(45.0, -0.35))->toEqualWithDelta(0.93, 0.00001)
        ->and($calculator->temperatureFactor(25.0, -0.35))->toBe(1.0)
        ->and($calculator->temperatureFactor(null, -0.35))->toBe(1.0)
        ->and($calculator->temperatureFactor(5.0, -0.35))->toEqualWithDelta(1.07, 0.00001);
});

it('computes the IEC 61724-1 performance ratio as energy over nominal power times irradiation', function (): void {
    $calculator = new Iec61724Calculator;

    expect($calculator->referenceEnergy(1000.0, 5.0))->toBe(5000.0)
        ->and($calculator->performanceRatio(4100.0, 1000.0, 5.0))->toEqualWithDelta(82.0, 0.0001)
        ->and($calculator->performanceRatio(4100.0, 1000.0, 0.0))->toBeNull()
        ->and($calculator->expectedEnergy(1000.0, 5.0, 82.0))->toEqualWithDelta(4100.0, 0.0001);
});

it('divides the temperature corrected performance ratio by the temperature factor', function (): void {
    $calculator = new Iec61724Calculator;
    $corrected = $calculator->correctedPerformanceRatio(4100.0, 1000.0, 5.0, 0.93);

    expect($corrected)->toEqualWithDelta(88.172, 0.001)->and($corrected)->toBeGreaterThan((float) $calculator->performanceRatio(4100.0, 1000.0, 5.0));
});

it('counts the contractual availability over the sunlight hours without DSO curtailment and force majeure', function (): void {
    $calculator = new Iec61724Calculator;

    expect($calculator->availability(8.0, 0.5, 1.0, 0.5))->toBe(['contractual_hours' => 6.5, 'available_hours' => 6.0, 'availability_percent' => 92.308])
        ->and($calculator->availability(0.0, 0.0, 0.0, 0.0)['availability_percent'])->toBeNull()
        ->and($calculator->availability(4.0, 10.0, 0.0, 0.0))->toBe(['contractual_hours' => 4.0, 'available_hours' => 0.0, 'availability_percent' => 0.0])
        ->and($calculator->availability(8.0, 0.0, 8.0, 0.0)['availability_percent'])->toBeNull();
});

it('does not charge a curtailed share of the day to the plant as lost production', function (): void {
    $calculator = new Iec61724Calculator;

    expect($calculator->lostProduction(5000.0, 4000.0, 8.0, 2.0, 0.0))->toBe(0.0)
        ->and($calculator->lostProduction(5000.0, 3000.0, 8.0, 2.0, 0.0))->toBe(750.0)
        ->and($calculator->lostProduction(5000.0, 3000.0, 8.0, 0.0, 0.0))->toBe(2000.0)
        ->and($calculator->lostProduction(5000.0, 3000.0, 0.0, 0.0, 0.0))->toBe(2000.0);
});

it('settles the SLA with liquidated damages below the guarantee and a bonus above it', function (): void {
    $calculator = new Iec61724Calculator;

    expect($calculator->settleSla(97.0, 98.5, 100000.0, 0.1, 1.0, 0.5))->toBe(['kind' => 'penalty', 'points' => 1.5, 'amount' => 150.0])
        ->and($calculator->settleSla(97.0, 98.5, 100000.0, 0.1, 2.0, 0.5)['amount'])->toBe(300.0)
        ->and($calculator->settleSla(99.5, 98.5, 100000.0, 0.1, 1.0, 0.5))->toBe(['kind' => 'bonus', 'points' => 1.0, 'amount' => 50.0])
        ->and($calculator->settleSla(99.5, 98.5, 100000.0, 0.1, 1.0, 0.5, 99.0))->toBe(['kind' => 'bonus', 'points' => 0.5, 'amount' => 25.0])
        ->and($calculator->settleSla(98.5, 98.5, 100000.0, 0.1, 1.0, 0.5)['kind'])->toBe('none')
        ->and($calculator->settleSla(null, 98.5, 100000.0, 0.1, 1.0, 0.5)['kind'])->toBe('none');
});
