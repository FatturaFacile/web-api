<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/TaxEngineSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, string>  $rates  currency => units per euro
 */
function teImportRates(object $test, array $rates, string $date = '2026-02-10'): void
{
    $test->postJson(TE_API.'/exchange-rates', ['rates' => array_map(
        static fn (string $currency, string $rate): array => ['rate_date' => $date, 'currency' => $currency, 'rate_per_eur' => $rate],
        array_keys($rates),
        array_values($rates),
    )])->assertCreated();
}

test('a B2C sale to another Member State below the EUR 10,000 threshold carries the Italian VAT', function (): void {
    teSetUp($this);

    $this->postJson(TE_API.'/determine', tePayload())
        ->assertOk()
        ->assertJsonPath('data.matched_rule.key', 'it_eu_b2c_origin.standardgoods')
        ->assertJsonPath('data.vat_code.code', 'IT-22')
        ->assertJsonPath('data.line_items.0.rate_percent', '22.000')
        ->assertJsonPath('data.line_items.0.vat_amount', '220.00')
        ->assertJsonPath('data.sdi_natura_code_it', null)
        ->assertJsonPath('data.thresholds.oss_threshold_exceeded', false)
        ->assertJsonPath('data.strategy', 'it_sdi');
});

test('the supply that crosses the EUR 10,000 threshold is already under OSS with the VAT of the consumption state and Natura N7', function (): void {
    teSetUp($this);

    foreach (['A-1', 'A-2'] as $number) {
        teRecord($this, $number, ['ship_to_country' => 'FR', 'net_amount' => 4000])
            ->assertJsonPath('data.matched_rule.key', 'it_eu_b2c_origin.standardgoods')
            ->assertJsonPath('data.ledger_entries.0.regime', 'none');
    }

    teRecord($this, 'A-3', ['ship_to_country' => 'FR', 'net_amount' => 4000])
        ->assertJsonPath('data.matched_rule.key', 'it_eu_b2c_oss.standardgoods')
        ->assertJsonPath('data.matched_rule.regime', 'oss_union')
        ->assertJsonPath('data.vat_code.code', 'IT-N7-OSS')
        ->assertJsonPath('data.rate_vat_code.code', 'FR-STD')
        ->assertJsonPath('data.sdi_natura_code_it', 'N7')
        ->assertJsonPath('data.line_items.0.rate_percent', '20.000')
        ->assertJsonPath('data.line_items.0.vat_amount', '800.00')
        ->assertJsonPath('data.ledger_entries.0.regime', 'oss_union');

    expect(DB::table('tax_engine_cross_border_transactions')->where('document_number', 'A-3')->value('lipe_excluded'))->toBe(1);

    $oss = $this->getJson(TE_API.'/cross-border/summary?year=2026')->assertOk()->json('data.thresholds.oss');

    expect($oss['volume'])->toBe('12000.00')
        ->and($oss['exceeded'])->toBeTrue()
        ->and($oss['percent'])->toEqual(100);
});

test('the destination rate is the one of the supply date', function (): void {
    teSetUp($this);
    $this->putJson(TE_API.'/settings', ['oss_voluntary_opt_in' => true])->assertOk();

    $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'FI', 'invoice_date' => '2024-08-31']))->assertOk()->assertJsonPath('data.line_items.0.rate_percent', '24.000');
    $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'FI', 'invoice_date' => '2024-09-01']))->assertOk()->assertJsonPath('data.line_items.0.rate_percent', '25.500');
    $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'HU', 'product_tax_group' => 'DigitalServices_TBE']))
        ->assertOk()
        ->assertJsonPath('data.sdi_natura_code_it', 'N7')
        ->assertJsonPath('data.line_items.0.rate_percent', '27.000')
        ->assertJsonPath('data.warnings.0.code', 'oss_by_option');
});

test('a B2B intra-Community supply with a valid VIES number is N3.2, flagged for Intrastat, with the wording in both languages', function (): void {
    teSetUp($this);

    $data = $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'FR', 'buyer_type' => 'B2B_ValidViesOrUid', 'buyer_vies_valid' => true, 'document_locale' => 'de']))
        ->assertOk()
        ->assertJsonPath('data.matched_rule.key', 'it_eu_b2b_goods.standardgoods')
        ->assertJsonPath('data.sdi_natura_code_it', 'N3.2')
        ->assertJsonPath('data.line_items.0.vat_amount', '0.00')
        ->json('data');

    expect($data['flags'])->toContain('intrastat', 'vies_verified')
        ->and($data['mandatory_invoice_legal_wording']['requested']['text'])->toContain('art. 41 DL 331/93')
        ->and($data['mandatory_invoice_legal_wording']['document']['locale'])->toBe('de')
        ->and($data['mandatory_invoice_legal_wording']['document']['text'])->toContain('Art. 41 DL 331/93')
        ->and($data['mandatory_invoice_legal_wording']['all'])->toHaveKeys(['it', 'en', 'de', 'fr']);
});

