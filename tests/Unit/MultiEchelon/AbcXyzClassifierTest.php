<?php

declare(strict_types=1);

use Modules\MultiEchelonInventory\Domain\Enums\AbcClass;
use Modules\MultiEchelonInventory\Domain\Enums\XyzClass;
use Modules\MultiEchelonInventory\Domain\Services\AbcXyzClassifier;
use Modules\MultiEchelonInventory\Domain\Services\DemandStatistics;

test('the ABC dimension cuts the cumulative share at 80 and 95 percent', function (): void {
    $result = AbcXyzClassifier::classifyAbc(['a' => 50, 'b' => 30, 'c' => 10, 'd' => 6, 'e' => 4], 80, 15);

    expect($result['a']['class'])->toBe(AbcClass::A)
        ->and($result['b']['class'])->toBe(AbcClass::A)
        ->and($result['c']['class'])->toBe(AbcClass::B)
        ->and($result['d']['class'])->toBe(AbcClass::C)
        ->and($result['e']['class'])->toBe(AbcClass::C)
        ->and($result['a']['rank'])->toBe(1)
        ->and($result['e']['rank'])->toBe(5)
        ->and($result['b']['cumulative_share_pct'])->toBe(80.0)
        ->and($result['c']['cumulative_share_pct'])->toBe(90.0);
});

test('items without movement are always class C and add nothing to the share', function (): void {
    $result = AbcXyzClassifier::classifyAbc(['a' => 100, 'idle' => 0, 'negative' => -5]);

    expect($result['a']['class'])->toBe(AbcClass::A)
        ->and($result['idle']['class'])->toBe(AbcClass::C)
        ->and($result['negative']['class'])->toBe(AbcClass::C);

    foreach (AbcXyzClassifier::classifyAbc(['x' => 0, 'y' => 0]) as $entry) {
        expect($entry['class'])->toBe(AbcClass::C);
    }
});

test('items with the same metric are never split between two classes', function (): void {
    $result = AbcXyzClassifier::classifyAbc(['x' => 40, 'y' => 30, 'z' => 30]);

    expect($result['x']['class'])->toBe(AbcClass::A)
        ->and($result['y']['class'])->toBe($result['z']['class'])
        ->and($result['y']['class'])->toBe(AbcClass::C);
});

test('a single dominant item is class A even when it alone crosses the A share', function (): void {
    $result = AbcXyzClassifier::classifyAbc(['p' => 95, 'q' => 5]);

    expect($result['p']['class'])->toBe(AbcClass::A)
        ->and($result['q']['class'])->toBe(AbcClass::C);
});

test('the ABC shares are configurable', function (): void {
    $result = AbcXyzClassifier::classifyAbc(['a' => 50, 'b' => 30, 'c' => 20], 50, 30);

    expect($result['a']['class'])->toBe(AbcClass::A)
        ->and($result['b']['class'])->toBe(AbcClass::B)
        ->and($result['c']['class'])->toBe(AbcClass::C);
});

test('the XYZ dimension follows the coefficient of variation thresholds', function (): void {
    $regular = DemandStatistics::profile([10, 10, 10, 10]);
    $seasonal = DemandStatistics::profile([10, 20, 30, 40]);
    $erratic = DemandStatistics::profile([1, 1, 1, 30]);

    expect(AbcXyzClassifier::classifyXyz($regular))->toBe(XyzClass::X)
        ->and(AbcXyzClassifier::classifyXyz($seasonal))->toBe(XyzClass::Y)
        ->and(AbcXyzClassifier::classifyXyz($erratic))->toBe(XyzClass::Z)
        ->and(AbcXyzClassifier::classifyXyz($seasonal, 0.6, 1.0))->toBe(XyzClass::X)
        ->and(AbcXyzClassifier::classifyXyz($erratic, 0.5, 2.0))->toBe(XyzClass::Y);
});

test('no demand is class Z without dividing by zero, and sparse demand is intermittent', function (): void {
    $none = DemandStatistics::profile([0, 0, 0, 0]);
    $sparse = DemandStatistics::profile([0, 0, 0, 0, 0, 0, 0, 10, 0, 0, 0, 10]);

    expect(AbcXyzClassifier::classifyXyz($none))->toBe(XyzClass::Z)
        ->and(AbcXyzClassifier::isIntermittent($none))->toBeFalse()
        ->and(AbcXyzClassifier::classifyXyz($sparse))->toBe(XyzClass::Z)
        ->and(AbcXyzClassifier::isIntermittent($sparse))->toBeTrue()
        ->and(AbcXyzClassifier::isIntermittent($sparse, 0.9))->toBeFalse();
});

test('the nine quadrants come in matrix order', function (): void {
    expect(AbcXyzClassifier::quadrants())->toBe(['AX', 'AY', 'AZ', 'BX', 'BY', 'BZ', 'CX', 'CY', 'CZ'])
        ->and(AbcXyzClassifier::quadrant(AbcClass::B, XyzClass::Y))->toBe('BY');
});
