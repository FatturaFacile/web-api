<?php

declare(strict_types=1);

use Modules\DangerousGoods\Domain\Enums\QuantityBasis;
use Modules\DangerousGoods\Domain\Services\Adr1000PointsCalculator;

require_once __DIR__.'/DangerousGoodsUnitSupport.php';

test('category 0 triggers the full ADR with any quantity, even 0.01 kg', function (): void {
    $result = (new Adr1000PointsCalculator)->calculate([dgLine(['transportCategory' => 0, 'basis' => QuantityBasis::Kilograms, 'quantity' => 0.01])]);

    expect($result->requiresFullAdr)->toBeTrue()
        ->and($result->hasCategoryZero)->toBeTrue()
        ->and($result->isExempt())->toBeFalse()
        ->and($result->totalPoints)->toBe(0.0)
        ->and($result->requirements)->toBe(['ORANGE_PLATES', 'ADR_EQUIPMENT_KIT', 'WRITTEN_INSTRUCTIONS', 'DRIVER_CFP_ADR'])
        ->and(array_column($result->warnings, 'code'))->toContain('CATEGORY_ZERO_PRESENT', 'FULL_ADR_REQUIRED');
});

test('the multipliers of the categories are 50, 3, 1 and 0', function (): void {
    $calculator = new Adr1000PointsCalculator;

    expect($calculator->calculate([dgLine(['transportCategory' => 1, 'quantity' => 10.0])])->totalPoints)->toBe(500.0)
        ->and($calculator->calculate([dgLine(['transportCategory' => 2, 'quantity' => 100.0])])->totalPoints)->toBe(300.0)
        ->and($calculator->calculate([dgLine(['transportCategory' => 3, 'quantity' => 250.0])])->totalPoints)->toBe(250.0)
        ->and($calculator->calculate([dgLine(['transportCategory' => 4, 'quantity' => 100000.0])])->totalPoints)->toBe(0.0);
});

test('the limits of the exemption are 20 kg, 333 kg and 1000 kg of the categories 1, 2 and 3', function (): void {
    $calculator = new Adr1000PointsCalculator;

    expect($calculator->calculate([dgLine(['transportCategory' => 1, 'quantity' => 20.0])])->isExempt())->toBeTrue()
        ->and($calculator->calculate([dgLine(['transportCategory' => 1, 'quantity' => 21.0])])->isExempt())->toBeFalse()
        ->and($calculator->calculate([dgLine(['transportCategory' => 2, 'quantity' => 333.0])])->isExempt())->toBeTrue()
        ->and($calculator->calculate([dgLine(['transportCategory' => 2, 'quantity' => 334.0])])->isExempt())->toBeFalse()
        ->and($calculator->calculate([dgLine(['transportCategory' => 3, 'quantity' => 1000.0])])->isExempt())->toBeTrue()
        ->and($calculator->calculate([dgLine(['transportCategory' => 3, 'quantity' => 1001.0])])->isExempt())->toBeFalse();
});

test('exactly 1000 points is exempt and 1001 points requires the full ADR', function (): void {
    $calculator = new Adr1000PointsCalculator;

    $exact = $calculator->calculate([dgLine(['transportCategory' => 3, 'quantity' => 1000.0])]);
    $above = $calculator->calculate([dgLine(['transportCategory' => 3, 'quantity' => 1001.0])]);

    expect($exact->totalPoints)->toBe(1000.0)
        ->and($exact->requiresFullAdr)->toBeFalse()
        ->and($exact->requirements)->toBe([])
        ->and($above->totalPoints)->toBe(1001.0)
        ->and($above->requiresFullAdr)->toBeTrue();
});

