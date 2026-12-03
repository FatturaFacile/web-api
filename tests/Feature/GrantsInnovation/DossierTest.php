<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/GrantsSupport.php';

uses(RefreshDatabase::class);

test('a dossier gets its energy class, the credit and the rate from the Art. 38 brackets', function (): void {
    grSetUp($this);
    $project = grProject($this);

    $dossier = grDossier($this, $project['id']);

    expect($dossier['energy_reduction_tier'])->toBe('tier_1')
        ->and($dossier['calculated_tax_credit_amount'])->toEqual(350000)
        ->and($dossier['calculated_tax_credit_rate'])->toEqual(35)
        ->and($dossier['status'])->toBe('draft')
        ->and($dossier['gse_ex_ante_status'])->toBe('not_submitted')
        ->and($dossier['interconnection_verified'])->toBeFalse()
        ->and($dossier['project']['code'])->toBe($project['code'])
        ->and($dossier['compliance_pillars_state'])->toBeNull();
});

test('the ENEA photovoltaic tier enhances the cost of the modules and changing the figures recalculates the credit', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $dossier = grDossier($this, $project['id'], ['pv_investment_amount' => 100000, 'pv_module_enea_registry_tier' => 'tier_130']);

    expect($dossier['pv_bonus_amount'])->toEqual(30000)->and($dossier['calculated_tax_credit_amount'])->toEqual(360500);

    $updated = $this->putJson(GR_API.'/dossiers/'.$dossier['id'], grDossierPayload(['investment_amount' => 3_000_000, 'energy_reduction_facility_pct' => 12]))
        ->assertOk()->json('data');

    // class III: 2.5M x 45% + 0.5M x 25%
    expect($updated['energy_reduction_tier'])->toBe('tier_3')->and($updated['calculated_tax_credit_amount'])->toEqual(1250000)->and($updated['pv_bonus_amount'])->toEqual(0);
});

test('the process measure alone can give the class and a dossier below the thresholds earns nothing', function (): void {
    grSetUp($this);
    $project = grProject($this);

    $process = grDossier($this, $project['id'], ['energy_reduction_facility_pct' => null, 'energy_reduction_process_pct' => 11]);
    expect($process['energy_reduction_tier'])->toBe('tier_2')->and($process['calculated_tax_credit_amount'])->toEqual(400000);

    $below = $this->putJson(GR_API.'/dossiers/'.$process['id'], grDossierPayload(['energy_reduction_facility_pct' => 2, 'energy_reduction_process_pct' => null]))->assertOk()->json('data');
    expect($below['energy_reduction_tier'])->toBe('none')->and($below['calculated_tax_credit_amount'])->toEqual(0);

    $this->postJson(GR_API.'/dossiers/'.$below['id'].'/ex-ante', ['protocol' => 'GSE-1', 'date' => '2026-12-10', 'status' => 'accepted'])
        ->assertUnprocessable()->assertJsonPath('code', 'energy_threshold_not_met');
});

test('the simulator answers without saving anything', function (): void {
    grSetUp($this);

    $result = $this->postJson(GR_API.'/dossiers/simulate', grDossierPayload(['investment_amount' => 3_000_000]))->assertOk()->json('data');

    expect($result['tier'])->toBe('tier_1')
        ->and($result['credit_amount'])->toEqual(950000)
        ->and(array_column($result['brackets'], 'credit'))->toEqual([875000, 75000, 0])
        ->and($result['quotas'])->toHaveCount(5)
        ->and(array_sum(array_column($result['quotas'], 'amount')))->toEqual(950000)
        ->and(DB::table('grants_transition50_dossiers')->count())->toBe(0);
});

test('only a Transizione 5.0 project opens a dossier', function (): void {
    grSetUp($this);
    $swiss = grSwissProject($this);

    $this->postJson(GR_API.'/projects/'.$swiss['id'].'/dossiers', grDossierPayload())->assertUnprocessable()->assertJsonPath('code', 'dossier_project_type');
    $this->postJson(GR_API.'/projects/'.Str::uuid().'/dossiers', grDossierPayload())->assertNotFound()->assertJsonPath('code', 'project_not_found');
});

