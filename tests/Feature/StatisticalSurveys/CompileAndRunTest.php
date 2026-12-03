<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/StatSurveysSupport.php';

uses(RefreshDatabase::class);

/**
 * A company with 50 000 of goods revenue and 12 000 of service costs in 2026, and the SCI/PMI obligation compiled.
 *
 * @return array{id: string, run: array<string, mixed>}
 */
function ssCompiledSciPmi(object $test): array
{
    ssSetUp($test);
    $revenue = ssAccount($test->tenant, '40.01', 'Ricavi delle vendite di merci');
    $services = ssAccount($test->tenant, '51.01', 'Energia elettrica');
    $bank = ssAccount($test->tenant, '18.01', 'Banca');
    ssEntry($test->tenant, '2026-03-10', [[$bank, 50000, 0], [$revenue, 0, 50000]]);
    ssEntry($test->tenant, '2026-04-12', [[$services, 12000, 0], [$bank, 0, 12000]]);
    $id = ssObligation($test);

    return ['id' => $id, 'run' => ssCompile($test, $id)];
}

test('the ledger balances are mapped into the ISTAT tables and the totals are derived from them', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);

    expect(ssField($run, 'revenues_goods')['rounded_official_value'])->toBe(50000.0)
        ->and(ssField($run, 'cost_services')['rounded_official_value'])->toBe(12000.0)
        ->and(ssField($run, 'revenues_total')['effective_value'])->toBe(50000.0)
        ->and(ssField($run, 'costs_total')['effective_value'])->toBe(12000.0)
        ->and(ssField($run, 'value_added')['effective_value'])->toBe(38000.0)
        ->and($run['plausibility_status'])->toBe('PASSED')
        ->and($run['export_blocked'])->toBeFalse()
        ->and($run['run_number'])->toBe(1)
        ->and($run['obligation']['status'])->toBe('DRAFT_COMPILED');
});

test('the questionnaire is grouped by official section with its translation keys', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);

    $sections = collect($run['sections'])->pluck('section_code')->all();

    expect($sections)->toBe(['SCI_A_REVENUES', 'SCI_B_COSTS', 'SCI_C_VALUE_ADDED', 'SCI_D_PERSONNEL', 'SCI_E_INVESTMENTS', 'SCI_F_RESEARCH', 'SCI_G_LOCAL_UNITS'])
        ->and($run['sections'][0]['label_key'])->toBe('STATSURVEY.SECTION.SCI_A_REVENUES')
        ->and(ssField($run, 'revenues_goods')['field_label_key'])->toBe('STATSURVEY.FIELD.revenues_goods')
        ->and(ssField($run, 'revenues_goods')['unit'])->toBe('EUR')
        ->and(ssField($run, 'revenues_goods')['mapping']['source_domain'])->toBe('ACCOUNTING_GL')
        ->and(ssField($run, 'revenues_goods')['mapping']['rounding_rule'])->toBe('THOUSANDS_EUR')
        ->and(ssField($run, 'value_added')['mapping'])->toBeNull();
});

test('only posted entries inside the reference year count', function (): void {
    ssSetUp($this);
    $revenue = ssAccount($this->tenant, '40.01', 'Ricavi delle vendite di merci');
    $bank = ssAccount($this->tenant, '18.01', 'Banca');
    ssEntry($this->tenant, '2026-03-10', [[$bank, 10000, 0], [$revenue, 0, 10000]]);
    ssEntry($this->tenant, '2025-12-31', [[$bank, 7000, 0], [$revenue, 0, 7000]]);
    ssEntry($this->tenant, '2027-01-02', [[$bank, 9000, 0], [$revenue, 0, 9000]]);

    $run = ssCompile($this, ssObligation($this));

    expect(ssField($run, 'revenues_goods')['rounded_official_value'])->toBe(10000.0);
});

