<?php

declare(strict_types=1);

use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\DecisionMatrixEvaluator;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;

require_once __DIR__.'/TaxEngineFixtures.php';

/**
 * Runs a case through the seeded matrix, the strategy of the rule and the in-memory catalogue.
 *
 * @param  array<string, mixed>  $facts
 * @return array{rule: string, code: string, rate: string, natura: ?string, estv: ?string, regime: string, lines: int, flags: list<string>}
 */
function teResolve(array $facts, bool $oss = false, bool $mailOrder = false): array
{
    $input = teInput($facts);
    $state = new ThresholdState($oss, $mailOrder);
    $match = (new DecisionMatrixEvaluator)->evaluate($input, teSeededRules(), $state);
    $treatment = teStrategyResolver()->for($input, $match)->resolve($input, $match, $state, teInMemoryCatalog());

    return [
        'rule' => $match->rule->key,
        'code' => $treatment->vatCode->code,
        'rate' => $treatment->proRata->lines[0]->ratePercent,
        'natura' => $treatment->sdiNaturaCode,
        'estv' => $treatment->estvFormCode,
        'regime' => $treatment->regime,
        'lines' => count($treatment->proRata->lines),
        'flags' => $treatment->flags,
    ];
}

// --- Italy: domestic and SDI Natura ---

test('a domestic Italian supply takes the standard, reduced and hotel rates of the supply date', function (): void {
    expect(teResolve(['to' => 'IT', 'buyer' => 'B2B_ValidViesOrUid']))->toMatchArray(['code' => 'IT-22', 'rate' => '22.000'])
        ->and(teResolve(['to' => 'IT', 'group' => 'FoodBooks_Reduced']))->toMatchArray(['code' => 'IT-10'])
        ->and(teResolve(['to' => 'IT', 'group' => 'HotelAccommodation']))->toMatchArray(['code' => 'IT-10'])
        ->and(teResolve(['to' => 'IT', 'date' => '2012-05-01']))->toMatchArray(['rate' => '21.000']);
});

test('the Italian domestic special cases map to their Natura code', function (): void {
    expect(teResolve(['to' => 'IT', 'buyer' => 'HabitualExporter_LetteraIntento']))->toMatchArray(['natura' => 'N3.5', 'rate' => '0.000'])
        ->and(teResolve(['to' => 'IT', 'buyer' => 'B2B_ValidViesOrUid', 'group' => 'ConstructionSubcontract']))->toMatchArray(['natura' => 'N6.7'])
        ->and(teResolve(['to' => 'IT', 'group' => 'ExemptServices']))->toMatchArray(['natura' => 'N4']);

    $split = teResolve(['to' => 'IT', 'buyer' => 'PublicAdmin_SplitPayment']);

    expect($split['code'])->toBe('IT-22')
        ->and($split['flags'])->toContain('split_payment');

    $reverse = teResolve(['to' => 'IT', 'buyer' => 'B2B_ValidViesOrUid', 'group' => 'ConstructionSubcontract']);

    expect($reverse['flags'])->toContain('reverse_charge');
});

test('a B2B intra-Community supply with a valid VIES number is N3.2 and goes into Intrastat; services are N2.1', function (): void {
    $goods = teResolve(['to' => 'FR', 'buyer' => 'B2B_ValidViesOrUid', 'vies' => true]);

    expect($goods)->toMatchArray(['natura' => 'N3.2', 'rate' => '0.000', 'rule' => 'it_eu_b2b_goods.standardgoods'])
        ->and($goods['flags'])->toContain('intrastat')
        ->and(teResolve(['to' => 'FR', 'buyer' => 'B2B_ValidViesOrUid', 'group' => 'DigitalServices_TBE', 'vies' => true]))->toMatchArray(['natura' => 'N2.1']);
});

test('without a valid VIES number the Italian VAT is charged', function (): void {
    expect(teResolve(['to' => 'FR', 'buyer' => 'B2B_ValidViesOrUid', 'vies' => false]))->toMatchArray(['code' => 'IT-22', 'rule' => 'it_eu_b2b_no_vies'])
        ->and(teResolve(['to' => 'FR', 'buyer' => 'B2B_ValidViesOrUid', 'vies' => null]))->toMatchArray(['code' => 'IT-22']);
});

test('exports outside the EU are N3.1 for goods and N2.1 for services', function (): void {
    expect(teResolve(['to' => 'US']))->toMatchArray(['natura' => 'N3.1'])
        ->and(teResolve(['to' => 'US', 'buyer' => 'B2B_ValidViesOrUid', 'group' => 'DigitalServices_TBE']))->toMatchArray(['natura' => 'N2.1']);
});

// --- EU OSS ---

test('B2C distance sales below the EUR 10,000 threshold take the VAT of the origin country', function (): void {
    expect(teResolve(['to' => 'DE'], oss: false))->toMatchArray(['code' => 'IT-22', 'rule' => 'it_eu_b2c_origin.standardgoods', 'regime' => 'none']);
});

test('above the threshold the VAT of the Member State of consumption on the supply date applies, with Natura N7 and no LIPE', function (): void {
    $oss = teResolve(['to' => 'DE'], oss: true);

    expect($oss)->toMatchArray(['code' => 'IT-N7-OSS', 'natura' => 'N7', 'rate' => '19.000', 'regime' => 'oss_union'])
        ->and($oss['flags'])->toContain('lipe_excluded')
        ->and(teResolve(['to' => 'HU', 'group' => 'DigitalServices_TBE'], oss: true))->toMatchArray(['natura' => 'N7', 'rate' => '27.000'])
        ->and(teResolve(['to' => 'FI', 'date' => '2024-08-31'], oss: true)['rate'])->toBe('24.000')
        ->and(teResolve(['to' => 'FI', 'date' => '2024-09-01'], oss: true)['rate'])->toBe('25.500');
});

