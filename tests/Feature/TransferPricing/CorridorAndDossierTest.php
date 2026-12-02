<?php

declare(strict_types=1);

use Database\Seeders\TransferPricingReferenceDataSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/TransferPricingSupport.php';

uses(RefreshDatabase::class);

/**
 * An invoiced run of the scenario (markup 5%) and an active agreement on the DOMESTIC axis. Returns the agreement id.
 */
function tpInvoicedScenario(object $test, array $agreementOverrides = []): string
{
    $center = tpCostCenter($test->provider, 'SHARED');
    tpScenarioCosts($test, $center);
    $agreement = tpAgreement($test, $center, $agreementOverrides + ['jurisdiction_axis' => 'CH_IT']);
    $run = $test->postJson(TP_API.'/runs', tpRunPayload($agreement))->assertCreated()->json('data');
    $test->postJson(TP_API.'/runs/'.$run['id'].'/approve')->assertOk();

    return $agreement;
}

test('the shared reference corridors are read-only and the own studies are editable', function (): void {
    tpSetUp($this);
    (new TransferPricingReferenceDataSeeder)->run();

    $global = $this->getJson(TP_API.'/benchmarks?fiscal_year=2027&service_category=MANAGEMENT_FEES&profit_level_indicator=NET_COST_PLUS')->assertOk()->json('data.0');
    expect($global['is_global'])->toBeTrue();

    $payload = ['service_category' => 'IT', 'tp_method' => 'COST_PLUS', 'profit_level_indicator' => 'NET_COST_PLUS', 'fiscal_year' => 2027, 'jurisdiction_axis' => 'CH_IT', 'study_reference' => 'Own study',
        'sample_size' => 12, 'min_value' => 1, 'q1_value' => 3, 'median_value' => 5, 'q3_value' => 7, 'max_value' => 9];

    $this->putJson(TP_API.'/benchmarks/'.$global['id'], $payload)->assertForbidden();
    $own = (string) $this->postJson(TP_API.'/benchmarks', $payload)->assertCreated()->json('data.id');
    $this->putJson(TP_API.'/benchmarks/'.$own, ['q1_value' => 0.5])->assertUnprocessable();
    $this->putJson(TP_API.'/benchmarks/'.$own, ['median_value' => 5.5])->assertOk()->assertJsonPath('data.median_value', 5.5);
    $this->deleteJson(TP_API.'/benchmarks/'.$own)->assertOk();
});

test('the monitor flags a margin outside the interquartile range and computes the true-up to the median', function (): void {
    tpSetUp($this, 'owner');
    $agreement = tpInvoicedScenario($this);
    $payload = ['service_category' => 'MANAGEMENT_FEES', 'tp_method' => 'COST_PLUS', 'profit_level_indicator' => 'NET_COST_PLUS', 'fiscal_year' => 2027, 'jurisdiction_axis' => 'CH_IT',
        'study_reference' => 'Group study 2027', 'sample_size' => 30, 'min_value' => 4, 'q1_value' => 7, 'median_value' => 8, 'q3_value' => 10, 'max_value' => 12];
    $this->postJson(TP_API.'/benchmarks', $payload)->assertCreated();

    $monitor = $this->getJson(TP_API.'/corridor-monitor?fiscal_year=2027&as_of=2027-12-31&buffer_pct=10')->assertOk()->json('data');
    $entry = collect($monitor['entries'])->firstWhere('agreement_id', $agreement);
    $primary = collect($entry['indicators'])->firstWhere('primary', true);

    // Markup 50.00 on an eligible base of 1000.00 is 5.00%, below Q1 = 7.00.
    expect($entry['alert'])->toBeTrue()
        ->and($primary['indicator'])->toBe('NET_COST_PLUS')
        ->and($primary['ytd']['value'])->toBe(5.0)
        ->and($primary['ytd']['status'])->toBe('OUT_OF_RANGE_BELOW_Q1')
        ->and($primary['adjustment']['direction'])->toBe('TRUE_UP')
        ->and($primary['adjustment']['adjustment_amount'])->toBe('30.00');

    $this->postJson(TP_API.'/agreements/'.$agreement.'/year-end-adjustment/preview', ['fiscal_year' => 2027])->assertOk()->assertJsonPath('adjustment.adjustment_amount', '30.00');

    $adjustment = $this->postJson(TP_API.'/agreements/'.$agreement.'/year-end-adjustment', ['fiscal_year' => 2027])->assertCreated()
        ->assertJsonPath('data.run_type', 'YEAR_END_ADJUSTMENT')
        ->assertJsonPath('data.total_recharge_amount', '30.00')
        ->json('data');

    $this->postJson(TP_API.'/agreements/'.$agreement.'/year-end-adjustment', ['fiscal_year' => 2027])->assertUnprocessable()->assertJsonPath('code', 'adjustment_exists');

    $this->postJson(TP_API.'/runs/'.$adjustment['id'].'/approve')->assertOk()->assertJsonPath('data.status', 'INVOICED');
});