test('the points of the lines of the transport unit are summed and broken down by category', function (): void {
    $result = (new Adr1000PointsCalculator)->calculate([
        dgLine(['key' => 'a', 'transportCategory' => 2, 'quantity' => 100.0]),
        dgLine(['key' => 'b', 'transportCategory' => 2, 'quantity' => 50.0]),
        dgLine(['key' => 'c', 'transportCategory' => 3, 'quantity' => 400.0]),
        dgLine(['key' => 'd', 'transportCategory' => 1, 'quantity' => 4.0]),
    ]);

    expect($result->totalPoints)->toBe(1050.0)
        ->and($result->requiresFullAdr)->toBeTrue()
        ->and($result->categoryBreakdown[2]['points'])->toBe(450.0)
        ->and($result->categoryBreakdown[2]['net_quantity'])->toBe(150.0)
        ->and($result->categoryBreakdown[2]['lines'])->toBe(2)
        ->and($result->categoryBreakdown[3]['points'])->toBe(400.0)
        ->and($result->categoryBreakdown[1]['multiplier'])->toBe(50)
        ->and($result->categoryBreakdown[1]['points'])->toBe(200.0)
        ->and($result->categoryBreakdown[0]['multiplier'])->toBeNull();
});

test('limited and excepted quantities stay out of the sum while their gross mass is tracked', function (): void {
    $result = (new Adr1000PointsCalculator)->calculate([
        dgLine(['key' => 'lq', 'transportCategory' => 1, 'quantity' => 500.0, 'isLimitedQuantity' => true]),
        dgLine(['key' => 'eq', 'transportCategory' => 1, 'quantity' => 100.0, 'isExceptedQuantity' => true]),
        dgLine(['key' => 'full', 'transportCategory' => 3, 'quantity' => 10.0]),
    ]);

    expect($result->totalPoints)->toBe(10.0)
        ->and($result->requiresFullAdr)->toBeFalse()
        ->and($result->limitedQuantityGrossKg)->toBe(600.0)
        ->and($result->limitedQuantityLimitExceeded)->toBeFalse()
        ->and(array_column($result->lines, 'exempted_quantity'))->toBe([true, true, false]);
});

test('more than 8 tonnes gross of limited quantities raises the alert and needs the orange plates', function (): void {
    $result = (new Adr1000PointsCalculator)->calculate([
        dgLine(['transportCategory' => 2, 'basis' => QuantityBasis::Kilograms, 'quantity' => 8001.0, 'isLimitedQuantity' => true]),
    ]);

    expect($result->limitedQuantityLimitExceeded)->toBeTrue()
        ->and($result->requiresFullAdr)->toBeFalse()
        ->and($result->requirements)->toBe(['ORANGE_PLATES'])
        ->and(array_column($result->warnings, 'code'))->toBe(['LQ_GROSS_MASS_EXCEEDED']);

    $atLimit = (new Adr1000PointsCalculator)->calculate([dgLine(['basis' => QuantityBasis::Kilograms, 'quantity' => 8000.0, 'isLimitedQuantity' => true])]);

    expect($atLimit->limitedQuantityLimitExceeded)->toBeFalse();
});

test('litres convert to kilograms with the density and kilograms to litres', function (): void {
    $calculator = new Adr1000PointsCalculator;

    // 100 pieces of 5 L of a 1.2 kg/L paint measured in kilograms: 600 kg.
    $massBasis = dgLine(['basis' => QuantityBasis::Kilograms, 'quantity' => 100.0, 'contentPerUnit' => 5.0, 'contentUnit' => QuantityBasis::Litres, 'densityKgL' => 1.2, 'transportCategory' => 3]);
    // 60 kg of a 0.8 kg/L liquid measured in litres: 75 L.
    $volumeBasis = dgLine(['basis' => QuantityBasis::Litres, 'quantity' => 60.0, 'contentPerUnit' => 1.0, 'contentUnit' => QuantityBasis::Kilograms, 'densityKgL' => 0.8, 'transportCategory' => 3]);

    expect($massBasis->netQuantity())->toBe(600.0)
        ->and($volumeBasis->netQuantity())->toBe(75.0)
        ->and($calculator->calculate([$massBasis])->totalPoints)->toBe(600.0)
        ->and($calculator->calculate([$volumeBasis])->totalPoints)->toBe(75.0);
});