test('every compilation creates a new run and keeps the earlier ones as history', function (): void {
    ['id' => $id] = ssCompiledSciPmi($this);

    $second = ssCompile($this, $id);

    expect($second['run_number'])->toBe(2);
    $this->getJson(SS_API.'/obligations/'.$id.'/runs')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.run_number', 2);
    $this->getJson(SS_API.'/obligations/'.$id)->assertOk()->assertJsonPath('data.latest_run.run_number', 2);
});

test('the drill-down lists the journal lines behind a figure with their account and voucher', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);
    $field = ssField($run, 'revenues_goods');

    $this->getJson(SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'].'/drilldown?per_page=10')
        ->assertOk()
        ->assertJsonPath('data.lineage_kind', 'GL_LINES')
        ->assertJsonPath('data.lineage_summary.record_count', 1)
        ->assertJsonPath('data.formula_key', 'STATSURVEY.FORMULA.ACCOUNTING_GL')
        ->assertJsonPath('data.rows.0.account_code', '40.01')
        ->assertJsonPath('data.rows.0.credit', 50000)
        ->assertJsonPath('data.rows.0.amount', 50000)
        ->assertJsonPath('meta.total', 1)
        ->assertJsonPath('data.columns.0.label_key', 'STATSURVEY.COL.posting_date');
});

test('the drill-down is paginated', function (): void {
    ssSetUp($this);
    $revenue = ssAccount($this->tenant, '40.01', 'Ricavi delle vendite di merci');
    $bank = ssAccount($this->tenant, '18.01', 'Banca');

    foreach (range(1, 7) as $day) {
        ssEntry($this->tenant, '2026-03-'.str_pad((string) $day, 2, '0', STR_PAD_LEFT), [[$bank, 100, 0], [$revenue, 0, 100]]);
    }

    $run = ssCompile($this, ssObligation($this));
    $field = ssField($run, 'revenues_goods');
    $url = SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'].'/drilldown?per_page=3';

    $this->getJson($url.'&page=1')->assertOk()->assertJsonCount(3, 'data.rows')->assertJsonPath('meta.total', 7)->assertJsonPath('meta.last_page', 3);
    $this->getJson($url.'&page=3')->assertOk()->assertJsonCount(1, 'data.rows');
});

test('a derived total has no drill-down rows but lists its components', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);
    $field = ssField($run, 'value_added');

    $this->getJson(SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'].'/drilldown')
        ->assertOk()
        ->assertJsonPath('data.formula_key', 'STATSURVEY.FORMULA.DERIVED')
        ->assertJsonCount(0, 'data.rows')
        ->assertJsonPath('data.lineage_summary.components.0', 'revenues_total');
});

test('an override needs a reason and flows into the derived totals', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);
    $field = ssField($run, 'revenues_goods');
    $url = SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'];

    $this->patchJson($url, ['manual_override_value' => 70000])->assertUnprocessable()->assertJsonValidationErrors(['override_reason']);

    $response = $this->patchJson($url, ['manual_override_value' => 70000, 'override_reason' => 'Late invoice booked in the next ledger'])->assertOk();
    $updated = ssField((array) $response->json('data'), 'revenues_goods');

    expect($updated['is_overridden'])->toBeTrue()
        ->and($updated['manual_override_value'])->toBe(70000.0)
        ->and($updated['effective_value'])->toBe(70000.0)
        ->and($updated['computed_raw_value'])->toBe(50000.0)
        ->and($updated['override_reason'])->toBe('Late invoice booked in the next ledger')
        ->and(ssField((array) $response->json('data'), 'revenues_total')['effective_value'])->toBe(70000.0)
        ->and(ssField((array) $response->json('data'), 'value_added')['effective_value'])->toBe(58000.0);
});

test('clearing an override restores the computed value', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);
    $field = ssField($run, 'revenues_goods');
    $url = SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'];
    $this->patchJson($url, ['manual_override_value' => 70000, 'override_reason' => 'Test'])->assertOk();

    $response = $this->patchJson($url, ['manual_override_value' => null, 'override_reason' => null])->assertOk();

    expect(ssField((array) $response->json('data'), 'revenues_goods')['is_overridden'])->toBeFalse()
        ->and(ssField((array) $response->json('data'), 'value_added')['effective_value'])->toBe(38000.0);
});

