<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Models\SalesInvoice;

require_once __DIR__.'/TransferPricingSupport.php';

uses(RefreshDatabase::class);

test('an agreement needs a shared cost center to be activated and its benefit test is verified only with every point ticked', function (): void {
    tpSetUp($this);
    $center = tpCostCenter($this->provider, 'SHARED');
    $id = (string) $this->postJson(TP_API.'/agreements', tpAgreementPayload($this, $center, ['shared_cost_center_ids' => []]))->assertCreated()->json('data.id');

    $this->postJson(TP_API.'/agreements/'.$id.'/activate')->assertUnprocessable()->assertJsonPath('code', 'shared_centers_required');

    $this->postJson(TP_API.'/agreements/'.$id.'/benefit-test', ['verified' => true, 'checklist' => [['key' => 'service_actually_rendered', 'checked' => true]]])
        ->assertOk()
        ->assertJsonPath('data.benefit_test_verified', false);
});

test('the preview builds the cost base waterfall: shareholder costs out, pass-through at cost, mark-up on the eligible base only', function (): void {
    tpSetUp($this);
    $center = tpCostCenter($this->provider, 'SHARED');
    tpScenarioCosts($this, $center);
    $agreement = tpAgreement($this, $center);

    $preview = $this->postJson(TP_API.'/runs/preview', tpRunPayload($agreement))->assertOk()->json('data');

    expect($preview['header']['total_raw_costs'])->toBe('1600.00')
        ->and($preview['header']['excluded_shareholder_costs'])->toBe('400.00')
        ->and($preview['header']['passthrough_costs'])->toBe('200.00')
        ->and($preview['header']['eligible_cost_base'])->toBe('1000.00')
        ->and($preview['header']['applied_markup_amount'])->toBe('50.00')
        ->and($preview['header']['total_recharge_amount'])->toBe('1250.00')
        ->and($preview['by_agreement'][0]['share_pct'])->toBe(100.0)
        ->and($preview['invoices_preview'][0]['items'])->toHaveCount(3);

    expect(DB::table('tp_allocation_runs')->count())->toBe(0);
});

test('a cost reclassified with an audit note moves in the waterfall, and a reclassification without a note is refused', function (): void {
    tpSetUp($this);
    $center = tpCostCenter($this->provider, 'SHARED');
    tpScenarioCosts($this, $center);
    $board = tpLedger($this->provider, $center, '100.00', 'Quarterly review');
    $agreement = tpAgreement($this, $center);
    $run = $this->postJson(TP_API.'/runs', tpRunPayload($agreement))->assertCreated()->assertJsonPath('data.status', 'SIMULATED')->json('data');

    $this->putJson(TP_API.'/runs/'.$run['id'].'/lines/reclassify', ['source_reference_id' => $board->id, 'classification' => 'SHAREHOLDER_COST_EXCLUDED', 'note' => ''])->assertUnprocessable();

    $this->putJson(TP_API.'/runs/'.$run['id'].'/lines/reclassify', ['source_reference_id' => $board->id, 'classification' => 'SHAREHOLDER_COST_EXCLUDED', 'note' => 'Parent governance, not a service'])
        ->assertOk()
        ->assertJsonPath('data.excluded_shareholder_costs', '500.00')
        ->assertJsonPath('data.eligible_cost_base', '1000.00');

    $this->getJson(TP_API.'/runs/'.$run['id'].'/lines?cost_classification=SHAREHOLDER_COST_EXCLUDED')->assertOk()->assertJsonPath('meta.total', 2);
});

test('the certified drivers are checked: a custom key must add up to 100 and the values must be certified', function (): void {
    tpSetUp($this);
    $center = tpCostCenter($this->provider, 'SHARED');
    tpScenarioCosts($this, $center);
    $custom = tpAgreement($this, $center, ['allocation_driver' => 'CUSTOM_KEY', 'driver_certified_values' => ['value' => 60, 'certified_at' => '2027-01-05']]);

    $this->postJson(TP_API.'/runs/preview', tpRunPayload($custom))->assertUnprocessable()->assertJsonPath('code', 'custom_key_not_100');

    $uncertified = tpAgreement($this, $center, ['driver_certified_values' => ['value' => 10]]);
    $this->postJson(TP_API.'/runs/preview', tpRunPayload($uncertified))->assertUnprocessable()->assertJsonPath('code', 'driver_not_certified');
});

