<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Services\UnrealizedProfitCalculator;

require_once __DIR__.'/GroupConsolidationUnitSupport.php';

/**
 * @return array{id: string, kind: LotKind, seller_id: string, buyer_id: string, item_reference: string, remaining_value: string, seller_margin_pct: string|null, seller_carrying_value: string|null, useful_life_years: int|null, years_elapsed: string|null, buyer_tax_rate_pct: string}
 */
function gcLot(LotKind $kind, string $value, ?string $margin, string $tax = '24', ?string $carrying = null, ?int $life = null, ?string $years = null): array
{
    return [
        'id' => 'L1', 'kind' => $kind, 'seller_id' => 'H', 'buyer_id' => 'S', 'item_reference' => 'item', 'remaining_value' => $value,
        'seller_margin_pct' => $margin, 'seller_carrying_value' => $carrying, 'useful_life_years' => $life, 'years_elapsed' => $years, 'buyer_tax_rate_pct' => $tax,
    ];
}

test('a 25% seller margin on 200 of unsold stock leaves 50 of unrealized profit and a deferred tax asset at the tax rate of the buyer', function (): void {
    $result = (new UnrealizedProfitCalculator)->calculate([gcLot(LotKind::Inventory, '200', '25')], ['H' => gcNode('H', null), 'S' => gcNode('S')]);

    $inventory = $result['journals'][0];
    $tax = $result['journals'][1];

    expect($inventory->phase->value)->toBe('phase_2_upi_inventory')
        ->and(gcJournalMap($inventory))->toBe(['5000:H' => '50.0000', '1200:S' => '-50.0000'])
        ->and($tax->phase->value)->toBe('phase_2_deferred_tax')
        ->and(gcJournalMap($tax))->toBe(['1300:S' => '12.0000', '5510:S' => '-12.0000'])
        ->and($result['totals']['upi'])->toBe('50.0000')
        ->and($result['totals']['dta'])->toBe('12.0000')
        ->and($inventory->isBalanced())->toBeTrue()
        ->and($tax->isBalanced())->toBeTrue();
});

test('the gain on a fixed asset is eliminated and the extra depreciation since the transfer is reversed', function (): void {
    $result = (new UnrealizedProfitCalculator)->calculate(
        [gcLot(LotKind::FixedAsset, '1000', null, '20', '600', 5, '2')],
        ['H' => gcNode('H', null), 'S' => gcNode('S')],
    );

    expect($result['items'][0]['margin_pct'])->toBe('40.0000')
        ->and($result['items'][0]['upi_amount'])->toBe('400.0000')
        ->and($result['items'][0]['depreciation_adjustment'])->toBe('160.0000')
        ->and($result['items'][0]['net_unrealized'])->toBe('240.0000')
        ->and(gcJournalMap($result['journals'][0]))->toBe(['4920:H' => '400.0000', '1400:S' => '-400.0000', '1410:S' => '160.0000', '5100:S' => '-160.0000'])
        ->and(gcJournalMap($result['journals'][1]))->toBe(['1300:S' => '48.0000', '5510:S' => '-48.0000'])
        ->and($result['totals']['fixed_asset_upi'])->toBe('400.0000')
        ->and($result['totals']['depreciation_adjustment'])->toBe('160.0000');
});

test('the depreciation adjustment never goes beyond the useful life', function (): void {
    $result = (new UnrealizedProfitCalculator)->amounts(gcLot(LotKind::FixedAsset, '1000', null, '20', '600', 4, '9'));

    expect($result['depreciation'])->toBe('400.0000')
        ->and($result['net'])->toBe('0.0000');
});

test('a proportional buyer takes its share of the elimination', function (): void {
    $nodes = ['H' => gcNode('H', null), 'S' => gcNode('S', 'H', direct: '50', method: ConsolidationMethod::Proportional)];
    $result = (new UnrealizedProfitCalculator)->calculate([gcLot(LotKind::Inventory, '200', '25')], $nodes);

    expect(gcJournalMap($result['journals'][0]))->toBe(['5000:H' => '25.0000', '1200:S' => '-25.0000'])
        ->and($result['items'][0]['upi_amount'])->toBe('50.0000');
});

test('an associate is eliminated against the investment and the equity method income', function (): void {
    $nodes = ['H' => gcNode('H', null), 'S' => gcNode('S', 'H', direct: '40', method: ConsolidationMethod::EquityMethod)];
    $result = (new UnrealizedProfitCalculator)->calculate([gcLot(LotKind::Inventory, '200', '25')], $nodes);

    expect(gcJournalMap($result['journals'][0]))->toBe(['5000:H' => '20.0000', '1610:S' => '-20.0000']);
});

test('a lot without a margin eliminates nothing', function (): void {
    $result = (new UnrealizedProfitCalculator)->calculate([gcLot(LotKind::Inventory, '200', '0')], ['H' => gcNode('H', null), 'S' => gcNode('S')]);

    expect($result['totals']['upi'])->toBe('0.0000')
        ->and($result['totals']['dta'])->toBe('0.0000');
});
