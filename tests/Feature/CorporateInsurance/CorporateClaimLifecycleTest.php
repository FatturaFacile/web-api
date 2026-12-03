<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\CorporateInsurance\Models\ClaimCost;
use Modules\CorporateInsurance\Models\CorporateClaim;
use Modules\Fleet\Models\FleetVehicle;

require_once __DIR__.'/InsuranceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    ciSetUp($this);
    // 5,000,000 ceiling, 1,000 fixed deductible, then 10% uncovered held between 2,000 and 10,000.
    $this->policy = ciPolicy($this, ['category' => 'PROPERTY_ALL_RISKS', 'fiscal_jurisdiction' => 'CH', 'currency' => 'CHF']);
});

/**
 * Appraise a claim and approve it, as the insurer does.
 */
function ciApprovedClaim(object $test, string $recognized = '50000', string $approvedOn = '2027-01-15'): CorporateClaim
{
    $claim = ciClaim($test, $test->policy);
    $test->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => $recognized, 'appraisal_date' => '2027-01-14', 'loss_adjuster_name' => 'Studio Peritale Rossi'])->assertOk();
    $test->postJson(CI_API.'/claims/'.$claim->id.'/approve', ['approved_on' => $approvedOn])->assertOk();

    return CorporateClaim::query()->findOrFail($claim->id);
}

test('a claim is opened with its dossier code and must fall inside the term of the policy', function (): void {
    $this->postJson(CI_API.'/claims', ciClaimPayload($this->policy))->assertCreated()
        ->assertJsonPath('data.dossier_code', 'SIN-2027-000001')
        ->assertJsonPath('data.status', 'OPEN')
        ->assertJsonPath('data.direction', 'ACTIVE_DAMAGE_SUFFERED')
        ->assertJsonPath('data.authority_report.number', 'PV-2027-18')
        ->assertJsonPath('data.policy.policy_number', 'POL-RCT-001');

    $this->postJson(CI_API.'/claims', ciClaimPayload($this->policy, ['direction' => 'PASSIVE_THIRD_PARTY_LIABILITY']))->assertCreated()->assertJsonPath('data.dossier_code', 'SIN-2027-000002');

    $this->postJson(CI_API.'/claims', ciClaimPayload($this->policy, ['event_date' => '2026-12-31']))->assertUnprocessable()->assertJsonPath('code', 'claim_outside_cover');
    $this->postJson(CI_API.'/claims', ciClaimPayload($this->policy, ['event_date' => '2027-03-01']))->assertUnprocessable()->assertJsonValidationErrors(['event_date']);
    $this->postJson(CI_API.'/claims', ciClaimPayload($this->policy, ['notified_at' => '2027-01-05']))->assertUnprocessable()->assertJsonValidationErrors(['notified_at']);
    $this->postJson(CI_API.'/claims', ciClaimPayload($this->policy, ['direction' => 'OTHER']))->assertUnprocessable()->assertJsonValidationErrors(['direction']);
});