test('the GSE and certification steps must follow their order', function (): void {
    grSetUp($this);
    $dossier = grDossier($this, grProject($this)['id'], ['fixed_asset_id' => (string) Str::uuid()]);
    $path = GR_API.'/dossiers/'.$dossier['id'];

    $this->postJson($path.'/interconnection', ['date' => '2027-01-15', 'verified' => true])->assertUnprocessable()->assertJsonPath('code', 'ex_ante_required');
    $this->postJson($path.'/ex-post', ['protocol' => 'GSE-2', 'date' => '2027-01-16', 'status' => 'submitted'])->assertUnprocessable()->assertJsonPath('code', 'ex_post_requires_interconnection');
    $this->postJson($path.'/auditor-certification', ['reference' => 'REV-1', 'date' => '2027-01-17', 'certified' => true])->assertUnprocessable()->assertJsonPath('code', 'ex_post_requires_interconnection');

    $exAnte = $this->postJson($path.'/ex-ante', ['protocol' => 'GSE-1', 'date' => '2026-12-10', 'status' => 'accepted'])->assertOk()->json('data');
    expect($exAnte['status'])->toBe('ex_ante')->and($exAnte['gse_ex_ante_protocol'])->toBe('GSE-1');

    $inter = $this->postJson($path.'/interconnection', ['date' => '2027-01-15', 'verified' => true, 'iot_device_id' => (string) Str::uuid()])->assertOk()->json('data');
    expect($inter['status'])->toBe('active')->and($inter['interconnection_verified'])->toBeTrue()->and($inter['iot_device_id'])->not->toBeNull();

    $this->postJson($path.'/ex-post', ['protocol' => 'GSE-2', 'date' => '2027-01-16', 'status' => 'submitted'])->assertOk()->assertJsonPath('data.gse_ex_post_status', 'submitted');
    $this->postJson($path.'/auditor-certification', ['reference' => 'REV-1', 'date' => '2027-01-17', 'certified' => true])->assertOk()->assertJsonPath('data.auditor_certified', true);
});

test('the interconnection needs the asset of the register', function (): void {
    grSetUp($this);
    $dossier = grDossier($this, grProject($this)['id']);

    $this->postJson(GR_API.'/dossiers/'.$dossier['id'].'/interconnection', ['date' => '2027-01-15', 'verified' => true])->assertUnprocessable()->assertJsonPath('code', 'asset_required');
});

test('the five pillars light up as the evidence arrives', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $dossier = grDossier($this, $project['id'], ['fixed_asset_id' => grAsset($this)]);
    $path = GR_API.'/dossiers/'.$dossier['id'];

    $empty = $this->getJson($path.'/pillars')->assertOk()->json('data.pillars');
    expect($empty['order'])->toBe(['light' => 'red', 'reason' => 'no_orders'])
        ->and($empty['invoices']['reason'])->toBe('no_invoices_checked')
        ->and($empty['delivery']['reason'])->toBe('not_interconnected')
        ->and($empty['appraisal']['reason'])->toBe('appraisal_missing')
        ->and($empty['f24_oic16']['reason'])->toBe('not_synchronised');

    $orderId = (string) Str::uuid();
    $this->postJson(GR_API.'/projects/'.$project['id'].'/purchase-orders', ['purchase_order_id' => $orderId])->assertCreated();
    expect($this->getJson($path.'/pillars')->json('data.pillars.order.reason'))->toBe('orders_not_annotated');
    $this->getJson(GR_API.'/purchase-orders/'.$orderId.'/annotation')->assertOk();
    $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml()])->assertCreated();

    grUnlock($this, $dossier['id']);
    $this->postJson($path.'/sync', [])->assertOk();

    $state = $this->getJson($path.'/pillars')->assertOk()->json('data');
    expect(array_column($state['pillars'], 'light'))->toBe(['green', 'green', 'amber', 'green', 'green'])
        ->and($state['pillars']['delivery']['reason'])->toBe('iot_missing')
        ->and($state['overall'])->toBe('amber');

    // The stored state of the dossier is the last evaluation.
    expect($this->getJson($path)->json('data.compliance_pillars_state.overall'))->toBe('amber');
});

