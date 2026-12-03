<?php

declare(strict_types=1);

use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;
use Modules\ManufacturingCosting\Domain\Services\StatutoryWipValuer;

test('the WIP is valued at direct cost plus absorbed industrial overhead and the non-production cost is tracked apart', function (): void {
    $result = (new StatutoryWipValuer)->value(
        ['material' => '100', 'labor' => '50', 'machine' => '20', 'subcontracting' => '10', 'overhead' => '40'],
        ValuationStandard::ItalianOic13Tuir,
        ['legal_basis' => 'OIC 13 / art. 92 TUIR', 'include_indirect_overhead' => true],
        '0.08',
    );

    expect($result['direct_production_cost'])->toBe('180.0000')
        ->and($result['absorbed_industrial_overhead'])->toBe('40.0000')
        ->and($result['production_cost'])->toBe('220.0000')
        ->and($result['excluded_non_production_cost'])->toBe('17.6000')
        ->and($result['valuation'])->toBe('220.0000')
        ->and($result['write_down'])->toBe('0.0000')
        ->and($result['legal_basis'])->toBe('OIC 13 / art. 92 TUIR');
});

test('the Swiss standard writes the WIP down to the net realizable value when it is lower than the cost', function (): void {
    $result = (new StatutoryWipValuer)->value(
        ['material' => '100', 'labor' => '50', 'machine' => '20', 'subcontracting' => '10', 'overhead' => '40'],
        ValuationStandard::SwissCoFer17,
        ['legal_basis' => 'Art. 960c CO / Swiss GAAP FER 17', 'include_indirect_overhead' => true],
        '0.08',
        '200',
    );

    expect($result['standard'])->toBe('swiss_co_fer17')
        ->and($result['valuation'])->toBe('200.0000')
        ->and($result['write_down'])->toBe('20.0000')
        ->and($result['production_cost'])->toBe('220.0000');
});

test('a net realizable value above the cost never writes the WIP up', function (): void {
    $result = (new StatutoryWipValuer)->value(
        ['material' => '10', 'labor' => '0', 'machine' => '0', 'subcontracting' => '0', 'overhead' => '0'],
        ValuationStandard::SwissCoFer17,
        ['legal_basis' => 'x', 'include_indirect_overhead' => true],
        '0.08',
        '500',
    );

    expect($result['valuation'])->toBe('10.0000')->and($result['write_down'])->toBe('0.0000');
});

test('a policy that keeps the indirect overhead out values direct cost only', function (): void {
    $result = (new StatutoryWipValuer)->value(
        ['material' => '100', 'labor' => '0', 'machine' => '0', 'subcontracting' => '0', 'overhead' => '40'],
        ValuationStandard::SwissCoFer17,
        ['legal_basis' => 'x', 'include_indirect_overhead' => false],
        '0.10',
    );

    expect($result['absorbed_industrial_overhead'])->toBe('0.0000')->and($result['valuation'])->toBe('100.0000')->and($result['excluded_non_production_cost'])->toBe('10.0000');
});