test('the cost ledger adds up the repair orders, the supplier invoices and the appraisal fees', function (): void {
    $claim = ciClaim($this, $this->policy);
    $supplier = ciCustomer($this->tenant, 'CH', 'Officine Bianchi SA');

    $this->postJson(CI_API.'/claims/'.$claim->id.'/costs', ['cost_type' => 'REPAIR_INTERNAL', 'description' => 'Commessa RIP-014', 'cost_date' => '2027-01-12', 'amount' => 3000])->assertCreated();
    $costId = (string) $this->postJson(CI_API.'/claims/'.$claim->id.'/costs', ['cost_type' => 'REPAIR_SUPPLIER_INVOICE', 'description' => 'Fattura 22/2027', 'cost_date' => '2027-01-14', 'amount' => 7000.5, 'supplier_id' => (string) $supplier->id, 'document_reference' => 'F-22/2027'])->assertCreated()->json('data.id');
    $this->postJson(CI_API.'/claims/'.$claim->id.'/costs', ['cost_type' => 'APPRAISAL_FEE', 'description' => 'Perizia di parte', 'cost_date' => '2027-01-15', 'amount' => 500])->assertCreated();

    $show = $this->getJson(CI_API.'/claims/'.$claim->id)->assertOk();
    $show->assertJsonPath('data.repair_cost_total', 10000.5)->assertJsonPath('data.appraisal_fee_total', 500.0);
    expect($show->json('data.costs'))->toHaveCount(3);

    // An indemnity receipt is created by the settlement, never by hand.
    $this->postJson(CI_API.'/claims/'.$claim->id.'/costs', ['cost_type' => 'SETTLEMENT_RECEIPT', 'description' => 'x', 'cost_date' => '2027-01-15', 'amount' => 10])->assertUnprocessable()->assertJsonValidationErrors(['cost_type']);

    $this->deleteJson(CI_API.'/claims/'.$claim->id.'/costs/'.$costId)->assertOk();
    $this->getJson(CI_API.'/claims/'.$claim->id)->assertJsonPath('data.repair_cost_total', 3000.0);
    expect(ClaimCost::query()->where('claim_id', $claim->id)->count())->toBe(2);
});

test('the appraisal works out the deductible and the uncovered share from the terms of the policy', function (): void {
    $claim = ciClaim($this, $this->policy);

    // 50,000 recognised: 1,000 deductible, then 10% of 49,000 = 4,900 (between the 2,000 minimum and the 10,000 cap) = 44,100 net.
    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 50000, 'appraisal_date' => '2027-01-14', 'loss_adjuster_name' => 'Studio Rossi'])->assertOk()
        ->assertJsonPath('data.status', 'UNDER_APPRAISAL')
        ->assertJsonPath('data.appraisal_recognized_amount', 50000.0)
        ->assertJsonPath('data.deductible_applied', 1000.0)
        ->assertJsonPath('data.uncovered_applied', 4900.0)
        ->assertJsonPath('data.net_indemnity_expected', 44100.0);

    $this->getJson(CI_API.'/claims/'.$claim->id.'/settlement-breakdown')->assertOk()
        ->assertJsonPath('data.recognized', '50000.00')
        ->assertJsonPath('data.deductible', '1000.00')
        ->assertJsonPath('data.uncovered', '4900.00')
        ->assertJsonPath('data.retained', '5900.00')
        ->assertJsonPath('data.net_indemnity', '44100.00')
        ->assertJsonPath('data.limit_applied', false);

    // The minimum of the uncovered share: 5,000 - 1,000 = 4,000, 10% = 400, raised to 2,000: 2,000 net.
    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 5000])->assertOk()->assertJsonPath('data.uncovered_applied', 2000.0)->assertJsonPath('data.net_indemnity_expected', 2000.0);

    // The cap: 200,000 - 1,000 = 199,000, 10% = 19,900, held at 10,000: 189,000 net.
    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 200000])->assertOk()->assertJsonPath('data.uncovered_applied', 10000.0)->assertJsonPath('data.net_indemnity_expected', 189000.0);

    // A claim under the deductible costs the insurer nothing.
    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 800])->assertOk()->assertJsonPath('data.deductible_applied', 800.0)->assertJsonPath('data.net_indemnity_expected', 0.0);
});