test('a margin inside the range, but near its boundary, raises a warning and no alert', function (): void {
    tpSetUp($this, 'owner');
    $agreement = tpInvoicedScenario($this);
    $this->postJson(TP_API.'/benchmarks', ['service_category' => 'MANAGEMENT_FEES', 'tp_method' => 'COST_PLUS', 'profit_level_indicator' => 'NET_COST_PLUS', 'fiscal_year' => 2027, 'jurisdiction_axis' => 'CH_IT',
        'study_reference' => 'Group study 2027', 'min_value' => 1, 'q1_value' => 4.9, 'median_value' => 6, 'q3_value' => 9, 'max_value' => 12])->assertCreated();

    $entry = collect($this->getJson(TP_API.'/corridor-monitor?fiscal_year=2027&as_of=2027-12-31&buffer_pct=10')->json('data.entries'))->firstWhere('agreement_id', $agreement);
    $primary = collect($entry['indicators'])->firstWhere('primary', true);

    expect($primary['ytd']['status'])->toBe('WARNING_NEAR_BOUNDARY')->and($entry['alert'])->toBeFalse();
});

test('the dossier of an approved run documents the cost base, the benefit test and the withholding tax risk, and exports to CSV, XLSX and PDF', function (): void {
    tpSetUp($this, 'owner');
    $center = tpCostCenter($this->provider, 'SHARED');
    tpScenarioCosts($this, $center);
    $agreement = tpAgreement($this, $center, ['jurisdiction_axis' => 'CH_IT']);
    $run = $this->postJson(TP_API.'/runs', tpRunPayload($agreement))->assertCreated()->json('data');
    $this->postJson(TP_API.'/runs/'.$run['id'].'/approve')->assertOk();

    $dossier = $this->getJson(TP_API.'/runs/'.$run['id'].'/dossier')->assertOk()->json('data');
    $reconciliation = $dossier['it_country_file']['cost_base_reconciliation'][0];

    expect($dossier['status'])->toBe('LOCKED')
        ->and($reconciliation['total_costs'])->toBe('1600.00')
        ->and($reconciliation['excluded_shareholder'])->toBe('400.00')
        ->and($reconciliation['pass_through'])->toBe('200.00')
        ->and($reconciliation['eligible_base'])->toBe('1000.00')
        ->and($reconciliation['markup'])->toBe('50.00')
        ->and($dossier['ch_estv_dossier']['withholding_tax_risk']['rate'])->toBe(35)
        ->and($dossier['ch_estv_dossier']['benefit_test'][0]['verified'])->toBeTrue()
        ->and($dossier['benefit_test_evidence']['invoice_schedule'])->toHaveCount(1);

    $this->postJson(TP_API.'/dossiers/'.$dossier['id'].'/verify', ['note' => 'Checked by the tax advisor'])->assertOk()->assertJsonPath('data.status', 'LOCKED');

    $this->get(TP_API.'/dossiers/'.$dossier['id'].'/export?format=csv&section=it')->assertOk()->assertHeader('Content-Type', 'text/csv; charset=UTF-8');
    $this->get(TP_API.'/dossiers/'.$dossier['id'].'/export?format=xlsx&section=ch')->assertOk();
    $this->get(TP_API.'/dossiers/'.$dossier['id'].'/export?format=pdf&section=all')->assertOk()->assertHeader('Content-Type', 'application/pdf');
    $this->get(TP_API.'/dossiers/'.$dossier['id'].'/export?format=xml')->assertUnprocessable();

    $this->getJson(TP_API.'/dossiers/fiscal-year/2027')->assertOk()->assertJsonPath('data.scope', 'FISCAL_YEAR');
    $this->postJson(TP_API.'/dossiers/fiscal-year/2027/generate')->assertOk()->assertJsonPath('data.scope', 'FISCAL_YEAR');
});

test('an unverified benefit test and a duplicated cost put the amount at risk of the 35 percent withholding tax', function (): void {
    tpSetUp($this, 'owner');
    $center = tpCostCenter($this->provider, 'SHARED');
    tpScenarioCosts($this, $center);
    $agreement = tpAgreement($this, $center, [], false);
    $run = $this->postJson(TP_API.'/runs', tpRunPayload($agreement))->assertCreated()->json('data');

    $dossier = $this->postJson(TP_API.'/runs/'.$run['id'].'/dossier/generate')->assertOk()->json('data');
    $risk = $dossier['ch_estv_dossier']['withholding_tax_risk'];

    expect($risk['reasons'])->toContain('benefit_test_not_verified')
        ->and($risk['at_risk_amount'])->toBe('1250.00')
        ->and($risk['exposure_amount'])->toBe('437.50');
});