// --- Swiss mail order ---

test('low-value consignments to Swiss consumers above CHF 100,000 are a Swiss supply at the Swiss rate', function (): void {
    $order = teResolve(['to' => 'CH'], mailOrder: true);

    expect($order)->toMatchArray(['code' => 'CH-MO', 'rate' => '8.100', 'estv' => '303', 'regime' => 'ch_mail_order'])
        ->and($order['flags'])->toContain('mail_order')
        ->and(teResolve(['to' => 'CH', 'group' => 'FoodBooks_Reduced'], mailOrder: true))->toMatchArray(['rate' => '2.600', 'estv' => '313']);
});

test('below the threshold, or for a business buyer, the shipment to Switzerland is an export', function (): void {
    expect(teResolve(['to' => 'CH'], mailOrder: false))->toMatchArray(['natura' => 'N3.1'])
        ->and(teResolve(['to' => 'CH', 'buyer' => 'B2B_ValidViesOrUid'], mailOrder: true))->toMatchArray(['natura' => 'N3.1']);
});

test('a consignment whose import tax is above CHF 5 is not a mail-order supply', function (): void {
    expect(teResolve(['to' => 'CH', 'consignment_tax' => '12.00'], mailOrder: true))->toMatchArray(['natura' => 'N3.1']);
});

// --- Switzerland: service period ---

test('the Swiss rate follows the service period, not the invoice date', function (): void {
    $late = teResolve(['seller' => 'CH', 'to' => 'CH', 'cur' => 'CHF', 'date' => '2024-02-01', 'from' => '2023-12-15', 'end' => '2023-12-15']);

    expect($late)->toMatchArray(['rate' => '7.700', 'estv' => '302']);
});

test('a Swiss annual contract across the rate change is two lines with their ciphers', function (): void {
    $split = teResolve(['seller' => 'CH', 'to' => 'CH', 'buyer' => 'B2B_ValidViesOrUid', 'cur' => 'CHF', 'net' => '12000.00', 'date' => '2024-07-05', 'from' => '2023-07-01', 'end' => '2024-06-30']);

    expect($split['lines'])->toBe(2)
        ->and($split['flags'])->toContain('split_by_service_period')
        ->and($split['estv'])->toBe('302');
});

test('the Swiss reduced and hotel rates change on 2024-01-01 too', function (): void {
    expect(teResolve(['seller' => 'CH', 'to' => 'CH', 'group' => 'FoodBooks_Reduced', 'cur' => 'CHF', 'date' => '2023-12-31']))->toMatchArray(['rate' => '2.500', 'estv' => '312'])
        ->and(teResolve(['seller' => 'CH', 'to' => 'CH', 'group' => 'FoodBooks_Reduced', 'cur' => 'CHF', 'date' => '2024-01-01']))->toMatchArray(['rate' => '2.600', 'estv' => '313'])
        ->and(teResolve(['seller' => 'CH', 'to' => 'CH', 'group' => 'HotelAccommodation', 'cur' => 'CHF', 'date' => '2023-08-01']))->toMatchArray(['rate' => '3.700', 'estv' => '342'])
        ->and(teResolve(['seller' => 'CH', 'to' => 'CH', 'group' => 'HotelAccommodation', 'cur' => 'CHF', 'date' => '2024-08-01']))->toMatchArray(['rate' => '3.800', 'estv' => '343']);
});

test('Swiss exports, services abroad and the IOSS consignments resolve to their ciphers', function (): void {
    expect(teResolve(['seller' => 'CH', 'to' => 'US', 'buyer' => 'B2B_ValidViesOrUid', 'cur' => 'CHF']))->toMatchArray(['code' => 'CH-EXP', 'estv' => '220'])
        ->and(teResolve(['seller' => 'CH', 'to' => 'DE', 'buyer' => 'B2B_ValidViesOrUid', 'group' => 'DigitalServices_TBE', 'cur' => 'CHF']))->toMatchArray(['code' => 'CH-FOREIGN', 'estv' => '221'])
        ->and(teResolve(['seller' => 'CH', 'to' => 'DE', 'consignment' => '120.00']))->toMatchArray(['regime' => 'ioss', 'rate' => '19.000'])
        ->and(teResolve(['seller' => 'CH', 'to' => 'DE', 'cur' => 'CHF', 'consignment' => '300.00']))->toMatchArray(['code' => 'CH-EXP']);
});

// --- Trace and failures ---

test('the decision trace lists every rule looked at with the criteria that failed', function (): void {
    $match = (new DecisionMatrixEvaluator)->evaluate(teInput(['to' => 'DE']), teSeededRules(), new ThresholdState(true, false));
    $trace = $match->trace;
    $last = $trace[count($trace) - 1];

    expect($last['matched'])->toBeTrue()
        ->and($last['rule_key'])->toBe($match->rule->key)
        ->and(array_filter($trace, static fn (array $step): bool => $step['matched']))->toHaveCount(1);

    $skipped = $trace[0];

    expect($skipped['matched'])->toBeFalse()
        ->and(array_column(array_filter($skipped['criteria'], static fn (array $criterion): bool => ! $criterion['passed']), 'criterion'))->not->toBeEmpty();
});

test('a matrix without a matching rule is refused', function (): void {
    expect(fn () => (new DecisionMatrixEvaluator)->evaluate(teInput(), [], new ThresholdState))->toThrow(TaxEngineException::class, 'no_rule_matched');
});

test('another seller falls back to the VAT of its own country', function (): void {
    expect(teResolve(['seller' => 'DE', 'to' => 'FR']))->toMatchArray(['code' => 'DE-STD', 'rate' => '19.000', 'rule' => 'generic_origin']);
});