test('the dossier cannot close while an invoice misses the CUP or the clause and closes after the regularisation', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $dossier = grDossier($this, $project['id']);
    $path = GR_API.'/dossiers/'.$dossier['id'];

    $check = $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['cup' => null])])->assertCreated()->json('data');

    $this->postJson($path.'/close')->assertUnprocessable()->assertJsonPath('code', 'close_blocked_invoice_anomalies')->assertJsonPath('context.count', 1)
        ->assertJsonPath('detail', 'Closure blocked: 1 invoices without CUP or clause still to regularise.');

    $this->postJson(GR_API.'/invoice-checks/'.$check['id'].'/regularization', ['document_type' => 'TD20'])->assertOk();
    $this->postJson(GR_API.'/invoice-checks/'.$check['id'].'/regularization/complete', [])->assertOk();

    $closed = $this->postJson($path.'/close')->assertOk()->json('data');
    expect($closed['status'])->toBe('closed')->and($closed['closed_at'])->not->toBeNull();

    $this->putJson($path, grDossierPayload())->assertUnprocessable()->assertJsonPath('code', 'dossier_closed');
    $this->postJson($path.'/close')->assertUnprocessable()->assertJsonPath('code', 'dossier_closed');
});

test('the dossiers of the company are listed by project and the other company sees none', function (): void {
    grSetUp($this);
    $first = grProject($this, ['code' => 'P-1']);
    $second = grProject($this, ['code' => 'P-2']);
    $a = grDossier($this, $first['id']);
    grDossier($this, $second['id']);

    expect($this->getJson(GR_API.'/dossiers')->json('data'))->toHaveCount(2);
    expect(collect($this->getJson(GR_API.'/dossiers?project_id='.$first['id'])->json('data'))->pluck('id')->all())->toBe([$a['id']]);
    $this->getJson(GR_API.'/dossiers/'.Str::uuid())->assertNotFound()->assertJsonPath('code', 'dossier_not_found');

    treasuryActor($this, 'accountant', $this->otherTenant);
    expect($this->getJson(GR_API.'/dossiers')->json('data'))->toBe([]);
    $this->getJson(GR_API.'/dossiers/'.$a['id'])->assertNotFound();
});

test('the dashboard sums the investments, the credits, the F24 ceiling and the alerts', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $dossier = grDossier($this, $project['id'], ['fixed_asset_id' => grAsset($this)]);
    $this->postJson(GR_API.'/invoice-checks/scan', ['project_id' => $project['id'], 'xml' => grInvoiceXml(['causale' => 'Fornitura'])])->assertCreated();
    $this->postJson(GR_API.'/dossiers/'.$dossier['id'].'/sync', ['first_quota_year' => 2027])->assertOk();

    $data = $this->getJson(GR_API.'/dashboard')->assertOk()->json('data');

    expect($data['kpis']['subsidized_investments'])->toEqual(1000000)
        ->and($data['kpis']['accrued_tax_credits'])->toEqual(350000)
        ->and($data['kpis']['available_f24_ceiling'])->toEqual(0)
        ->and($data['kpis']['locked_f24_ceiling'])->toEqual(350000)
        ->and($data['kpis']['open_invoice_anomalies'])->toBe(1)
        ->and($data['kpis']['blocked_compliance_alerts'])->toBeGreaterThanOrEqual(2)
        ->and($data['assets'])->toHaveCount(1)
        ->and($data['assets'][0]['dossier_id'])->toBe($dossier['id'])
        ->and($data['assets'][0]['pillars']['invoices']['reason'])->toBe('invoice_anomalies')
        ->and($data['assets'][0]['overall'])->toBe('red')
        ->and($data['swiss_projects'])->toBe([]);
});