test('the ceiling of the policy and the sub-limit of the insured asset cap the indemnity', function (): void {
    $capped = ciPolicy($this, ['policy_number' => 'POL-CAP', 'category' => 'PROPERTY_ALL_RISKS', 'ceiling_amount' => 20000, 'uncovered_percentage' => 0, 'deductible_fixed' => 0]);
    $claim = ciClaim($this, $capped);
    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 50000])->assertOk()->assertJsonPath('data.net_indemnity_expected', 20000.0);
    $this->getJson(CI_API.'/claims/'.$claim->id.'/settlement-breakdown')->assertOk()->assertJsonPath('data.limit_applied', true)->assertJsonPath('data.retained', '30000.00');

    // The sub-limit of the vehicle wins over the ceiling.
    $vehicle = FleetVehicle::factory()->create(['tenant_id' => $this->tenant->id, 'license_plate' => 'TI555777']);
    $this->postJson(CI_API.'/policies/'.$capped->id.'/assets', ['assets' => [['asset_type' => 'vehicle', 'asset_id' => (string) $vehicle->id, 'declared_value' => 40000, 'sub_limit' => 15000]]])->assertCreated();
    $vehicleClaim = ciClaim($this, $capped, ['asset_type' => 'vehicle', 'asset_id' => (string) $vehicle->id]);
    $this->postJson(CI_API.'/claims/'.$vehicleClaim->id.'/appraisal', ['recognized_amount' => 30000])->assertOk()->assertJsonPath('data.net_indemnity_expected', 15000.0)->assertJsonPath('data.asset_label', 'TI555777 '.$vehicle->make.' '.$vehicle->model);
});

test('approving books the indemnity receivable and each bank receipt reconciles against it until the claim closes', function (): void {
    $claim = ciClaim($this, $this->policy);

    // Nothing to approve before the appraisal.
    $this->postJson(CI_API.'/claims/'.$claim->id.'/approve')->assertUnprocessable()->assertJsonPath('code', 'claim_not_appraised');
    $this->postJson(CI_API.'/claims/'.$claim->id.'/settle-indemnity', ['amount' => 100])->assertUnprocessable()->assertJsonPath('code', 'claim_not_approved');

    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 50000])->assertOk();
    $approved = $this->postJson(CI_API.'/claims/'.$claim->id.'/approve', ['approved_on' => '2027-01-15'])->assertOk();
    $approved->assertJsonPath('data.status', 'APPROVED')->assertJsonPath('data.approved_at', '2027-01-15')->assertJsonPath('data.indemnity_outstanding', 44100.0);

    // Dr insurer receivable / Cr insurance reimbursements (not taxable, outside VAT).
    expect(ciDebitsOn($this, '1290'))->toBe('44100.00')->and(ciCreditsOn($this, '4850'))->toBe('44100.00');

    // A first partial receipt on a bank account linked to the ledger.
    $bank = treasuryBank($this->tenant, 'CH9300762011623852957', ciAccount($this->tenant, '1001', 'UBS CHF', 'asset'));
    $partial = $this->postJson(CI_API.'/claims/'.$claim->id.'/settle-indemnity', ['amount' => 20000, 'received_date' => '2027-01-17', 'bank_account_id' => (string) $bank->id, 'document_reference' => 'BONIF-1'])->assertOk();
    $partial->assertJsonPath('data.status', 'PARTIALLY_SETTLED')->assertJsonPath('data.indemnity_collected', 20000.0)->assertJsonPath('data.indemnity_outstanding', 24100.0);
    expect(ciDebitsOn($this, '1001'))->toBe('20000.00')->and(ciCreditsOn($this, '1290'))->toBe('20000.00');

    // More than what is outstanding is refused.
    $this->postJson(CI_API.'/claims/'.$claim->id.'/settle-indemnity', ['amount' => 30000])->assertUnprocessable()->assertJsonPath('code', 'settlement_exceeds_expected');

    // The balance closes the dossier and the receivable is nil.
    $closed = $this->postJson(CI_API.'/claims/'.$claim->id.'/settle-indemnity', ['amount' => 24100, 'received_date' => '2027-01-18'])->assertOk();
    $closed->assertJsonPath('data.status', 'CLOSED')->assertJsonPath('data.closed_at', '2027-01-18')->assertJsonPath('data.indemnity_outstanding', 0.0);
    expect(ciDebitsOn($this, '1290'))->toBe(ciCreditsOn($this, '1290'))
        ->and(ciDebitsOn($this, '1100'))->toBe('24100.00');

    $receipts = ClaimCost::query()->where('claim_id', $claim->id)->where('cost_type', 'SETTLEMENT_RECEIPT')->orderBy('cost_date')->get();
    expect($receipts)->toHaveCount(2)->and($receipts->pluck('journal_entry_id')->filter()->unique()->count())->toBe(2);

    $this->postJson(CI_API.'/claims/'.$claim->id.'/settle-indemnity', ['amount' => 1])->assertUnprocessable()->assertJsonPath('code', 'claim_not_approved');

    // A posted receipt cannot be removed from the ledger of costs.
    $this->deleteJson(CI_API.'/claims/'.$claim->id.'/costs/'.$receipts->first()->id)->assertUnprocessable()->assertJsonPath('code', 'cost_not_removable');
});