test('an override is rounded with the official rule of the field', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);
    $field = ssField($run, 'revenues_goods');

    $response = $this->patchJson(SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'], ['manual_override_value' => 70499, 'override_reason' => 'Rounding'])->assertOk();

    expect(ssField((array) $response->json('data'), 'revenues_goods')['manual_override_value'])->toBe(70000.0);
});

test('a hand-typed total that breaks the value added reconciliation fails the plausibility engine', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);
    $field = ssField($run, 'value_added');

    $response = $this->patchJson(SS_API.'/runs/'.$run['id'].'/fields/'.$field['id'], ['manual_override_value' => 99000, 'override_reason' => 'Test mismatch'])->assertOk();
    $data = (array) $response->json('data');
    $check = collect($data['plausibility_results'])->firstWhere('code', 'VALUE_ADDED');

    expect($data['plausibility_status'])->toBe('FAILED')
        ->and($data['export_blocked'])->toBeTrue()
        ->and($data['obligation']['status'])->toBe('PLAUSIBILITY_WARNING')
        ->and($check['severity'])->toBe('ERROR')
        ->and((float) $check['expected'])->toBe(38000.0)
        ->and((float) $check['actual'])->toBe(99000.0)
        ->and($check['message'])->toContain('99000')
        ->and($check['field_codes'])->toContain('value_added')
        ->and(ssField($data, 'value_added')['has_plausibility_flag'])->toBeTrue();

    $this->getJson(SS_API.'/runs/'.$run['id'].'/export')->assertUnprocessable()->assertJsonPath('code', 'export_blocked');
});

test('a field of another run or company is not found', function (): void {
    ['run' => $run] = ssCompiledSciPmi($this);
    $other = ssCompile($this, ssObligation($this, ['survey_code' => 'ISTAT_FOI', 'periodicity' => 'MONTHLY', 'reference_period' => '2026-12']));
    $foreign = ssField($other, 'turnover_total');

    $this->getJson(SS_API.'/runs/'.$run['id'].'/fields/'.$foreign['id'].'/drilldown')->assertNotFound()->assertJsonPath('code', 'field_not_found');
    $this->patchJson(SS_API.'/runs/'.$run['id'].'/fields/'.$foreign['id'], ['manual_override_value' => 1, 'override_reason' => 'x'])->assertNotFound();

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(SS_API.'/runs/'.$run['id'])->assertNotFound();
});

test('the geographic split of the turnover follows the country of the customer and credit notes reduce it', function (): void {
    ssSetUp($this);
    ssInvoice($this->tenant, 'IT', '2026-12-10', 1000);
    ssInvoice($this->tenant, 'IT', '2026-12-12', 100, 'credit_note');
    ssInvoice($this->tenant, 'DE', '2026-12-15', 2000);
    ssInvoice($this->tenant, 'US', '2026-12-20', 500);
    ssInvoice($this->tenant, 'FR', '2027-01-05', 800);

    $run = ssCompile($this, ssObligation($this, ['survey_code' => 'ISTAT_FOI', 'periodicity' => 'MONTHLY', 'reference_period' => '2026-12']));

    expect(ssField($run, 'turnover_domestic')['effective_value'])->toBe(900.0)
        ->and(ssField($run, 'turnover_eurozone')['effective_value'])->toBe(2000.0)
        ->and(ssField($run, 'turnover_extra_eu')['effective_value'])->toBe(500.0)
        ->and(ssField($run, 'turnover_total')['effective_value'])->toBe(3400.0)
        ->and($run['plausibility_status'])->toBe('PASSED');
});

