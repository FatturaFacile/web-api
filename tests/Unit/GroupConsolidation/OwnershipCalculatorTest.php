<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Services\OwnershipCalculator;

test('the effective ownership multiplies the direct stakes along a multi-tier chain', function (): void {
    $result = (new OwnershipCalculator)->calculate([
        ['id' => 'H', 'parent_id' => null, 'direct_pct' => '100'],
        ['id' => 'A', 'parent_id' => 'H', 'direct_pct' => '80'],
        ['id' => 'B', 'parent_id' => 'A', 'direct_pct' => '75'],
    ]);

    expect($result['issues'])->toBe([])
        ->and($result['nodes']['H']['effective'])->toBe('100.0000')
        ->and($result['nodes']['A']['effective'])->toBe('80.0000')
        ->and($result['nodes']['A']['nci'])->toBe('20.0000')
        ->and($result['nodes']['B']['effective'])->toBe('60.0000')
        ->and($result['nodes']['B']['nci'])->toBe('40.0000')
        ->and($result['nodes']['B']['depth'])->toBe(2);
});

test('an entity is consolidated in full while every link of the chain controls it', function (): void {
    $result = (new OwnershipCalculator)->calculate([
        ['id' => 'H', 'parent_id' => null, 'direct_pct' => '100'],
        ['id' => 'A', 'parent_id' => 'H', 'direct_pct' => '80'],
        ['id' => 'B', 'parent_id' => 'A', 'direct_pct' => '75'],
    ]);

    expect($result['nodes']['A']['control_chain'])->toBeTrue()
        ->and($result['nodes']['A']['suggested_method'])->toBe(ConsolidationMethod::Full)
        ->and($result['nodes']['B']['control_chain'])->toBeTrue()
        ->and($result['nodes']['B']['suggested_method'])->toBe(ConsolidationMethod::Full);
});

test('a stake between 20% and 50% is an associate and control is lost below it in the chain', function (): void {
    $result = (new OwnershipCalculator)->calculate([
        ['id' => 'H', 'parent_id' => null, 'direct_pct' => '100'],
        ['id' => 'C', 'parent_id' => 'H', 'direct_pct' => '30'],
        ['id' => 'D', 'parent_id' => 'C', 'direct_pct' => '90'],
    ]);

    expect($result['nodes']['C']['suggested_method'])->toBe(ConsolidationMethod::EquityMethod)
        ->and($result['nodes']['D']['control_chain'])->toBeFalse()
        ->and($result['nodes']['D']['effective'])->toBe('27.0000')
        ->and($result['nodes']['D']['suggested_method'])->toBe(ConsolidationMethod::EquityMethod);
});

test('a stake below the significant influence is flagged and stays proportional by default', function (): void {
    $result = (new OwnershipCalculator)->calculate([
        ['id' => 'H', 'parent_id' => null, 'direct_pct' => '100'],
        ['id' => 'E', 'parent_id' => 'H', 'direct_pct' => '15'],
    ]);

    expect($result['nodes']['E']['suggested_method'])->toBe(ConsolidationMethod::Proportional)
        ->and(array_column($result['issues'], 'code'))->toContain('below_significant_influence');
});

test('cycles, a second holding, orphans and impossible percentages are reported', function (): void {
    $calculator = new OwnershipCalculator;

    $cycle = $calculator->calculate([
        ['id' => 'A', 'parent_id' => 'B', 'direct_pct' => '50'],
        ['id' => 'B', 'parent_id' => 'A', 'direct_pct' => '50'],
    ]);
    expect(array_column($cycle['issues'], 'code'))->toContain('missing_holding')->toContain('ownership_cycle');

    $broken = $calculator->calculate([
        ['id' => 'H', 'parent_id' => null, 'direct_pct' => '100'],
        ['id' => 'H2', 'parent_id' => null, 'direct_pct' => '100'],
        ['id' => 'X', 'parent_id' => 'Z', 'direct_pct' => '10'],
        ['id' => 'Y', 'parent_id' => 'H', 'direct_pct' => '0'],
    ]);
    expect(array_column($broken['issues'], 'code'))->toContain('multiple_holdings')->toContain('orphan_parent')->toContain('invalid_direct_percentage');
});