test('a claim that falls under the deductible closes at the approval without any posting', function (): void {
    $claim = ciClaim($this, $this->policy);
    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 800])->assertOk();

    $this->postJson(CI_API.'/claims/'.$claim->id.'/approve')->assertOk()->assertJsonPath('data.status', 'CLOSED');

    expect(DB::table('journal_entries')->where('tenant_id', $this->tenant->id)->where('source_document_type', 'corporate_insurance_claim')->count())->toBe(0);
});

test('a rejected claim takes no more work', function (): void {
    $claim = ciClaim($this, $this->policy);

    $this->postJson(CI_API.'/claims/'.$claim->id.'/reject')->assertUnprocessable()->assertJsonValidationErrors(['rejection_reason']);
    $this->postJson(CI_API.'/claims/'.$claim->id.'/reject', ['rejection_reason' => 'Event not covered by the policy'])->assertOk()
        ->assertJsonPath('data.status', 'REJECTED')
        ->assertJsonPath('data.rejection_reason', 'Event not covered by the policy');

    $this->postJson(CI_API.'/claims/'.$claim->id.'/costs', ['cost_type' => 'OTHER', 'description' => 'x', 'cost_date' => '2027-01-15', 'amount' => 10])->assertUnprocessable()->assertJsonPath('code', 'claim_closed');
    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 100])->assertUnprocessable()->assertJsonPath('code', 'claim_closed');
    $this->putJson(CI_API.'/claims/'.$claim->id, ['description' => 'changed'])->assertUnprocessable()->assertJsonPath('code', 'claim_closed');
});

test('only an open claim without costs can be deleted and the policy and direction never change', function (): void {
    $withCost = ciClaim($this, $this->policy);
    $this->postJson(CI_API.'/claims/'.$withCost->id.'/costs', ['cost_type' => 'OTHER', 'description' => 'Transport', 'cost_date' => '2027-01-15', 'amount' => 10])->assertCreated();
    $this->deleteJson(CI_API.'/claims/'.$withCost->id)->assertUnprocessable()->assertJsonPath('code', 'claim_not_deletable');

    $clean = ciClaim($this, $this->policy);
    $this->putJson(CI_API.'/claims/'.$clean->id, ['direction' => 'PASSIVE_THIRD_PARTY_LIABILITY'])->assertUnprocessable()->assertJsonValidationErrors(['direction']);
    $this->putJson(CI_API.'/claims/'.$clean->id, ['description' => 'Fire and smoke damage', 'initial_damage_estimate' => 75000])->assertOk()->assertJsonPath('data.initial_damage_estimate', 75000.0);
    $this->deleteJson(CI_API.'/claims/'.$clean->id)->assertOk();
    expect(CorporateClaim::query()->count())->toBe(1);
});

