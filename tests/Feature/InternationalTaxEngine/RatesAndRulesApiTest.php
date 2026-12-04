<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/TaxEngineSupport.php';

uses(RefreshDatabase::class);

test('the dictionary serves the texts of the module and the catalogues in the language of the request', function (): void {
    teSetUp($this);

    $data = $this->getJson(TE_API.'/dictionary')->assertOk()->json('data');

    expect($data['locale'])->toBe('en')
        ->and($data['texts']['TAXENG.SIM.run'])->toBe('Simulate')
        ->and($data['catalogs']['buyer_types'])->toContain(['value' => 'B2B_ValidViesOrUid', 'label' => 'Business with valid VIES / UID'])
        ->and(collect($data['catalogs']['countries'])->pluck('value'))->toContain('CH', 'DE', 'GR')
        ->and(collect($data['catalogs']['natura_codes'])->pluck('value'))->toContain('N3.2', 'N7')
        ->and($data['eu_members'])->toHaveCount(27);

    expect(DB::table('translations')->whereNull('tenant_id')->where('group', 'TAXENG')->where('locale', 'de')->count())->toBeGreaterThan(250);
});

test('the Swiss rates are time-versioned: 7.7 percent until 2023-12-31 and 8.1 percent from 2024-01-01', function (): void {
    teSetUp($this);

    $standard = fn (string $date) => collect($this->getJson(TE_API.'/vat-rates?country=CH&category=standard&on_date='.$date)->assertOk()->json('data'))->firstWhere('code', 'CH-STD');

    expect($standard('2023-12-31')['rate_on_date'])->toBe('7.700')
        ->and($standard('2024-01-01')['rate_on_date'])->toBe('8.100')
        ->and($standard('2017-12-31')['rate_on_date'])->toBe('8.000');

    $code = $standard('2024-01-01');

    expect($code['is_global'])->toBeTrue()
        ->and(collect($code['intervals'])->pluck('estv_form_code_ch')->all())->toBe(['301', '302', '303']);
});

test('the reduced and hotel Swiss rates change on the same day', function (): void {
    teSetUp($this);

    $rates = collect($this->getJson(TE_API.'/vat-rates?country=CH&on_date=2024-01-01')->assertOk()->json('data'))->pluck('rate_on_date', 'code');

    expect($rates['CH-RED'])->toBe('2.600')->and($rates['CH-HTL'])->toBe('3.800');

    $before = collect($this->getJson(TE_API.'/vat-rates?country=CH&on_date=2023-12-31')->json('data'))->pluck('rate_on_date', 'code');

    expect($before['CH-RED'])->toBe('2.500')->and($before['CH-HTL'])->toBe('3.700');
});

test('the EU-27 filter lists every Member State with its standard rate', function (): void {
    teSetUp($this);

    $codes = collect($this->getJson(TE_API.'/vat-rates?country=EU-27&category=standard&on_date=2026-04-15')->assertOk()->json('data'));

    expect($codes->pluck('country_jurisdiction')->unique()->sort()->values()->all())->toBe(collect(['AT', 'BE', 'BG', 'HR', 'CY', 'CZ', 'DK', 'EE', 'FI', 'FR', 'DE', 'GR', 'HU', 'IE', 'IT', 'LV', 'LT', 'LU', 'MT', 'NL', 'PL', 'PT', 'RO', 'SK', 'SI', 'ES', 'SE'])->sort()->values()->all())
        ->and($codes->firstWhere('code', 'DE-STD')['rate_on_date'])->toBe('19.000')
        ->and($codes->firstWhere('code', 'FR-STD')['rate_on_date'])->toBe('20.000')
        ->and($codes->firstWhere('code', 'IT-22')['rate_on_date'])->toBe('22.000')
        ->and($codes->firstWhere('code', 'ES-STD')['rate_on_date'])->toBe('21.000')
        ->and($codes->firstWhere('code', 'AT-STD')['rate_on_date'])->toBe('20.000');
});