test('the VELA survey counts the positions, hires and the wages of the quarter', function (): void {
    ssSetUp($this);
    $first = ssEmployee($this->tenant, 'E1', ['hire_date' => '2020-01-01']);
    $second = ssEmployee($this->tenant, 'E2', ['hire_date' => '2026-02-01', 'fte_ratio' => 0.5]);
    ssEmployee($this->tenant, 'E3', ['hire_date' => '2019-01-01', 'termination_date' => '2026-02-15']);

    foreach ([1, 2, 3] as $month) {
        ssPayslip($this->tenant, $first, 2026, $month, 3000, 600);
    }

    ssPayslip($this->tenant, $second, 2026, 2, 1500, 300);
    ssPayslip($this->tenant, $second, 2026, 3, 1500, 300);

    $run = ssCompile($this, ssObligation($this, ['survey_code' => 'ISTAT_VELA', 'periodicity' => 'QUARTERLY', 'reference_period' => '2026-Q1']));

    expect(ssField($run, 'occupied_start')['effective_value'])->toBe(2.0)
        ->and(ssField($run, 'hires')['effective_value'])->toBe(1.0)
        ->and(ssField($run, 'terminations')['effective_value'])->toBe(1.0)
        ->and(ssField($run, 'occupied_end')['effective_value'])->toBe(2.0)
        ->and(ssField($run, 'fte_total')['effective_value'])->toBe(1.5)
        ->and(ssField($run, 'gross_wages_total')['effective_value'])->toBe(12000.0)
        ->and(ssField($run, 'social_charges_total')['effective_value'])->toBe(2400.0)
        ->and(collect($run['plausibility_results'])->firstWhere('code', 'WORKFORCE_FLOW')['severity'])->toBe('OK');
});

test('BESTA splits the staff at quarter end by gender and activity rate', function (): void {
    ssSetUp($this, country: 'CH');
    ssEmployee($this->tenant, 'E1', ['gender' => 'male', 'fte_ratio' => 1]);
    ssEmployee($this->tenant, 'E2', ['gender' => 'F', 'fte_ratio' => 0.6]);
    ssEmployee($this->tenant, 'E3', ['gender' => 'F', 'fte_ratio' => 0.3]);

    $run = ssCompile($this, ssObligation($this, ['authority' => 'UST_BFS_CH', 'survey_code' => 'BESTA', 'periodicity' => 'QUARTERLY', 'reference_period' => '2026-Q4']));

    expect(ssField($run, 'headcount_total')['effective_value'])->toBe(3.0)
        ->and(ssField($run, 'headcount_male')['effective_value'])->toBe(1.0)
        ->and(ssField($run, 'headcount_female')['effective_value'])->toBe(2.0)
        ->and(ssField($run, 'headcount_full_time')['effective_value'])->toBe(1.0)
        ->and(ssField($run, 'headcount_part_time_1')['effective_value'])->toBe(1.0)
        ->and(ssField($run, 'headcount_part_time_2')['effective_value'])->toBe(1.0)
        ->and(ssField($run, 'fte_total')['effective_value'])->toBe(1.9)
        ->and($run['plausibility_status'])->toBe('PASSED');
});

test('the wage structure survey standardises the October wages to a full time position', function (): void {
    ssSetUp($this, country: 'CH');
    $full = ssEmployee($this->tenant, 'E1', ['gender' => 'M', 'nationality' => 'CH', 'fte_ratio' => 1]);
    $part = ssEmployee($this->tenant, 'E2', ['gender' => 'F', 'nationality' => 'DE', 'fte_ratio' => 0.5]);
    ssPayslip($this->tenant, $full, 2026, 10, 6000);
    ssPayslip($this->tenant, $part, 2026, 10, 2500);
    ssPayslip($this->tenant, $part, 2026, 9, 2500);

    $run = ssCompile($this, ssObligation($this, ['authority' => 'UST_BFS_CH', 'survey_code' => 'LSE_RSS', 'periodicity' => 'BIENNIAL_EVEN_YEARS', 'reference_period' => '2026', 'mandatory_deadline' => '2026-12-15']));

    expect(ssField($run, 'employees_total')['effective_value'])->toBe(2.0)
        ->and(ssField($run, 'permit_ch')['effective_value'])->toBe(1.0)
        ->and(ssField($run, 'gross_salary_total')['effective_value'])->toBe(8500.0)
        ->and(ssField($run, 'base_salary_total')['effective_value'])->toBe(8500.0)
        ->and(ssField($run, 'fte_total')['effective_value'])->toBe(1.5)
        // 6000 / 1 + 2500 / 0.5 = 11 000 standardised, 5 500 on average
        ->and(ssField($run, 'standardized_gross_total')['effective_value'])->toBe(11000.0)
        ->and(ssField($run, 'standardized_gross_avg')['effective_value'])->toBe(5500.0)
        ->and(ssField($run, 'activity_rate_avg')['effective_value'])->toBe(75.0);
});

