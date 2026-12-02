<?php

declare(strict_types=1);

use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterCategory;
use Modules\IndustrialCostAccounting\Domain\Exceptions\IndustrialCostException;
use Modules\IndustrialCostAccounting\Domain\Services\CascadeAllocator;
use Modules\IndustrialCostAccounting\Domain\Services\LinearSystemSolver;

/**
 * Maintenance (M, 1000) and energy (E, 500) serve each other and the two production centers P1 (2000) and P2 (3000).
 *
 * @return array{0: list<array{id: string, category: CostCenterCategory, order: int, primary: float}>, 1: array<string, array<string, float>>}
 */
function icaCascadeFixture(): array
{
    $centers = [
        ['id' => 'M', 'category' => CostCenterCategory::AuxiliaryService, 'order' => 1, 'primary' => 1000.0],
        ['id' => 'E', 'category' => CostCenterCategory::AuxiliaryService, 'order' => 2, 'primary' => 500.0],
        ['id' => 'P1', 'category' => CostCenterCategory::ProductionDirect, 'order' => 10, 'primary' => 2000.0],
        ['id' => 'P2', 'category' => CostCenterCategory::ProductionDirect, 'order' => 11, 'primary' => 3000.0],
    ];
    $weights = ['M' => ['E' => 1.0, 'P1' => 2.0, 'P2' => 1.0], 'E' => ['M' => 1.0, 'P1' => 1.0, 'P2' => 2.0]];

    return [$centers, $weights];
}

test('the step-down waterfall cascades down the allocation order and never circles back', function (): void {
    [$centers, $weights] = icaCascadeFixture();

    $result = CascadeAllocator::stepDown($centers, $weights);

    // M cedes 1000 as E 250 / P1 500 / P2 250; E (500 + 250) cedes to P1 and P2 only (M is already done): P1 250 / P2 500.
    expect($result['net']['M'])->toBe(0.0)
        ->and($result['net']['E'])->toBe(0.0)
        ->and($result['net']['P1'])->toBe(2750.0)
        ->and($result['net']['P2'])->toBe(3750.0)
        ->and($result['received']['E'])->toBe(250.0)
        ->and($result['received']['M'])->toBe(0.0)
        ->and($result['unallocated'])->toBe(0.0);
});

test('the step-down keeps the total cost of the centers constant', function (): void {
    [$centers, $weights] = icaCascadeFixture();

    $result = CascadeAllocator::stepDown($centers, $weights);

    expect(round(array_sum($result['net']), 4))->toBe(6500.0);
});

test('the reciprocal matrix solves the mutual services of the auxiliary centers exactly', function (): void {
    [$centers, $weights] = icaCascadeFixture();

    $result = CascadeAllocator::reciprocal($centers, $weights);

    // x_M = 1000 + x_E / 4 and x_E = 500 + x_M / 4  →  x_M = 1200, x_E = 800.
    expect($result['gross']['M'])->toBe(1200.0)
        ->and($result['gross']['E'])->toBe(800.0)
        ->and($result['net']['P1'])->toBe(2800.0)
        ->and($result['net']['P2'])->toBe(3700.0)
        ->and($result['net']['M'])->toBe(0.0)
        ->and(round(array_sum($result['net']), 4))->toBe(6500.0);
});

test('the reciprocal method charges the service centers more than the step-down for the same services', function (): void {
    [$centers, $weights] = icaCascadeFixture();

    $stepDown = CascadeAllocator::stepDown($centers, $weights);
    $reciprocal = CascadeAllocator::reciprocal($centers, $weights);

    expect($reciprocal['gross']['M'])->toBeGreaterThan($stepDown['gross']['M']);
});

test('the transfers of a run add up to the cost ceded by each service center', function (): void {
    [$centers, $weights] = icaCascadeFixture();

    foreach (['stepDown', 'reciprocal'] as $method) {
        $result = CascadeAllocator::{$method}($centers, $weights);

        foreach (['M', 'E'] as $source) {
            $out = array_sum(array_map(static fn (array $t): float => $t['from'] === $source ? $t['amount'] : 0.0, $result['transfers']));
            expect(round($out, 4))->toBe($result['ceded'][$source]);
        }
    }
});

test('rounding remainders are absorbed by the last receiver so no cent is lost', function (): void {
    $centers = [
        ['id' => 'S', 'category' => CostCenterCategory::AuxiliaryService, 'order' => 1, 'primary' => 100.0],
        ['id' => 'A', 'category' => CostCenterCategory::ProductionDirect, 'order' => 2, 'primary' => 0.0],
        ['id' => 'B', 'category' => CostCenterCategory::ProductionDirect, 'order' => 3, 'primary' => 0.0],
        ['id' => 'C', 'category' => CostCenterCategory::ProductionDirect, 'order' => 4, 'primary' => 0.0],
    ];

    $result = CascadeAllocator::stepDown($centers, ['S' => ['A' => 1.0, 'B' => 1.0, 'C' => 1.0]]);

    expect(round($result['net']['A'] + $result['net']['B'] + $result['net']['C'], 4))->toBe(100.0);
});

test('a service center without receivers keeps its cost and reports it as unallocated', function (): void {
    $centers = [
        ['id' => 'S', 'category' => CostCenterCategory::StructureOverhead, 'order' => 1, 'primary' => 800.0],
        ['id' => 'P', 'category' => CostCenterCategory::ProductionDirect, 'order' => 2, 'primary' => 100.0],
    ];

    foreach (['stepDown', 'reciprocal'] as $method) {
        $result = CascadeAllocator::{$method}($centers, []);

        expect($result['unallocated'])->toBe(800.0)
            ->and($result['net']['S'])->toBe(800.0)
            ->and($result['net']['P'])->toBe(100.0);
    }
});

test('a closed loop of service centers without an outlet to the production has no reciprocal solution', function (): void {
    $centers = [
        ['id' => 'A', 'category' => CostCenterCategory::AuxiliaryService, 'order' => 1, 'primary' => 100.0],
        ['id' => 'B', 'category' => CostCenterCategory::AuxiliaryService, 'order' => 2, 'primary' => 100.0],
        ['id' => 'P', 'category' => CostCenterCategory::ProductionDirect, 'order' => 3, 'primary' => 0.0],
    ];

    expect(fn () => CascadeAllocator::reciprocal($centers, ['A' => ['B' => 1.0], 'B' => ['A' => 1.0]]))
        ->toThrow(IndustrialCostException::class);
});

test('Gaussian elimination solves a system and pivots a zero on the diagonal', function (): void {
    expect(LinearSystemSolver::solve([[2.0, 1.0], [1.0, 3.0]], [5.0, 10.0]))->toEqualWithDelta([1.0, 3.0], 1e-9)
        ->and(LinearSystemSolver::solve([[0.0, 1.0], [1.0, 0.0]], [2.0, 3.0]))->toEqualWithDelta([3.0, 2.0], 1e-9)
        ->and(LinearSystemSolver::solve([[4.0, -2.0, 1.0], [-2.0, 4.0, -2.0], [1.0, -2.0, 4.0]], [11.0, -16.0, 17.0]))->toEqualWithDelta([1.0, -2.0, 3.0], 1e-9);
});

test('a singular system is rejected', function (): void {
    expect(fn () => LinearSystemSolver::solve([[1.0, 1.0], [2.0, 2.0]], [1.0, 2.0]))->toThrow(IndustrialCostException::class);
});
