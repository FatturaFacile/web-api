<?php

declare(strict_types=1);

use Modules\QualityInspection\Domain\Services\AqlSamplingPlan;
use Modules\QualityInspection\Domain\Services\SpcCalculator;
use Modules\QualityInspection\Domain\Services\ToleranceEvaluator;

test('a value is within tolerance when it lies between the limits, limits included, and a missing limit is open', function (): void {
    expect(ToleranceEvaluator::withinTolerance(10.0, 9.9, 10.1))->toBeTrue()
        ->and(ToleranceEvaluator::withinTolerance(9.9, 9.9, 10.1))->toBeTrue()
        ->and(ToleranceEvaluator::withinTolerance(10.1, 9.9, 10.1))->toBeTrue()
        ->and(ToleranceEvaluator::withinTolerance(9.89, 9.9, 10.1))->toBeFalse()
        ->and(ToleranceEvaluator::withinTolerance(10.11, 9.9, 10.1))->toBeFalse()
        ->and(ToleranceEvaluator::withinTolerance(-500.0, null, 10.1))->toBeTrue()
        ->and(ToleranceEvaluator::withinTolerance(500.0, 9.9, null))->toBeTrue();
});

test('the gauge position is 0 at the lower limit and 100 at the upper limit', function (): void {
    expect(ToleranceEvaluator::bandPosition(9.9, 9.9, 10.1))->toBe(0.0)
        ->and(ToleranceEvaluator::bandPosition(10.0, 9.9, 10.1))->toBe(50.0)
        ->and(ToleranceEvaluator::bandPosition(10.1, 9.9, 10.1))->toBe(100.0)
        ->and(ToleranceEvaluator::bandPosition(11.0, 9.9, 10.1))->toBeGreaterThan(100.0)
        ->and(ToleranceEvaluator::bandPosition(10.0, null, 10.1))->toBeNull();
});

test('the ISO 2859-1 plan picks the code letter from the lot size and the acceptance number from the AQL', function (): void {
    // Lot 281-500, level II: code H (50 units). AQL 1.0: Ac 1 / Re 2. AQL 2.5: Ac 3 / Re 4.
    expect(AqlSamplingPlan::plan(500, 1.0, 'II'))->toMatchArray(['code_letter' => 'H', 'sample_size' => 50, 'accept' => 1, 'reject' => 2, 'full_inspection' => false])
        ->and(AqlSamplingPlan::plan(500, 2.5, 'II'))->toMatchArray(['sample_size' => 50, 'accept' => 3, 'reject' => 4])
        // Lot 501-1200 level II is code J (80 units), Ac 2; lot 3201-10000 is code L (200 units), Ac 5.
        ->and(AqlSamplingPlan::plan(1000, 1.0, 'II'))->toMatchArray(['code_letter' => 'J', 'sample_size' => 80, 'accept' => 2])
        ->and(AqlSamplingPlan::plan(10000, 1.0, 'II'))->toMatchArray(['code_letter' => 'L', 'sample_size' => 200, 'accept' => 5]);
});

test('the inspection level changes the code letter and a lot not larger than the sample is inspected in full', function (): void {
    expect(AqlSamplingPlan::plan(1000, 1.0, 'I')['sample_size'])->toBeLessThan(AqlSamplingPlan::plan(1000, 1.0, 'III')['sample_size']);

    $full = AqlSamplingPlan::plan(5, 1.0, 'II');

    expect($full['full_inspection'])->toBeTrue()
        ->and($full['sample_size'])->toBe(5)
        ->and($full['accept'])->toBe(0);
});

test('an AQL outside the standard series or an unknown level is refused', function (): void {
    expect(fn () => AqlSamplingPlan::plan(500, 3.3, 'II'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => AqlSamplingPlan::plan(500, 1.0, 'IV'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => AqlSamplingPlan::plan(0, 1.0, 'II'))->toThrow(InvalidArgumentException::class);
});

test('SPC computes the X-bar and R limits from the average range and the capability from the overall deviation', function (): void {
    $analysis = SpcCalculator::analyse([
        ['key' => 'a', 'values' => [10.0, 10.1, 9.9, 10.0, 10.0]],
        ['key' => 'b', 'values' => [10.2, 10.1, 10.0, 10.1, 10.1]],
    ], 9.7, 10.4);

    expect($analysis['center_line'])->toEqualWithDelta(10.05, 0.00001)
        ->and($analysis['range_center'])->toEqualWithDelta(0.2, 0.00001)
        ->and($analysis['ucl'])->toEqualWithDelta(10.05 + 0.577 * 0.2, 0.00001)
        ->and($analysis['lcl'])->toEqualWithDelta(10.05 - 0.577 * 0.2, 0.00001)
        ->and($analysis['range_ucl'])->toEqualWithDelta(2.114 * 0.2, 0.00001)
        ->and($analysis['sigma'])->toEqualWithDelta(0.08498, 0.0001)
        ->and($analysis['cp'])->toEqualWithDelta(1.373, 0.01)
        ->and($analysis['cpk'])->toEqualWithDelta(1.373, 0.01)
        ->and($analysis['out_of_spec_pct'])->toBe(0.0)
        ->and($analysis['sample_count'])->toBe(10)
        ->and($analysis['subgroup_count'])->toBe(2);
});

test('SPC flags the subgroups outside the control limits and the values outside the specification', function (): void {
    $stable = array_map(static fn (int $index): array => ['key' => 's'.$index, 'values' => [10.0, 10.02, 9.98]], range(1, 6));
    $analysis = SpcCalculator::analyse([...$stable, ['key' => 'shift', 'values' => [10.6, 10.62, 10.58]]], 9.9, 10.1);

    $shift = collect($analysis['points'])->firstWhere('key', 'shift');

    expect($shift['out_of_spec'])->toBeTrue()
        ->and($analysis['out_of_spec_pct'])->toBeGreaterThan(0.0)
        ->and($analysis['cpk'])->toBeLessThan(1.0);
});

test('Cpk of a one-sided specification uses only the limit that exists and fewer than two values give no capability', function (): void {
    $oneSided = SpcCalculator::analyse([['key' => 'a', 'values' => [5.0, 5.2, 4.8, 5.1]]], null, 6.0);

    expect($oneSided['cp'])->toBeNull()
        ->and($oneSided['cpk'])->not->toBeNull();

    $single = SpcCalculator::analyse([['key' => 'a', 'values' => [5.0]]], 4.0, 6.0);

    expect($single['sigma'])->toBeNull()
        ->and($single['cp'])->toBeNull()
        ->and($single['cpk'])->toBeNull()
        ->and($single['ucl'])->toBeNull();
});
