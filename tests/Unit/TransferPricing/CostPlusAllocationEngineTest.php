<?php

declare(strict_types=1);

use Modules\TransferPricing\Application\Services\CostPlusAllocationEngine;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Domain\Services\CostClassifier;
use Modules\TransferPricing\Models\IntercompanyAgreement;

function tpEngineAgreement(string $id, float|int $driverValue, float $markup = 5.0, string $driver = 'HEADCOUNT', ?string $certifiedAt = '2027-01-01'): IntercompanyAgreement
{
    $agreement = new IntercompanyAgreement([
        'contract_code' => 'C-'.$id,
        'recipient_tenant_id' => 'tenant-'.$id,
        'markup_percentage' => $markup,
        'allocation_driver' => $driver,
        'driver_certified_values' => ['value' => $driverValue, 'certified_at' => $certifiedAt],
        'shared_cost_center_ids' => ['center'],
    ]);
    $agreement->setAttribute('id', $id);

    return $agreement;
}

/**
 * @return array<string, mixed>
 */
function tpEngineCost(string $id, string $amount, string $description, string $nature = 'fixed_overhead'): array
{
    return ['source_id' => $id, 'source_type' => 'purchase_invoice', 'cost_center_id' => 'center', 'account_code' => null, 'nature_type' => $nature, 'description' => $description, 'posting_date' => '2027-03-10', 'amount' => $amount];
}

function tpEngine(): CostPlusAllocationEngine
{
    return new CostPlusAllocationEngine(new CostClassifier(['board meeting'], ['pass-through']));
}

test('the engine applies the mark-up to the eligible base only and keeps shareholder costs at zero', function (): void {
    $result = tpEngine()->allocate([
        tpEngineCost('1', '1000.00', 'IT support'),
        tpEngineCost('2', '400.00', 'Board meeting'),
        tpEngineCost('3', '200.00', 'Licences pass-through'),
    ], [tpEngineAgreement('a', 1)]);

    expect($result['totals'])->toBe([
        'total_raw_costs' => '1600.00', 'excluded_shareholder_costs' => '400.00', 'passthrough_costs' => '200.00',
        'eligible_cost_base' => '1000.00', 'applied_markup_amount' => '50.00', 'total_recharge_amount' => '1250.00',
    ]);

    $excluded = collect($result['lines'])->firstWhere('cost_classification', 'SHAREHOLDER_COST_EXCLUDED');
    $pass = collect($result['lines'])->firstWhere('cost_classification', 'PASS_THROUGH_NO_MARKUP');
    expect($excluded['total_line_amount'])->toBe('0.00')->and($pass['markup_amount'])->toBe('0.00')->and($pass['total_line_amount'])->toBe('200.00');
});

test('the drivers split every cost with a penny reconciliation that adds up exactly', function (): void {
    $result = tpEngine()->allocate([tpEngineCost('1', '100.00', 'Support'), tpEngineCost('2', '0.05', 'Small item')], [tpEngineAgreement('a', 1), tpEngineAgreement('b', 1), tpEngineAgreement('c', 1)]);

    foreach (['1' => 10000, '2' => 5] as $source => $cents) {
        $sum = collect($result['lines'])->where('source_reference_id', $source)->sum(fn (array $line): int => (int) round((float) $line['allocated_base_amount'] * 100));
        expect($sum)->toBe($cents);
    }

    expect($result['totals']['eligible_cost_base'])->toBe('100.05');
    expect(collect($result['lines'])->where('source_reference_id', '1')->pluck('allocated_base_amount')->all())->toBe(['33.34', '33.33', '33.33']);
});

test('each agreement carries its own mark-up and the shares follow the certified values', function (): void {
    $result = tpEngine()->allocate([tpEngineCost('1', '1000.00', 'Support')], [tpEngineAgreement('a', 30, 5.0), tpEngineAgreement('b', 70, 10.0)]);

    expect($result['by_agreement']['a'])->toMatchArray(['eligible' => '300.00', 'markup' => '15.00', 'recharge' => '315.00'])
        ->and($result['by_agreement']['b'])->toMatchArray(['eligible' => '700.00', 'markup' => '70.00', 'recharge' => '770.00']);
});

test('a manual override changes the classification and is kept with the original and the note', function (): void {
    $result = tpEngine()->allocate([tpEngineCost('1', '100.00', 'Board meeting')], [tpEngineAgreement('a', 1)], 1.0, ['1' => ['classification' => 'ELIGIBLE_INDIRECT', 'note' => 'Service for the subsidiary']]);

    expect($result['lines'][0])->toMatchArray(['cost_classification' => 'ELIGIBLE_INDIRECT', 'original_classification' => 'SHAREHOLDER_COST_EXCLUDED', 'override_note' => 'Service for the subsidiary', 'markup_amount' => '5.00']);
});

test('the exchange rate converts the costs to the run currency', function (): void {
    $result = tpEngine()->allocate([tpEngineCost('1', '1000.00', 'Support')], [tpEngineAgreement('a', 1)], 1.05);

    expect($result['totals']['eligible_cost_base'])->toBe('1050.00')->and($result['totals']['applied_markup_amount'])->toBe('52.50');
});

test('the engine refuses mixed drivers, uncertified values and a custom key that is not 100', function (): void {
    $costs = [tpEngineCost('1', '100.00', 'Support')];

    expect(fn () => tpEngine()->allocate($costs, [tpEngineAgreement('a', 1), tpEngineAgreement('b', 1, 5.0, 'REVENUE')]))->toThrow(TransferPricingException::class)
        ->and(fn () => tpEngine()->allocate($costs, [tpEngineAgreement('a', 1, 5.0, 'HEADCOUNT', null)]))->toThrow(TransferPricingException::class)
        ->and(fn () => tpEngine()->allocate($costs, [tpEngineAgreement('a', 0)]))->toThrow(TransferPricingException::class)
        ->and(fn () => tpEngine()->allocate($costs, [tpEngineAgreement('a', 60, 5.0, 'CUSTOM_KEY'), tpEngineAgreement('b', 30, 5.0, 'CUSTOM_KEY')]))->toThrow(TransferPricingException::class);

    $ok = tpEngine()->allocate($costs, [tpEngineAgreement('a', 60, 5.0, 'CUSTOM_KEY'), tpEngineAgreement('b', 40, 5.0, 'CUSTOM_KEY')]);
    expect($ok['by_agreement']['a']['eligible'])->toBe('60.00');
});