test('the value added survey maps the Swiss KMU chart of accounts', function (): void {
    ssSetUp($this, country: 'CH');
    $revenue = ssAccount($this->tenant, '3200', 'Handelserlös', 'ch_kmu_pme');
    $material = ssAccount($this->tenant, '4200', 'Handelswarenaufwand', 'ch_kmu_pme');
    $rent = ssAccount($this->tenant, '6000', 'Raumaufwand', 'ch_kmu_pme');
    $bank = ssAccount($this->tenant, '1020', 'Bank', 'ch_kmu_pme');
    ssEntry($this->tenant, '2026-06-30', [[$bank, 900000, 0], [$revenue, 0, 900000]]);
    ssEntry($this->tenant, '2026-07-31', [[$material, 400000, 0], [$bank, 0, 400000]]);
    ssEntry($this->tenant, '2026-08-31', [[$rent, 100000, 0], [$bank, 0, 100000]]);

    $run = ssCompile($this, ssObligation($this, ['authority' => 'UST_BFS_CH', 'survey_code' => 'WS']));

    expect(ssField($run, 'operating_revenue')['effective_value'])->toBe(900000.0)
        ->and(ssField($run, 'goods_materials')['effective_value'])->toBe(400000.0)
        ->and(ssField($run, 'external_services')['effective_value'])->toBe(100000.0)
        ->and(ssField($run, 'gross_value_added')['effective_value'])->toBe(400000.0)
        ->and(ssField($run, 'gross_value_added')['unit'])->toBe('CHF')
        ->and($run['plausibility_status'])->toBe('PASSED');
});

test('the vacancies are the open positions of the recruiting module at the end of the period', function (): void {
    ssSetUp($this, country: 'CH');
    ssEmployee($this->tenant, 'E1');
    ssEmployee($this->tenant, 'E2');
    $position = (string) Str::uuid7();
    DB::table('hr_positions')->insert(['id' => $position, 'tenant_id' => $this->tenant->id, 'code' => 'POS1', 'title' => 'Engineer', 'created_at' => now(), 'updated_at' => now()]);
    DB::table('rec_job_openings')->insert([
        ['id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'reference' => 'J1', 'position_id' => $position, 'location_site' => 'HQ', 'status' => 'published', 'openings_count' => 2, 'hires_count' => 1, 'published_at' => '2026-09-01 08:00:00', 'closed_at' => null, 'created_at' => now(), 'updated_at' => now()],
        ['id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'reference' => 'J2', 'position_id' => $position, 'location_site' => 'HQ', 'status' => 'published', 'openings_count' => 1, 'hires_count' => 0, 'published_at' => '2026-09-01 08:00:00', 'closed_at' => '2026-11-01 08:00:00', 'created_at' => now(), 'updated_at' => now()],
        ['id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'reference' => 'J3', 'position_id' => $position, 'location_site' => 'HQ', 'status' => 'draft', 'openings_count' => 4, 'hires_count' => 0, 'published_at' => null, 'closed_at' => null, 'created_at' => now(), 'updated_at' => now()],
    ]);

    $run = ssCompile($this, ssObligation($this, ['authority' => 'UST_BFS_CH', 'survey_code' => 'BESTA', 'periodicity' => 'QUARTERLY', 'reference_period' => '2026-Q3']));

    // J1 has one open position at 30 September; J2 is still open then, J3 is a draft
    expect(ssField($run, 'vacancies_open')['effective_value'])->toBe(2.0);
});