test('without a valid VIES number the supply is taxed and the engine warns', function (): void {
    teSetUp($this);

    $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'FR', 'buyer_type' => 'B2B_ValidViesOrUid', 'buyer_vies_valid' => false]))
        ->assertOk()
        ->assertJsonPath('data.matched_rule.key', 'it_eu_b2b_no_vies')
        ->assertJsonPath('data.vat_code.code', 'IT-22')
        ->assertJsonPath('data.warnings.0.code', 'vies_not_validated');
});

test('every Italian scenario resolves to its Natura code', function (string $case, array $facts, string $natura): void {
    teSetUp($this);

    $this->postJson(TE_API.'/determine', tePayload($facts))->assertOk()->assertJsonPath('data.sdi_natura_code_it', $natura);
})->with([
    'habitual exporter N3.5' => ['n35', ['ship_to_country' => 'IT', 'buyer_type' => 'HabitualExporter_LetteraIntento'], 'N3.5'],
    'construction reverse charge N6.7' => ['n67', ['ship_to_country' => 'IT', 'buyer_type' => 'B2B_ValidViesOrUid', 'product_tax_group' => 'ConstructionSubcontract'], 'N6.7'],
    'exempt service N4' => ['n4', ['ship_to_country' => 'IT', 'product_tax_group' => 'ExemptServices'], 'N4'],
    'export of goods N3.1' => ['n31', ['ship_to_country' => 'US'], 'N3.1'],
    'service to a third country N2.1' => ['n21', ['ship_to_country' => 'US', 'buyer_type' => 'B2B_ValidViesOrUid', 'product_tax_group' => 'DigitalServices_TBE'], 'N2.1'],
    'goods to Switzerland N3.1' => ['ch31', ['ship_to_country' => 'CH'], 'N3.1'],
]);

test('the public administration pays through split payment', function (): void {
    teSetUp($this);

    $data = $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'IT', 'buyer_type' => 'PublicAdmin_SplitPayment']))->assertOk()->assertJsonPath('data.vat_code.code', 'IT-22')->json('data');

    expect($data['flags'])->toContain('split_payment');
});

test('a Swiss annual contract across the rate change is split in two lines with the AFC ciphers', function (): void {
    teSetUp($this);

    $data = $this->postJson(TE_API.'/determine', [
        'seller_country' => 'CH', 'ship_to_country' => 'CH', 'buyer_type' => 'B2B_ValidViesOrUid', 'product_tax_group' => 'StandardGoods', 'net_amount' => 12000, 'currency' => 'CHF',
        'invoice_date' => '2024-07-05', 'service_period_start_date' => '2023-07-01', 'service_period_end_date' => '2024-06-30',
    ])->assertOk()
        ->assertJsonPath('data.strategy', 'ch_estv')
        ->assertJsonPath('data.is_pro_rata_split', true)
        ->assertJsonPath('data.line_items.0.rate_percent', '7.700')
        ->assertJsonPath('data.line_items.0.period_end', '2023-12-31')
        ->assertJsonPath('data.line_items.0.estv_form_code_ch', '302')
        ->assertJsonPath('data.line_items.1.rate_percent', '8.100')
        ->assertJsonPath('data.line_items.1.period_start', '2024-01-01')
        ->assertJsonPath('data.line_items.1.estv_form_code_ch', '303')
        ->json('data');

    expect($data['totals']['net_amount'])->toBe('12000.00')
        ->and(collect($data['warnings'])->pluck('code')->all())->toContain('rate_by_invoice_date_differs')
        ->and(collect($data['notes'])->pluck('code')->all())->toContain('pro_rata_split')
        ->and($data['pro_rata']['boundary_dates'])->toBe(['2024-01-01']);
});

test('the Swiss rate of a late invoice is the one of the supply', function (): void {
    teSetUp($this);

    $this->postJson(TE_API.'/determine', [
        'seller_country' => 'CH', 'ship_to_country' => 'CH', 'buyer_type' => 'B2C_PrivateConsumer', 'product_tax_group' => 'StandardGoods', 'net_amount' => 1000, 'currency' => 'CHF',
        'invoice_date' => '2024-02-01', 'service_period_start_date' => '2023-12-15', 'service_period_end_date' => '2023-12-15',
    ])->assertOk()->assertJsonPath('data.line_items.0.rate_percent', '7.700')->assertJsonPath('data.line_items.0.vat_amount', '77.00');
});

test('above CHF 100,000 a foreign seller of low-value consignments supplies in Switzerland with Swiss VAT', function (): void {
    teSetUp($this);
    teImportRates($this, ['CHF' => '0.9400']);

    teRecord($this, 'M-1', ['ship_to_country' => 'CH', 'net_amount' => 60000])
        ->assertJsonPath('data.sdi_natura_code_it', 'N3.1')
        ->assertJsonPath('data.ledger_entries.0.regime', 'none');

    teRecord($this, 'M-2', ['ship_to_country' => 'CH', 'net_amount' => 60000])
        ->assertJsonPath('data.matched_rule.regime', 'ch_mail_order')
        ->assertJsonPath('data.strategy', 'ch_estv')
        ->assertJsonPath('data.vat_code.code', 'CH-MO')
        ->assertJsonPath('data.rate_vat_code.code', 'CH-STD')
        ->assertJsonPath('data.line_items.0.rate_percent', '8.100')
        ->assertJsonPath('data.estv_form_code_ch', '303')
        ->assertJsonPath('data.ledger_entries.0.regime', 'ch_mail_order');

    $gauge = $this->getJson(TE_API.'/cross-border/summary?year=2026')->assertOk()->json('data.thresholds.ch_mail_order');

    expect($gauge['exceeded'])->toBeTrue()
        ->and($gauge['volume'])->toBe('112800.00');

    $data = $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'CH', 'document_locale' => 'de']))->assertOk()->json('data');

    expect($data['mandatory_invoice_legal_wording']['document']['text'])->toContain('Versandhandel')
        ->and($data['flags'])->toContain('mail_order', 'swiss_vat_settlement')
        ->and(collect($data['warnings'])->pluck('code')->all())->toContain('ch_mail_order_registration_required');
});