test('approving a run issues the active invoice, mirrors the passive invoice and locks the dossier; an accountant cannot approve', function (): void {
    tpSetUp($this);
    $center = tpCostCenter($this->provider, 'SHARED');
    tpScenarioCosts($this, $center);
    $agreement = tpAgreement($this, $center);
    $run = $this->postJson(TP_API.'/runs', tpRunPayload($agreement))->assertCreated()->json('data');

    $this->postJson(TP_API.'/runs/'.$run['id'].'/approve')->assertForbidden();

    $owner = icUser($this->provider, 'owner');
    icActAs($owner, $this->provider);
    $approved = $this->postJson(TP_API.'/runs/'.$run['id'].'/approve')->assertOk()->assertJsonPath('data.status', 'INVOICED')->json('data');

    expect($approved['invoices'])->toHaveCount(1)
        ->and($approved['invoices'][0]['status'])->toBe('ISSUED')
        ->and($approved['invoices'][0]['net_amount'])->toBe('1250.00')
        ->and($approved['invoices'][0]['passive_invoice_id'])->not->toBeNull()
        ->and($approved['dossier']['status'])->toBe('LOCKED');

    $invoice = SalesInvoice::withoutGlobalScopes()->findOrFail($approved['invoices'][0]['active_invoice_id']);
    expect((string) $invoice->tenant_id)->toBe((string) $this->provider->id)
        ->and((float) $invoice->total_net)->toBe(1250.0);

    // The recharged costs are not collected again by the next run.
    $this->postJson(TP_API.'/runs/preview', tpRunPayload($agreement))->assertOk()->assertJsonPath('data.header.total_raw_costs', '0.00');

    $this->postJson(TP_API.'/runs/'.$run['id'].'/dossier/generate')->assertUnprocessable()->assertJsonPath('code', 'dossier_locked');
});

test('a run cannot be approved while the benefit test of its agreement is not verified', function (): void {
    tpSetUp($this, 'owner');
    $center = tpCostCenter($this->provider, 'SHARED');
    tpScenarioCosts($this, $center);
    $agreement = tpAgreement($this, $center, [], false);
    $run = $this->postJson(TP_API.'/runs', tpRunPayload($agreement))->assertCreated()->json('data');

    $this->postJson(TP_API.'/runs/'.$run['id'].'/approve')->assertUnprocessable()->assertJsonPath('code', 'benefit_test_not_verified');
});

test('reversing an invoiced run credits the invoice and frees the costs; the reason is mandatory', function (): void {
    tpSetUp($this, 'owner');
    $center = tpCostCenter($this->provider, 'SHARED');
    tpScenarioCosts($this, $center);
    $agreement = tpAgreement($this, $center);
    $run = $this->postJson(TP_API.'/runs', tpRunPayload($agreement))->assertCreated()->json('data');
    $this->postJson(TP_API.'/runs/'.$run['id'].'/approve')->assertOk();

    $this->postJson(TP_API.'/runs/'.$run['id'].'/reverse', ['reason' => ''])->assertUnprocessable();
    $reversed = $this->postJson(TP_API.'/runs/'.$run['id'].'/reverse', ['reason' => 'Wrong period'])->assertOk()->assertJsonPath('data.status', 'REVERSED')->json('data');

    expect($reversed['invoices'][0]['status'])->toBe('CREDITED')->and($reversed['invoices'][0]['credit_note_id'])->not->toBeNull();
    $this->postJson(TP_API.'/runs/preview', tpRunPayload($agreement))->assertOk()->assertJsonPath('data.header.total_raw_costs', '1600.00');
});

test('the agreements and runs of another company are not reachable', function (): void {
    tpSetUp($this);
    $center = tpCostCenter($this->provider, 'SHARED');
    $agreement = tpAgreement($this, $center);

    icActAs($this->outsiderAccountant, $this->outsider);
    $this->getJson(TP_API.'/agreements/'.$agreement)->assertNotFound();
    $this->getJson(TP_API.'/agreements')->assertOk()->assertJsonCount(0, 'data');
});