test('a conversion without density counts one litre as one kilogram and warns', function (): void {
    $line = dgLine(['basis' => QuantityBasis::Kilograms, 'quantity' => 10.0, 'contentUnit' => QuantityBasis::Litres, 'densityKgL' => null, 'transportCategory' => 3]);
    $result = (new Adr1000PointsCalculator)->calculate([$line]);

    expect($line->needsDensity())->toBeTrue()
        ->and($result->totalPoints)->toBe(10.0)
        ->and(array_column($result->warnings, 'code'))->toBe(['DENSITY_MISSING']);
});

test('the articles of class 1 count their net explosive mass', function (): void {
    $line = dgLine(['hazardClass' => '1', 'basis' => QuantityBasis::Kilograms, 'transportCategory' => 1, 'quantity' => 100.0, 'netExplosiveMassKg' => 0.1]);

    expect($line->netQuantity())->toBe(10.0)
        ->and((new Adr1000PointsCalculator)->calculate([$line])->totalPoints)->toBe(500.0);
});

test('the most restrictive tunnel code of the load is reported and the exempted quantities do not count', function (): void {
    $result = (new Adr1000PointsCalculator)->calculate([
        dgLine(['tunnelCode' => 'D/E']),
        dgLine(['tunnelCode' => 'B/D']),
        dgLine(['tunnelCode' => 'E']),
        dgLine(['tunnelCode' => 'B', 'isLimitedQuantity' => true]),
    ]);

    expect($result->restrictiveTunnelCode)->toBe('B/D');
});

test('the hierarchy of the tunnel codes runs from B down to the lack of restriction', function (): void {
    $calculator = new Adr1000PointsCalculator;
    $codes = ['B', 'B/C', 'B/D', 'B/E', 'C', 'C/D', 'C/E', 'D', 'D/E', 'E', '-'];

    for ($i = 0; $i < count($codes) - 1; $i++) {
        $pair = $calculator->calculate([dgLine(['tunnelCode' => $codes[$i + 1]]), dgLine(['tunnelCode' => $codes[$i]])]);

        expect($pair->restrictiveTunnelCode)->toBe($codes[$i]);
    }

    expect($calculator->calculate([dgLine(['tunnelCode' => null])])->restrictiveTunnelCode)->toBeNull();
});

test('an unclassified category is treated as category 0 with a warning', function (): void {
    $result = (new Adr1000PointsCalculator)->calculate([dgLine(['transportCategory' => 9])]);

    expect($result->requiresFullAdr)->toBeTrue()
        ->and(array_column($result->warnings, 'code'))->toContain('INVALID_TRANSPORT_CATEGORY');
});

test('the calculator reads its factors from the configuration', function (): void {
    $calculator = Adr1000PointsCalculator::fromConfig([
        'points' => ['threshold' => 500, 'multipliers' => [1 => 10, 2 => 2, 3 => 1, 4 => 0], 'limited_quantity_gross_limit_kg' => 100, 'limited_quantity_gross_factor' => 1.5],
        'tunnel_hierarchy' => ['B', 'E', '-'],
    ]);

    $result = $calculator->calculate([dgLine(['transportCategory' => 2, 'quantity' => 251.0]), dgLine(['basis' => QuantityBasis::Kilograms, 'quantity' => 80.0, 'isLimitedQuantity' => true])]);

    expect($result->totalPoints)->toBe(502.0)
        ->and($result->requiresFullAdr)->toBeTrue()
        ->and($result->threshold)->toBe(500.0)
        ->and($result->limitedQuantityGrossKg)->toBe(120.0)
        ->and($result->limitedQuantityLimitExceeded)->toBeTrue();
});

test('a transport without dangerous goods has no points and no requirement', function (): void {
    $result = (new Adr1000PointsCalculator)->calculate([]);

    expect($result->totalPoints)->toBe(0.0)
        ->and($result->isExempt())->toBeTrue()
        ->and($result->restrictiveTunnelCode)->toBeNull()
        ->and($result->toArray()['is_1000_points_exempt'])->toBeTrue();
});