test('Italy has the 22, 10, 5 and 4 percent codes and the Natura codes without rate', function (): void {
    teSetUp($this);

    $italy = collect($this->getJson(TE_API.'/vat-rates?country=IT&on_date=2026-04-15')->assertOk()->json('data'))->pluck('rate_on_date', 'code');

    expect($italy['IT-22'])->toBe('22.000')
        ->and($italy['IT-10'])->toBe('10.000')
        ->and($italy['IT-5'])->toBe('5.000')
        ->and($italy['IT-4'])->toBe('4.000')
        ->and($italy['IT-N3.2'])->toBe('0.000')
        ->and($italy['IT-N7-OSS'])->toBe('0.000')
        ->and($italy->keys()->all())->toContain('IT-N1', 'IT-N2.1', 'IT-N3.5', 'IT-N4', 'IT-N6.7', 'IT-N6.9');

    $natura = collect($this->getJson(TE_API.'/vat-rates?search=N3.2')->json('data'))->firstWhere('code', 'IT-N3.2');

    expect($natura['intervals'][0]['sdi_natura_code_it'])->toBe('N3.2')
        ->and($natura['mandatory_invoice_legal_wording'])->toContain('art. 41 DL 331/93');
});

test('the decision matrix is served in priority order with the explanation in the language of the user', function (): void {
    teSetUp($this);

    $rules = collect($this->getJson(TE_API.'/rules')->assertOk()->json('data'));

    expect($rules->pluck('priority_order')->all())->toBe($rules->pluck('priority_order')->sort()->values()->all())
        ->and($rules->first()['rule_key'])->toBe('it_pa_split')
        ->and($rules->last()['rule_key'])->toBe('generic_origin')
        ->and($rules->firstWhere('rule_key', 'it_eu_b2b_goods.standardgoods')['resolved_vat_code'])->toBe('IT-N3.2')
        ->and($rules->firstWhere('rule_key', 'it_eu_b2c_oss.standardgoods')['explanation_template'])->toContain('OSS')
        ->and($rules->every(fn (array $rule): bool => $rule['is_global']))->toBeTrue();
});

test('a read-only role reads the rates and runs a simulation but cannot change settings or write the ledger', function (): void {
    teSetUp($this, 'accountant_readonly');

    $this->getJson(TE_API.'/vat-rates?country=CH')->assertOk();
    $this->postJson(TE_API.'/determine', tePayload())->assertOk();
    $this->putJson(TE_API.'/settings', ['oss_voluntary_opt_in' => true])->assertForbidden();
    $this->postJson(TE_API.'/transactions', teTransaction('A-1'))->assertForbidden();
});

test('the settings of a company are its own and the elections change the thresholds', function (): void {
    teSetUp($this);

    $this->getJson(TE_API.'/settings')->assertOk()->assertJsonPath('data.fiscal_country', 'IT')->assertJsonPath('data.oss_voluntary_opt_in', false);
    $this->putJson(TE_API.'/settings', ['oss_voluntary_opt_in' => true, 'ch_mail_order_opt_in' => true, 'vat_identification_number' => 'IT01234567897'])
        ->assertOk()
        ->assertJsonPath('data.oss_voluntary_opt_in', true)
        ->assertJsonPath('data.ch_mail_order_opt_in', true);

    $summary = $this->getJson(TE_API.'/cross-border/summary?year=2026')->assertOk()->json('data.thresholds');

    expect($summary['oss']['exceeded'])->toBeTrue()
        ->and($summary['oss']['voluntary_opt_in'])->toBeTrue()
        ->and($summary['ch_mail_order']['exceeded'])->toBeTrue();

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $this->getJson(TE_API.'/settings')->assertOk()->assertJsonPath('data.oss_voluntary_opt_in', false);
});

test('the dictionary and the simulation validate their input', function (): void {
    teSetUp($this);

    $this->postJson(TE_API.'/determine', tePayload(['buyer_type' => 'Wholesaler', 'currency' => 'EURO']))->assertUnprocessable()->assertJsonValidationErrors(['buyer_type', 'currency']);
    $this->postJson(TE_API.'/determine', tePayload(['service_period_start_date' => '2026-05-01', 'service_period_end_date' => '2026-04-01']))->assertUnprocessable()->assertJsonValidationErrors(['service_period_end_date']);
    $this->postJson(TE_API.'/pro-rata', ['vat_code' => 'CH-STD'])->assertUnprocessable()->assertJsonValidationErrors(['service_period_start_date', 'net_amount']);
});
