<?php

declare(strict_types=1);

use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Services\ActivityCostMath;
use Modules\IndustrialCostAccounting\Domain\Services\VarianceCalculator;
use Modules\IndustrialCostAccounting\Domain\Strategies\ChBebBabKaeferFullCostingStrategy;
use Modules\IndustrialCostAccounting\Domain\Strategies\ItDirectFullCostingValutazioneRimanenzeOic13Strategy;

test('the Swiss strategy imputes replacement-value depreciation and interest on the invested capital', function (): void {
    $strategy = new ChBebBabKaeferFullCostingStrategy;

    // 240'000 CHF at 5 % a year = 1'000 a month, plus a 1'200 depreciation delta.
    expect($strategy->standard())->toBe(AccountingStandard::CH_BAB_FER)
        ->and($strategy->imputedCosts(1200.0, 240000.0, 0.05))->toBe(['depreciation' => 1200.0, 'interest' => 1000.0, 'total' => 2200.0]);
});

test('the Italian strategy carries no imputed costs in the statutory cost accounting', function (): void {
    $strategy = new ItDirectFullCostingValutazioneRimanenzeOic13Strategy;

    expect($strategy->standard())->toBe(AccountingStandard::IT_OIC13)
        ->and($strategy->imputedCosts(1200.0, 240000.0, 0.05))->toBe(['depreciation' => 0.0, 'interest' => 0.0, 'total' => 0.0]);
});

test('OIC 13 absorbs the fixed overhead on the normal capacity and isolates the sub-activity cost', function (): void {
    $strategy = new ItDirectFullCostingValutazioneRimanenzeOic13Strategy;

    expect($strategy->absorbFixedOverhead(10000.0, 1000.0, 800.0))->toBe(['absorbed_fixed' => 8000.0, 'sub_activity' => 2000.0])
        ->and($strategy->absorbFixedOverhead(10000.0, 1000.0, 1000.0))->toBe(['absorbed_fixed' => 10000.0, 'sub_activity' => 0.0])
        ->and($strategy->absorbFixedOverhead(10000.0, 1000.0, 1200.0))->toBe(['absorbed_fixed' => 10000.0, 'sub_activity' => 0.0])
        ->and($strategy->absorbFixedOverhead(10000.0, 0.0, 500.0))->toBe(['absorbed_fixed' => 10000.0, 'sub_activity' => 0.0]);
});

test('the Swiss cost rate absorbs the whole fixed overhead', function (): void {
    expect((new ChBebBabKaeferFullCostingStrategy)->absorbFixedOverhead(10000.0, 1000.0, 800.0))->toBe(['absorbed_fixed' => 10000.0, 'sub_activity' => 0.0]);
});

test('OIC 13 values the inventory without the sub-activity and the administrative and commercial costs', function (): void {
    $structure = (new ItDirectFullCostingValutazioneRimanenzeOic13Strategy)->costStructure(100.0, 40.0, 10.0, 15.0);

    expect($structure)->toBe([
        'inventory_cost' => 140.0, 'capitalized_overhead' => 40.0, 'excluded_sub_activity' => 10.0, 'excluded_admin_commercial' => 15.0, 'full_cost' => 165.0,
    ]);
});

test('the Herstellkosten value the inventory and the Selbstkosten add the administration and sales overhead', function (): void {
    $structure = (new ChBebBabKaeferFullCostingStrategy)->costStructure(100.0, 40.0, 10.0, 15.0);

    expect($structure['inventory_cost'])->toBe(150.0)
        ->and($structure['excluded_sub_activity'])->toBe(0.0)
        ->and($structure['excluded_admin_commercial'])->toBe(15.0)
        ->and($structure['full_cost'])->toBe(165.0);
});

test('the variance splits into price, efficiency and volume absorption', function (): void {
    // Actual cost 12'000 on 900 h (13.3333 per hour) against a standard of 12 per hour, 850 standard hours allowed,
    // normal capacity 1'000 h and a fixed pool of 6'000 (standard fixed rate 6 per hour).
    $variance = VarianceCalculator::decompose(12000.0, 900.0, 850.0, 1000.0, 12.0, 6000.0);

    expect($variance['price'])->toBe(1200.0)
        ->and($variance['efficiency'])->toBe(600.0)
        ->and($variance['volume'])->toBe(600.0)
        ->and($variance['total'])->toBe(2400.0)
        ->and($variance['actual_rate'])->toBe(13.333333)
        ->and($variance['standard_fixed_rate'])->toBe(6.0);
});

