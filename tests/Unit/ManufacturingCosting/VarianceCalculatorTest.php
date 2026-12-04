<?php

declare(strict_types=1);

use Modules\ManufacturingCosting\Domain\Services\VarianceCalculator;

/**
 * A production order with one material line, one labor and one machine operation, subcontracting and overhead.
 *
 * @return array{0: list<array<string, mixed>>, 1: list<array<string, mixed>>, 2: list<array<string, mixed>>, 3: array{standard: string, actual: string}, 4: array{standard: string, applied: string}}
 */
function mfcVarianceInputs(): array
{
    return [
        [['key' => 'steel', 'label' => 'Steel', 'item_id' => 'item-1', 'standard_quantity' => '100', 'standard_price' => '2', 'actual_quantity' => '110', 'actual_cost' => '242', 'planned_scrap_quantity' => '5', 'actual_scrap_quantity' => '8']],
        [['key' => 'op10', 'label' => 'Machining', 'work_center_id' => 'wc-1', 'department_code' => 'MECH', 'standard_minutes' => '600', 'standard_rate' => '30', 'actual_minutes' => '660', 'actual_cost' => '363']],
        [['key' => 'm10', 'label' => 'Machining', 'work_center_id' => 'wc-1', 'department_code' => 'MECH', 'standard_minutes' => '600', 'standard_rate' => '50', 'actual_minutes' => '540', 'actual_cost' => '477']],
        ['standard' => '100', 'actual' => '120'],
        ['standard' => '150', 'applied' => '140'],
    ];
}

test('the variances of an order are decomposed per cause', function (): void {
    $result = (new VarianceCalculator)->decompose(...mfcVarianceInputs());
    $totals = $result['totals'];

    expect($totals['material_usage_variance'])->toBe('14.0000')
        ->and($totals['material_price_variance'])->toBe('22.0000')
        ->and($totals['scrap_yield_variance'])->toBe('6.0000')
        ->and($totals['labor_efficiency_variance'])->toBe('30.0000')
        ->and($totals['labor_rate_variance'])->toBe('33.0000')
        ->and($totals['machine_efficiency_variance'])->toBe('-50.0000')
        ->and($totals['machine_rate_variance'])->toBe('27.0000')
        ->and($totals['subcontracting_variance'])->toBe('20.0000')
        ->and($totals['overhead_absorption_variance'])->toBe('-10.0000');
});

test('standard plus the sum of all variances equals the actual cost', function (): void {
    $calculator = new VarianceCalculator;
    $totals = $calculator->decompose(...mfcVarianceInputs())['totals'];

    expect($totals['standard_cost'])->toBe('1250.0000')
        ->and($totals['actual_cost'])->toBe('1342.0000')
        ->and($totals['total_variance'])->toBe('92.0000')
        ->and($calculator->isBalanced($totals))->toBeTrue();
});

test('every line keeps its own balance between standard, variances and actual', function (): void {
    foreach ((new VarianceCalculator)->decompose(...mfcVarianceInputs())['lines'] as $line) {
        expect(bcadd((string) $line['standard_cost'], (string) $line['total_variance'], 4))->toBe(bcadd((string) $line['actual_cost'], '0', 4));
    }
});

test('a favorable variance is negative and an unfavorable one positive', function (): void {
    $result = (new VarianceCalculator)->decompose([], [], [], ['standard' => '100', 'actual' => '80'], ['standard' => '50', 'applied' => '70']);

    expect($result['totals']['subcontracting_variance'])->toBe('-20.0000')
        ->and($result['totals']['overhead_absorption_variance'])->toBe('20.0000')
        ->and($result['totals']['total_variance'])->toBe('0.0000');
});

test('the rounding residue of the order level figures lands on the pure material usage', function (): void {
    $calculator = new VarianceCalculator;
    $result = $calculator->decompose(...mfcVarianceInputs(), expectedTotalVariance: '92.0003');

    expect($result['totals']['total_variance'])->toBe('92.0003')
        ->and($result['totals']['material_usage_variance'])->toBe('14.0003')
        ->and($result['lines'][0]['material_usage_variance'])->toBe('14.0003');
});

test('with no material line the rounding residue lands on the overhead absorption variance', function (): void {
    $result = (new VarianceCalculator)->decompose([], [], [], ['standard' => '0', 'actual' => '0'], ['standard' => '10', 'applied' => '10'], '0.0002');

    expect($result['totals']['overhead_absorption_variance'])->toBe('0.0002')->and($result['totals']['total_variance'])->toBe('0.0002');
});

test('an order produced exactly at standard has no variance', function (): void {
    $result = (new VarianceCalculator)->decompose(
        [['key' => 'a', 'standard_quantity' => '10', 'standard_price' => '3', 'actual_quantity' => '10', 'actual_cost' => '30']],
        [['key' => 'l', 'standard_minutes' => '120', 'standard_rate' => '40', 'actual_minutes' => '120', 'actual_cost' => '80']],
        [],
        ['standard' => '0', 'actual' => '0'],
        ['standard' => '20', 'applied' => '20'],
    );

    expect($result['totals']['total_variance'])->toBe('0.0000')->and($result['totals']['standard_cost'])->toBe('130.0000');
});