test('photos, appraisals and reports are uploaded to the dossier, downloaded and removed', function (): void {
    Storage::fake('local');
    $claim = ciClaim($this, $this->policy);

    $upload = $this->postJson(CI_API.'/claims/'.$claim->id.'/attachments', ['kind' => 'appraisal', 'file' => UploadedFile::fake()->create('perizia.pdf', 120, 'application/pdf')])->assertCreated();
    $upload->assertJsonPath('data.kind', 'appraisal')->assertJsonPath('data.name', 'perizia.pdf');
    $attachmentId = (string) $upload->json('data.id');
    expect($upload->json('data'))->not->toHaveKey('path');

    $this->getJson(CI_API.'/claims/'.$claim->id)->assertOk()->assertJsonCount(1, 'data.attachments')->assertJsonMissingPath('data.attachments.0.path');
    $this->get(CI_API.'/claims/'.$claim->id.'/attachments/'.$attachmentId)->assertOk()->assertDownload('perizia.pdf');

    $this->postJson(CI_API.'/claims/'.$claim->id.'/attachments', ['kind' => 'selfie', 'file' => UploadedFile::fake()->create('a.pdf', 10, 'application/pdf')])->assertUnprocessable()->assertJsonValidationErrors(['kind']);
    $this->postJson(CI_API.'/claims/'.$claim->id.'/attachments', ['kind' => 'photo', 'file' => UploadedFile::fake()->create('virus.exe', 10, 'application/octet-stream')])->assertUnprocessable()->assertJsonValidationErrors(['file']);

    $this->deleteJson(CI_API.'/claims/'.$claim->id.'/attachments/'.$attachmentId)->assertOk();
    $this->getJson(CI_API.'/claims/'.$claim->id)->assertJsonCount(0, 'data.attachments');
    $this->get(CI_API.'/claims/'.$claim->id.'/attachments/'.$attachmentId)->assertNotFound();
});

test('the register filters active and passive claims and the dashboard reserves the open ones', function (): void {
    $active = ciClaim($this, $this->policy, ['initial_damage_estimate' => 60000]);
    $passive = ciClaim($this, $this->policy, ['direction' => 'PASSIVE_THIRD_PARTY_LIABILITY', 'initial_damage_estimate' => 10000, 'description' => 'Customer injured at the loading dock']);
    $this->postJson(CI_API.'/claims/'.$passive->id.'/appraisal', ['recognized_amount' => 10000])->assertOk();
    $rejected = ciClaim($this, $this->policy, ['initial_damage_estimate' => 99999]);
    $this->postJson(CI_API.'/claims/'.$rejected->id.'/reject', ['rejection_reason' => 'Late notification'])->assertOk();

    $this->getJson(CI_API.'/claims?direction=ACTIVE_DAMAGE_SUFFERED')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(CI_API.'/claims?direction=PASSIVE_THIRD_PARTY_LIABILITY')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.id', (string) $passive->id);
    $this->getJson(CI_API.'/claims?status=UNDER_APPRAISAL')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(CI_API.'/claims?q=loading')->assertOk()->assertJsonPath('meta.total', 1);

    // Open claims: the first estimate of the one not appraised (60,000) and 7,000 net expected of the appraised one (10,000 - 1,000, 10% held at 2,000 min).
    $dashboard = $this->getJson(CI_API.'/dashboard')->assertOk();
    $dashboard->assertJsonPath('data.open_claims', 2)
        ->assertJsonPath('data.claims_reserve.0.currency', 'CHF')
        ->assertJsonPath('data.claims_reserve.0.reserve', 70000.0)
        ->assertJsonPath('data.claims_reserve.0.expected_indemnity', 67000.0);
    expect($active->fresh()->status->value)->toBe('OPEN');
});

test('claims are isolated by company', function (): void {
    $claim = ciClaim($this, $this->policy);

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $this->getJson(CI_API.'/claims')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(CI_API.'/claims/'.$claim->id)->assertNotFound();
    $this->postJson(CI_API.'/claims/'.$claim->id.'/appraisal', ['recognized_amount' => 100])->assertNotFound();
    $this->postJson(CI_API.'/claims', ciClaimPayload($this->policy))->assertUnprocessable()->assertJsonValidationErrors(['policy_id']);
});