test('a better than standard center shows favorable negative variances', function (): void {
    $variance = VarianceCalculator::decompose(9000.0, 1000.0, 1000.0, 1000.0, 10.0, 4000.0);

    expect($variance['price'])->toBe(-1000.0)
        ->and($variance['efficiency'])->toBe(0.0)
        ->and($variance['volume'])->toBe(0.0);
});

test('a center without hours has no rate and no price variance', function (): void {
    $variance = VarianceCalculator::decompose(500.0, 0.0, 0.0, 100.0, 10.0, 200.0);

    expect($variance['actual_rate'])->toBe(0.0)
        ->and($variance['price'])->toBe(0.0)
        ->and($variance['volume'])->toBe(200.0);
});

test('the activity pool rate is the activity cost over the driver volume', function (): void {
    expect(ActivityCostMath::poolRate(5000.0, 50.0))->toBe(100.0)
        ->and(ActivityCostMath::poolRate(2000.0, 0.0))->toBe(0.0);
});

/**
 * @return array<string, array{rate: float, name: string, unit: string}>
 */
function icaPools(): array
{
    return ['SETUP' => ['rate' => 100.0, 'name' => 'Set-up', 'unit' => 'n'], 'QC' => ['rate' => 20.0, 'name' => 'Quality', 'unit' => 'n']];
}

test('a batch is costed on its actual driver consumption and the margins fall level by level', function (): void {
    $cost = ActivityCostMath::costBatch(
        ['quantity' => 100.0, 'selling_price' => 50.0, 'direct_material' => 1500.0, 'direct_labor' => 500.0, 'direct_machine' => 300.0, 'sub_activity_cost' => 0.0, 'consumption' => ['SETUP' => 2.0, 'QC' => 5.0]],
        icaPools(),
        4.0,
        new ItDirectFullCostingValutazioneRimanenzeOic13Strategy,
        10.0,
        5.0,
    );

    expect($cost['abc_overhead'])->toBe(300.0)
        ->and($cost['structure']['inventory_cost'])->toBe(2600.0)
        ->and($cost['structure']['excluded_admin_commercial'])->toBe(260.0)
        ->and($cost['structure']['full_cost'])->toBe(2860.0)
        ->and($cost['unit_industrial_cost'])->toBe(26.0)
        ->and($cost['revenue'])->toBe(5000.0)
        ->and($cost['cm1'])->toBe(3000.0)
        ->and($cost['cm2'])->toBe(2700.0)
        ->and($cost['cm3'])->toBe(2400.0)
        ->and($cost['abc_margin_pct'])->toBe(48.0)
        ->and($cost['traditional_margin_pct'])->toBe(46.0)
        ->and($cost['low_volume_margin_erosion'])->toBeFalse();
});

test('a low-volume complex batch is flagged as margin eroding when the ABC margin falls below the threshold and the traditional one', function (): void {
    $cost = ActivityCostMath::costBatch(
        ['quantity' => 10.0, 'selling_price' => 30.0, 'direct_material' => 100.0, 'direct_labor' => 50.0, 'direct_machine' => 20.0, 'sub_activity_cost' => 0.0, 'consumption' => ['SETUP' => 3.0, 'QC' => 5.0]],
        icaPools(),
        4.0,
        new ChBebBabKaeferFullCostingStrategy,
        8.0,
        5.0,
    );

    // ABC overhead 3 × 100 + 5 × 20 = 400 against 40 of traditional overhead: the batch loses 270 at the third level.
    expect($cost['abc_overhead'])->toBe(400.0)
        ->and($cost['traditional_overhead'])->toBe(40.0)
        ->and($cost['cm3'])->toBe(-270.0)
        ->and($cost['traditional_margin_pct'])->toBe(30.0)
        ->and($cost['low_volume_margin_erosion'])->toBeTrue();
});

test('consumption of an unknown pool is ignored', function (): void {
    $cost = ActivityCostMath::costBatch(
        ['quantity' => 1.0, 'selling_price' => 10.0, 'direct_material' => 1.0, 'direct_labor' => 0.0, 'direct_machine' => 0.0, 'sub_activity_cost' => 0.0, 'consumption' => ['NOPE' => 9.0]],
        icaPools(),
        0.0,
        new ItDirectFullCostingValutazioneRimanenzeOic13Strategy,
        0.0,
        5.0,
    );

    expect($cost['abc_activities'])->toBe([])->and($cost['abc_overhead'])->toBe(0.0);
});
