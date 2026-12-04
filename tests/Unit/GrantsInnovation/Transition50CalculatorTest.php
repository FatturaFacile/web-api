<?php

declare(strict_types=1);

use Modules\GrantsInnovation\Domain\Enums\EnergyTier;
use Modules\GrantsInnovation\Domain\Enums\PvTier;
use Modules\GrantsInnovation\Domain\Services\Transition50Calculator;

test('the energy class follows the facility and process thresholds of Art. 38 D.L. 19/2024', function (): void {
    $calculator = new Transition50Calculator;

    foreach ([
        // [facility %, process %, class]
        [2.99, null, EnergyTier::None], [null, 4.99, EnergyTier::None], [null, null, EnergyTier::None],
        [3.0, null, EnergyTier::Tier1], [6.0, null, EnergyTier::Tier1], [6.01, null, EnergyTier::Tier2], [10.0, null, EnergyTier::Tier2], [10.01, null, EnergyTier::Tier3],
        [null, 5.0, EnergyTier::Tier1], [null, 10.0, EnergyTier::Tier1], [null, 10.01, EnergyTier::Tier2], [null, 15.0, EnergyTier::Tier2], [null, 15.01, EnergyTier::Tier3],
    ] as [$facility, $process, $expected]) {
        expect($calculator->classify($facility, $process))->toBe($expected, "facility {$facility} process {$process}");
    }
});

test('the class is the highest of the facility and the process measure', function (): void {
    $calculator = new Transition50Calculator;

    expect($calculator->classify(3.5, 12.0))->toBe(EnergyTier::Tier2)
        ->and($calculator->classify(11.0, 5.5))->toBe(EnergyTier::Tier3)
        ->and($calculator->classify(2.0, 5.0))->toBe(EnergyTier::Tier1);
});

test('the credit is the sum of the brackets: 35 / 40 / 45 percent up to 2.5 million', function (): void {
    $calculator = new Transition50Calculator;

    foreach ([[EnergyTier::Tier1, 350000.0], [EnergyTier::Tier2, 400000.0], [EnergyTier::Tier3, 450000.0]] as [$tier, $credit]) {
        $result = $calculator->calculate(1_000_000, 0, PvTier::None, $tier);

        expect($result['credit_amount'])->toBe($credit)->and($result['eligible_basis'])->toBe(1_000_000.0)->and($result['pv_bonus_amount'])->toBe(0.0);
    }
});

test('the part of the investment above 2.5 million earns 15 / 20 / 25 percent and above 10 million 5 / 10 / 15 percent', function (): void {
    $calculator = new Transition50Calculator;

    // 2.5M x 35% + 0.5M x 15%
    expect($calculator->calculate(3_000_000, 0, PvTier::None, EnergyTier::Tier1)['credit_amount'])->toBe(950000.0);
    // 2.5M x 40% + 7.5M x 20% + 2M x 10%
    expect($calculator->calculate(12_000_000, 0, PvTier::None, EnergyTier::Tier2)['credit_amount'])->toBe(2_700_000.0);
    // 2.5M x 45% + 7.5M x 25% + 2M x 15%
    $top = $calculator->calculate(12_000_000, 0, PvTier::None, EnergyTier::Tier3);

    expect($top['credit_amount'])->toBe(3_300_000.0)
        ->and($top['credit_rate_pct'])->toBe(27.5)
        ->and(array_column($top['brackets'], 'amount'))->toBe([2_500_000.0, 7_500_000.0, 2_000_000.0])
        ->and(array_column($top['brackets'], 'rate_pct'))->toBe([45.0, 25.0, 15.0]);
});

test('the investment above 50 million earns nothing more', function (): void {
    $calculator = new Transition50Calculator;

    $capped = $calculator->calculate(80_000_000, 0, PvTier::None, EnergyTier::Tier1);
    $limit = $calculator->calculate(50_000_000, 0, PvTier::None, EnergyTier::Tier1);

    expect($capped['credit_amount'])->toBe($limit['credit_amount']);
});

test('below the class I thresholds there is no credit', function (): void {
    $result = (new Transition50Calculator)->calculate(1_000_000, 0, PvTier::None, EnergyTier::None);

    expect($result['credit_amount'])->toBe(0.0)->and($result['credit_rate_pct'])->toBe(0.0);
});

test('EU photovoltaic modules of the ENEA registry enhance their cost to 130, 140 or 150 percent', function (): void {
    $calculator = new Transition50Calculator;

    foreach ([[PvTier::Tier130, 30000.0], [PvTier::Tier140, 40000.0], [PvTier::Tier150, 50000.0]] as [$tier, $bonus]) {
        $result = $calculator->calculate(1_000_000, 100_000, $tier, EnergyTier::Tier1);

        expect($result['pv_bonus_amount'])->toBe($bonus)->and($result['eligible_basis'])->toBe(1_000_000.0 + $bonus);
    }

    // 1.03M basis x 35%
    expect($calculator->calculate(1_000_000, 100_000, PvTier::Tier130, EnergyTier::Tier1)['credit_amount'])->toBe(360500.0);
});

test('the photovoltaic cost cannot exceed the investment and the tier none adds nothing', function (): void {
    $calculator = new Transition50Calculator;

    expect($calculator->calculate(100_000, 500_000, PvTier::Tier150, EnergyTier::Tier1)['pv_bonus_amount'])->toBe(50000.0)
        ->and($calculator->calculate(100_000, 100_000, PvTier::None, EnergyTier::Tier1)['pv_bonus_amount'])->toBe(0.0)
        ->and($calculator->calculate(-5, 0, PvTier::None, EnergyTier::Tier1)['credit_amount'])->toBe(0.0);
});

test('the PV multiplier and the project type rules are the documented ones', function (): void {
    expect(PvTier::values())->toBe(['none', 'tier_130', 'tier_140', 'tier_150'])
        ->and(PvTier::Tier140->multiplier())->toBe('1.40')
        ->and(EnergyTier::Tier3->rank())->toBe(3);
});
