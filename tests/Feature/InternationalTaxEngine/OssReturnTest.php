<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/TaxEngineSupport.php';

uses(RefreshDatabase::class);

/**
 * Three B2C sales under the OSS regime in the first quarter of 2026 (the company elected the OSS, so every sale is taxed in the state of consumption).
 */
function teOssQuarter(object $test): void
{
    $test->putJson(TE_API.'/settings', ['oss_voluntary_opt_in' => true])->assertOk();

    teRecord($test, 'Q-1', ['ship_to_country' => 'DE', 'net_amount' => 1000, 'invoice_date' => '2026-01-15']);
    teRecord($test, 'Q-2', ['ship_to_country' => 'DE', 'net_amount' => 500, 'invoice_date' => '2026-02-20']);
    teRecord($test, 'Q-3', ['ship_to_country' => 'FR', 'net_amount' => 200, 'invoice_date' => '2026-03-31']);
    teRecord($test, 'Q-4', ['ship_to_country' => 'FR', 'net_amount' => 900, 'invoice_date' => '2026-04-01']);
}

test('the quarterly return groups the OSS sales by Member State of consumption and rate', function (): void {
    teSetUp($this);
    teOssQuarter($this);

    $return = $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])
        ->assertCreated()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.period_start_date', '2026-01-01')
        ->assertJsonPath('data.period_end_date', '2026-03-31')
        ->assertJsonPath('data.transaction_count', 3)
        ->assertJsonPath('data.lipe_excluded', true)
        ->json('data');

    $lines = collect($return['lines'])->keyBy('country_iso2');

    expect($return['total_taxable_base_eur'])->toBe('1700.00')
        ->and($return['total_oss_vat_payable_eur'])->toBe('330.00')
        ->and($lines['DE']['vat_rate_applied'])->toBe('19.000')
        ->and($lines['DE']['taxable_base_eur'])->toBe('1500.00')
        ->and($lines['DE']['vat_amount_eur'])->toBe('285.00')
        ->and($lines['DE']['invoice_count'])->toBe(2)
        ->and($lines['FR']['vat_amount_eur'])->toBe('40.00');
});

test('a quarter without OSS sales is not ready and a malformed quarter is refused', function (): void {
    teSetUp($this);

    $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])->assertUnprocessable()->assertJsonPath('code', 'return_not_ready');
    $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q5'])->assertUnprocessable()->assertJsonValidationErrors(['quarter_period']);
    $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'VAT', 'quarter_period' => '2026-Q1'])->assertUnprocessable()->assertJsonValidationErrors(['regime_type']);
});

test('compiling again replaces the draft and the sales of other tenants are never included', function (): void {
    teSetUp($this);
    teOssQuarter($this);

    $first = $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])->assertCreated()->json('data.id');

    teRecord($this, 'Q-5', ['ship_to_country' => 'DE', 'net_amount' => 100, 'invoice_date' => '2026-03-10']);

    $second = $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])->assertCreated()->assertJsonPath('data.transaction_count', 4)->json('data');

    expect($second['id'])->toBe($first)
        ->and(DB::table('tax_engine_oss_returns')->where('quarter_period', '2026-Q1')->whereNull('deleted_at')->count())->toBe(1);

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);
    $this->getJson(TE_API.'/oss-returns')->assertOk()->assertJsonCount(0, 'data');
});

test('the XML of the return is validated against the schema, downloadable and checksummed', function (): void {
    teSetUp($this);
    teOssQuarter($this);
    $id = $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])->json('data.id');

    $this->getJson(TE_API.'/oss-returns/'.$id.'/xml')->assertNotFound()->assertJsonPath('code', 'xml_not_exported');

    $export = $this->postJson(TE_API.'/oss-returns/'.$id.'/export-xml')
        ->assertOk()
        ->assertJsonPath('data.xsd_valid', true)
        ->assertJsonPath('data.schema_version', 'oss-ioss-return-v1')
        ->json('data');

    $download = $this->get(TE_API.'/oss-returns/'.$id.'/xml')->assertOk();
    $xml = $download->streamedContent();

    expect($export['sha256_checksum'])->toBe(hash('sha256', $xml))
        ->and($export['file_name'])->toEndWith('.xml');

    $document = new DOMDocument;
    $document->loadXML($xml);

    expect($document->getElementsByTagNameNS('*', 'Line')->length)->toBe(2)
        ->and($document->schemaValidate(dirname(__DIR__, 3).'/modules/100_InternationalTaxEngine/resources/xsd/oss-ioss-return-v1.xsd'))->toBeTrue();

    $this->getJson(TE_API.'/oss-returns/'.$id)->assertOk()->assertJsonPath('data.status', 'exported');
});

test('a filed return is locked', function (): void {
    teSetUp($this);
    teOssQuarter($this);
    $id = $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])->json('data.id');

    $this->postJson(TE_API.'/oss-returns/'.$id.'/export-xml')->assertOk();
    $this->postJson(TE_API.'/oss-returns/'.$id.'/submit')->assertOk()->assertJsonPath('data.status', 'submitted');
    $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])->assertUnprocessable()->assertJsonPath('code', 'return_locked');
});

test('a return that was never exported cannot be filed', function (): void {
    teSetUp($this);
    teOssQuarter($this);
    $id = $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])->json('data.id');

    $this->postJson(TE_API.'/oss-returns/'.$id.'/submit')->assertUnprocessable();
});

test('the foreign currency sales are converted with the ECB rate of the supply date', function (): void {
    teSetUp($this);
    $this->putJson(TE_API.'/settings', ['oss_voluntary_opt_in' => true])->assertOk();
    $this->postJson(TE_API.'/exchange-rates', ['rates' => [['rate_date' => '2026-02-10', 'currency' => 'PLN', 'rate_per_eur' => '4.2500']]])->assertCreated();

    teRecord($this, 'PL-1', ['ship_to_country' => 'PL', 'currency' => 'PLN', 'net_amount' => 4250, 'invoice_date' => '2026-02-10']);

    $return = $this->postJson(TE_API.'/oss-returns/compile', ['regime_type' => 'OSS_UNION', 'quarter_period' => '2026-Q1'])->assertCreated()->json('data');

    expect($return['total_taxable_base_eur'])->toBe('1000.00')
        ->and($return['total_oss_vat_payable_eur'])->toBe('230.00');
});

test('the cross-border map summarises sales by country and the year of the thresholds', function (): void {
    teSetUp($this);
    teOssQuarter($this);

    $summary = $this->getJson(TE_API.'/cross-border/summary?year=2026')->assertOk()->json('data');
    $countries = collect($summary['countries'])->keyBy('country_iso2');

    expect($countries['DE']['revenue_eur'])->toBe('1500.00')
        ->and($countries['FR']['transaction_count'])->toBe(2)
        ->and($summary['thresholds']['oss']['voluntary_opt_in'])->toBeTrue();
});