test('a consignment whose import tax is above CHF 5 stays an export even above the threshold', function (): void {
    teSetUp($this);

    $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'CH', 'ch_mail_order_threshold_exceeded' => true, 'consignment_tax_chf' => '12.00']))
        ->assertOk()
        ->assertJsonPath('data.sdi_natura_code_it', 'N3.1');
});

test('the decision trace shows the rules that were skipped and why', function (): void {
    teSetUp($this);

    $trace = $this->postJson(TE_API.'/determine', tePayload(['ship_to_country' => 'FR', 'buyer_type' => 'B2B_ValidViesOrUid', 'buyer_vies_valid' => true]))->assertOk()->json('data.decision_trace');
    $matched = array_values(array_filter($trace, static fn (array $step): bool => $step['matched']));

    expect($matched)->toHaveCount(1)
        ->and($matched[0]['rule_key'])->toBe('it_eu_b2b_goods.standardgoods')
        ->and($trace[0]['rule_key'])->toBe('it_pa_split')
        ->and($trace[0]['matched'])->toBeFalse()
        ->and(collect($trace[0]['criteria'])->firstWhere('criterion', 'ship_to_country'))->toMatchArray(['expected' => 'IT', 'actual' => 'FR', 'passed' => false]);
});

test('the pro rata preview gives the cut-off date, the day count and the rounding of a split', function (): void {
    teSetUp($this);

    $data = $this->postJson(TE_API.'/pro-rata', [
        'vat_code' => 'CH-STD', 'service_period_start_date' => '2023-07-01', 'service_period_end_date' => '2024-06-30', 'net_amount' => 12000, 'currency' => 'CHF',
    ])->assertOk()->json('data');

    expect($data['is_pro_rata_split'])->toBeTrue()
        ->and($data['total_days'])->toBe(366)
        ->and($data['boundary_dates'])->toBe(['2024-01-01'])
        ->and($data['lines'][0]['days'])->toBe(184)
        ->and($data['lines'][1]['days'])->toBe(182)
        ->and($data['intervals'])->toHaveCount(2)
        ->and($data['rounding_adjustment'])->toBeString()
        ->and($data['total_net_amount'])->toBe('12000.00');

    $month = $this->postJson(TE_API.'/pro-rata', [
        'vat_code' => 'CH-STD', 'service_period_start_date' => '2023-07-01', 'service_period_end_date' => '2024-06-30', 'net_amount' => 12000, 'currency' => 'CHF', 'allocation_method' => 'month_30',
    ])->assertOk()->json('data');

    expect($month['lines'][0]['net_amount'])->toBe('6000.00')->and($month['lines'][1]['net_amount'])->toBe('6000.00');
});

test('a period outside the rate history is refused with the date of the gap', function (): void {
    teSetUp($this);

    $this->postJson(TE_API.'/pro-rata', ['vat_code' => 'CH-STD', 'service_period_start_date' => '2009-01-01', 'service_period_end_date' => '2009-02-01', 'net_amount' => 100, 'currency' => 'CHF'])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'no_rate_for_date')
        ->assertJsonPath('context.date', '2009-01-01');

    $this->postJson(TE_API.'/pro-rata', ['vat_code' => 'XX-STD', 'service_period_start_date' => '2024-01-01', 'service_period_end_date' => '2024-02-01', 'net_amount' => 100, 'currency' => 'CHF'])
        ->assertNotFound()
        ->assertJsonPath('code', 'vat_code_not_found');
});

test('a domestic line is not recorded in the cross-border ledger and a missing ECB rate is reported', function (): void {
    teSetUp($this);

    $this->postJson(TE_API.'/transactions', teTransaction('D-1', ['ship_to_country' => 'IT']))->assertUnprocessable()->assertJsonPath('code', 'not_cross_border');
    $this->postJson(TE_API.'/transactions', teTransaction('P-1', ['ship_to_country' => 'PL', 'currency' => 'PLN']))->assertUnprocessable()->assertJsonPath('code', 'exchange_rate_missing');

    teImportRates($this, ['PLN' => '4.2500']);

    teRecord($this, 'P-1', ['ship_to_country' => 'PL', 'currency' => 'PLN', 'net_amount' => 1000])->assertJsonPath('data.ledger_entries.0.net_amount_eur', '235.29');
});
