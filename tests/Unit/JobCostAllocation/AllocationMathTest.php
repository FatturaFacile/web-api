<?php

declare(strict_types=1);

use Modules\JobCostAllocation\Domain\Enums\CostTier;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Domain\Enums\PostingType;
use Modules\JobCostAllocation\Domain\Exceptions\JobCostAllocationRuleViolation;
use Modules\JobCostAllocation\Domain\Services\DriverWeightNormalizer;
use Modules\JobCostAllocation\Domain\Services\IndirectHourReconciler;
use Modules\JobCostAllocation\Domain\Services\PennyAllocator;
use Modules\JobCostAllocation\Domain\Services\ThreeLevelMarginCalculator;
use Modules\JobCostAllocation\Domain\ValueObjects\EmployeeHours;
use Modules\JobCostAllocation\Domain\ValueObjects\JobMarginFigures;

/**
 * @param  array<string, string>  $parts
 */
function sumParts(array $parts, int $scale = 2): string
{
    $sum = '0';

    foreach ($parts as $part) {
        $sum = bcadd($sum, $part, $scale);
    }

    return $sum;
}

it('splits 100.00 in three equal parts without losing a penny', function (): void {
    $parts = (new PennyAllocator)->allocate('100.00', ['a' => '1', 'b' => '1', 'c' => '1']);

    expect($parts)->toBe(['a' => '33.34', 'b' => '33.33', 'c' => '33.33'])
        ->and(sumParts($parts))->toBe('100.00');
});

it('always allocates exactly the pool total whatever the weights are', function (string $total, array $weights): void {
    $parts = (new PennyAllocator)->allocate($total, $weights);

    expect(sumParts($parts))->toBe(bcadd($total, '0', 2))->and(array_keys($parts))->toBe(array_keys($weights));
})->with([
    'odd cents' => ['0.07', ['a' => '3', 'b' => '3', 'c' => '3', 'd' => '1']],
    'large pool' => ['1234567.89', ['a' => '17.5', 'b' => '82.25', 'c' => '0.0001', 'd' => '999']],
    'single target' => ['42.42', ['only' => '5']],
    'zero weight target' => ['10.00', ['a' => '0', 'b' => '7', 'c' => '3']],
    'tiny weights' => ['1.00', ['a' => '0.0003', 'b' => '0.0003', 'c' => '0.0003']],
]);

it('gives a zero weight target nothing', function (): void {
    $parts = (new PennyAllocator)->allocate('10.00', ['a' => '0', 'b' => '1']);

    expect($parts['a'])->toBe('0.00')->and($parts['b'])->toBe('10.00');
});

it('allocates negative totals (credits) symmetrically', function (): void {
    $parts = (new PennyAllocator)->allocate('-100.00', ['a' => '1', 'b' => '1', 'c' => '1']);

    expect($parts)->toBe(['a' => '-33.34', 'b' => '-33.33', 'c' => '-33.33'])->and(sumParts($parts))->toBe('-100.00');
});

it('is deterministic: the same input gives the same output', function (): void {
    $allocator = new PennyAllocator;
    $weights = ['x' => '2', 'y' => '2', 'z' => '2'];

    expect($allocator->allocate('10.00', $weights))->toBe($allocator->allocate('10.00', $weights));
});

it('refuses to allocate without targets, with negative bases or with every base at zero', function (array $weights, string $code): void {
    try {
        (new PennyAllocator)->allocate('10.00', $weights);
        $this->fail('The allocation should have been refused.');
    } catch (JobCostAllocationRuleViolation $violation) {
        expect($violation->errorCode())->toBe($code)->and($violation->httpStatus())->toBe(422);
    }
})->with([
    'no targets' => [[], 'no_allocation_targets'],
    'negative base' => [['a' => '-1', 'b' => '2'], 'negative_driver_base'],
    'all zero' => [['a' => '0', 'b' => '0'], 'driver_bases_all_zero'],
]);

it('normalises the driver bases to percentages that sum to exactly 100', function (): void {
    $normalizer = new DriverWeightNormalizer;
    $weights = $normalizer->normalize(['job-1' => '120', 'job-2' => '80', 'job-3' => '33']);

    expect($normalizer->sumsToHundred($weights))->toBeTrue()
        ->and(sumParts($weights, 6))->toBe('100.000000')
        ->and(bccomp($weights['job-1'], $weights['job-2'], 6))->toBe(1);
});

it('detects weights that do not add up to 100', function (): void {
    expect((new DriverWeightNormalizer)->sumsToHundred(['a' => '60.000000', 'b' => '39.000000']))->toBeFalse();
});

it('reconciles payroll hours against job hours and values the indirect remainder', function (): void {
    $reconciler = new IndirectHourReconciler;
    $lines = $reconciler->reconcile([
        new EmployeeHours('emp-1', 'dep-w', '168.00', '120.00', '5040.00'),
        new EmployeeHours('emp-2', 'dep-w', '160.00', '160.00', '4000.00'),
        new EmployeeHours('emp-3', null, '100.00', '110.50', '3000.00'),
    ]);

    expect($lines[0]->indirectHours)->toBe('48.00')
        ->and($lines[0]->hourlyCostRate)->toBe('30.0000')
        ->and($lines[0]->indirectCost)->toBe('1440.00')
        ->and($lines[1]->indirectHours)->toBe('0.00')
        ->and($lines[1]->indirectCost)->toBe('0.00')
        ->and($lines[2]->indirectHours)->toBe('0.00')
        ->and($lines[2]->overbookedHours)->toBe('10.50')
        ->and($reconciler->totalIndirectCost($lines))->toBe('1440.00');
});

it('handles an employee with no payroll hours without dividing by zero', function (): void {
    $line = (new IndirectHourReconciler)->reconcile([new EmployeeHours('emp-9', null, '0.00', '0.00', '0.00')])[0];

    expect($line->hourlyCostRate)->toBe('0.0000')->and($line->indirectCost)->toBe('0.00');
});

it('rounds half to even (banker\'s rounding)', function (string $value, string $expected): void {
    expect((new IndirectHourReconciler)->roundHalfEven($value, 2))->toBe($expected);
})->with([
    ['0.125', '0.12'],
    ['0.135', '0.14'],
    ['2.675', '2.68'],
    ['2.665', '2.66'],
    ['10.004', '10.00'],
    ['10.006', '10.01'],
]);

it('computes the three margin levels', function (): void {
    $margins = (new ThreeLevelMarginCalculator)->calculate(new JobMarginFigures(
        revenue: '100000.00',
        directMaterials: '30000.00',
        directLabor: '25000.00',
        subcontracting: '5000.00',
        indirectLabor: '4000.00',
        industrialOverhead: '6000.00',
        generalAdmin: '8000.00',
    ));

    expect($margins->directCosts)->toBe('60000.00')
        ->and($margins->firstMargin)->toBe('40000.00')
        ->and($margins->secondMargin)->toBe('30000.00')
        ->and($margins->thirdMargin)->toBe('22000.00')
        ->and($margins->firstMarginPct)->toBe('40.00')
        ->and($margins->secondMarginPct)->toBe('30.00')
        ->and($margins->thirdMarginPct)->toBe('22.00');
});

it('shows a loss at the third level and no percentage when the revenue is zero', function (): void {
    $margins = (new ThreeLevelMarginCalculator)->calculate(new JobMarginFigures(directLabor: '1000.00', generalAdmin: '250.00'));

    expect($margins->firstMargin)->toBe('-1000.00')
        ->and($margins->thirdMargin)->toBe('-1250.00')
        ->and($margins->thirdMarginPct)->toBeNull();
});

it('computes the variance of an actual figure against the standard', function (): void {
    $calculator = new ThreeLevelMarginCalculator;

    expect($calculator->variance('200.00', '250.00'))->toBe(['amount' => '50.00', 'percentage' => '25.00'])
        ->and($calculator->variance('0.00', '10.00'))->toBe(['amount' => '10.00', 'percentage' => null])
        ->and($calculator->variance('200.00', '150.00')['amount'])->toBe('-50.00');
});

it('maps a cost tier to the posting type of the margin level it hits', function (): void {
    expect(CostTier::IndustrialOverhead->postingType())->toBe(PostingType::IndustrialOverhead)
        ->and(CostTier::GeneralAdmin->postingType())->toBe(PostingType::GeneralAdmin);
});

it('flags the drivers that need an operator supplied base', function (): void {
    expect(DriverType::DirectLaborHours->isManual())->toBeFalse()
        ->and(DriverType::WorkshopSquareMeters->isManual())->toBeTrue()
        ->and(DriverType::CustomWeightPercentage->isManual())->toBeTrue()
        ->and(DriverType::values())->toContain('direct_labor_hours', 'machine_hours', 'direct_material_cost', 'accrued_job_revenue', 'production_value');
});
