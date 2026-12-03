<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/GrantsSupport.php';

uses(RefreshDatabase::class);

/**
 * A dossier of 350000 euro of credit on an asset depreciated 100000 / 150000 / 150000 / 100000 over 2027-2030.
 *
 * @return array{project: array<string, mixed>, dossier: array<string, mixed>, asset: string}
 */
function grScheduled(object $test): array
{
    $project = grProject($test);
    $asset = grAsset($test);
    $dossier = grDossier($test, $project['id'], ['fixed_asset_id' => $asset]);

    return ['project' => $project, 'dossier' => $dossier, 'asset' => $asset];
}

test('the deferred income follows the depreciation of the asset year by year and closes at zero', function (): void {
    grSetUp($this);
    $set = grScheduled($this);

    $result = $this->postJson(GR_API.'/dossiers/'.$set['dossier']['id'].'/sync', ['first_quota_year' => 2027])->assertOk()->json('data');
    $rows = $result['deferred_income'];

    expect(array_column($rows, 'fiscal_year'))->toBe([2027, 2028, 2029, 2030])
        ->and(array_column($rows, 'asset_depreciation_amount'))->toEqual([100000, 150000, 150000, 100000])
        ->and(array_column($rows, 'asset_depreciation_rate_pct'))->toEqual([20, 30, 30, 20])
        ->and(array_column($rows, 'grant_revenue_recognized_amount'))->toEqual([70000, 105000, 105000, 70000])
        ->and(array_column($rows, 'remaining_deferred_income_balance'))->toEqual([280000, 175000, 70000, 0])
        ->and(array_column($rows, 'is_posted'))->toBe([false, false, false, false]);

    expect($this->getJson(GR_API.'/dossiers/'.$set['dossier']['id'].'/deferred-income')->json('data'))->toHaveCount(4);
});

test('the credit is split in the annual F24 quotas of the scheme and they stay locked', function (): void {
    grSetUp($this);
    $set = grScheduled($this);

    $quotas = $this->postJson(GR_API.'/dossiers/'.$set['dossier']['id'].'/sync', ['first_quota_year' => 2027])->assertOk()->json('data.quotas');

    expect($quotas)->toHaveCount(5)
        ->and(array_column($quotas, 'tax_code'))->toBe(['7072', '7072', '7072', '7072', '7072'])
        ->and(array_column($quotas, 'installment_year'))->toBe([2027, 2028, 2029, 2030, 2031])
        ->and(array_column($quotas, 'allocated_quota_amount'))->toEqual([70000, 70000, 70000, 70000, 70000])
        ->and(array_column($quotas, 'available_balance'))->toEqual([70000, 70000, 70000, 70000, 70000])
        ->and(array_column($quotas, 'unlock_condition_met'))->toBe([false, false, false, false, false])
        ->and(array_column($quotas, 'status'))->toBe(['locked', 'locked', 'locked', 'locked', 'locked'])
        ->and(array_unique(array_column($quotas, 'total_installments')))->toBe([5]);

    $this->postJson(GR_API.'/f24-ceilings/'.$quotas[0]['id'].'/utilize', ['amount' => 1000])->assertUnprocessable()->assertJsonPath('code', 'f24_locked');
});

test('every step towards the unlock keeps the quotas locked until the last one is in place', function (): void {
    grSetUp($this);
    $set = grScheduled($this);
    $path = GR_API.'/dossiers/'.$set['dossier']['id'];
    $this->postJson($path.'/sync', ['first_quota_year' => 2027])->assertOk();
    $locked = fn (): array => array_column($this->getJson(GR_API.'/f24-ceilings?dossier_id='.$set['dossier']['id'])->json('data'), 'unlock_condition_met');

    $this->postJson($path.'/ex-ante', ['protocol' => 'GSE-EA-1', 'date' => '2026-12-10', 'status' => 'accepted'])->assertOk();
    expect($locked())->toBe([false, false, false, false, false]);

    $this->postJson($path.'/interconnection', ['date' => '2027-01-15', 'verified' => true])->assertOk();
    $this->postJson($path.'/ex-post', ['protocol' => 'GSE-EP-1', 'date' => '2027-01-16', 'status' => 'submitted'])->assertOk();
    expect($locked())->toBe([false, false, false, false, false]);

    $this->postJson($path.'/auditor-certification', ['reference' => 'REV-1', 'date' => '2027-01-17', 'certified' => false])->assertOk();
    expect($locked())->toBe([false, false, false, false, false]);

    $this->postJson($path.'/auditor-certification', ['reference' => 'REV-1', 'date' => '2027-01-17', 'certified' => true])->assertOk();
    expect($locked())->toBe([true, true, true, true, true]);

    // A GSE ex-post that is rejected locks the quotas again.
    $this->postJson($path.'/ex-post', ['protocol' => 'GSE-EP-2', 'date' => '2027-01-20', 'status' => 'rejected'])->assertOk();
    expect($locked())->toBe([false, false, false, false, false]);
});

test('an unlocked quota is compensated up to its balance and only from its year', function (): void {
    grSetUp($this);
    $set = grScheduled($this);
    $this->travelTo('2028-06-01 10:00:00');
    $this->postJson(GR_API.'/dossiers/'.$set['dossier']['id'].'/sync', ['first_quota_year' => 2027])->assertOk();
    grUnlock($this, $set['dossier']['id']);

    $quotas = $this->getJson(GR_API.'/f24-ceilings?dossier_id='.$set['dossier']['id'])->assertOk()->json('data');
    expect(array_column($quotas, 'status'))->toBe(['available', 'available', 'available', 'available', 'available']);

    $first = $this->postJson(GR_API.'/f24-ceilings/'.$quotas[0]['id'].'/utilize', ['amount' => 70000])->assertOk()->json('data');
    expect($first['status'])->toBe('exhausted')->and($first['available_balance'])->toEqual(0)->and($first['utilized_amount'])->toEqual(70000);

    // Every compensation moves the tax credit against the F24 payable in the ledger.
    $entry = Modules\GeneralLedger\Models\JournalEntry::withoutGlobalScopes()->where('source_document_type', 'grants_f24_compensation')->where('source_document_id', $quotas[0]['id'])->firstOrFail();
    expect($entry->lines()->withoutGlobalScopes()->sum('debit_amount'))->toEqual(70000)->and($entry->lines()->withoutGlobalScopes()->sum('credit_amount'))->toEqual(70000);

    $second = $this->postJson(GR_API.'/f24-ceilings/'.$quotas[1]['id'].'/utilize', ['amount' => 30000])->assertOk()->json('data');
    expect($second['status'])->toBe('partially_used')->and($second['available_balance'])->toEqual(40000);

    $this->postJson(GR_API.'/f24-ceilings/'.$quotas[1]['id'].'/utilize', ['amount' => 40000.01])->assertUnprocessable()->assertJsonPath('code', 'f24_exceeds_balance');
    $this->postJson(GR_API.'/f24-ceilings/'.$quotas[0]['id'].'/utilize', ['amount' => 1])->assertUnprocessable()->assertJsonPath('code', 'f24_exceeds_balance');
    $this->postJson(GR_API.'/f24-ceilings/'.$quotas[2]['id'].'/utilize', ['amount' => 1000])->assertUnprocessable()->assertJsonPath('code', 'f24_quota_not_due')->assertJsonPath('context.year', 2029);
    $this->postJson(GR_API.'/f24-ceilings/'.$quotas[1]['id'].'/utilize', ['amount' => 0])->assertUnprocessable()->assertJsonValidationErrors(['amount']);
    $this->postJson(GR_API.'/f24-ceilings/'.Str::uuid().'/utilize', ['amount' => 10])->assertNotFound()->assertJsonPath('code', 'quota_not_found');

    $summary = $this->getJson(GR_API.'/dashboard')->json('data.kpis');
    expect($summary['available_f24_ceiling'])->toEqual(350000 - 70000 - 30000);
});

test('the quotas are filtered by project and tax code', function (): void {
    grSetUp($this);
    $set = grScheduled($this);
    $this->postJson(GR_API.'/dossiers/'.$set['dossier']['id'].'/sync', ['first_quota_year' => 2027])->assertOk();

    expect($this->getJson(GR_API.'/f24-ceilings?project_id='.$set['project']['id'])->json('data'))->toHaveCount(5)
        ->and($this->getJson(GR_API.'/f24-ceilings?tax_code=7072')->json('data'))->toHaveCount(5)
        ->and($this->getJson(GR_API.'/f24-ceilings?tax_code=6938')->json('data'))->toBe([])
        ->and($this->getJson(GR_API.'/f24-ceilings?status=locked')->json('data'))->toHaveCount(5);
});

test('synchronising again aligns the schedule with a changed credit and never goes below what was compensated', function (): void {
    grSetUp($this);
    $set = grScheduled($this);
    $dossier = $set['dossier']['id'];
    $this->travelTo('2028-06-01 10:00:00');
    $this->postJson(GR_API.'/dossiers/'.$dossier.'/sync', ['first_quota_year' => 2027])->assertOk();
    grUnlock($this, $dossier);
    $quotas = $this->getJson(GR_API.'/f24-ceilings?dossier_id='.$dossier)->json('data');
    $this->postJson(GR_API.'/f24-ceilings/'.$quotas[0]['id'].'/utilize', ['amount' => 60000])->assertOk();

    // The investment drops: 500000 x 35 percent = 175000, 35000 per quota, below the 60000 already compensated.
    $this->putJson(GR_API.'/dossiers/'.$dossier, grDossierPayload(['investment_amount' => 500000, 'fixed_asset_id' => $set['asset']]))->assertOk();
    $this->postJson(GR_API.'/dossiers/'.$dossier.'/sync', ['first_quota_year' => 2027])->assertUnprocessable()->assertJsonPath('code', 'quota_below_utilized');

    // Restoring the figures makes the sync idempotent: the same rows, the compensation kept.
    $this->putJson(GR_API.'/dossiers/'.$dossier, grDossierPayload(['fixed_asset_id' => $set['asset']]))->assertOk();
    $again = $this->postJson(GR_API.'/dossiers/'.$dossier.'/sync', ['first_quota_year' => 2027])->assertOk()->json('data.quotas');

    expect($again)->toHaveCount(5)->and($again[0]['utilized_amount'])->toEqual(60000)->and($again[0]['available_balance'])->toEqual(10000)->and($again[0]['status'])->toBe('partially_used');
    expect(DB::table('grants_f24_credit_ceilings')->where('dossier_id', $dossier)->count())->toBe(5)
        ->and(DB::table('grants_deferred_income_schedules_oic16')->where('dossier_id', $dossier)->count())->toBe(4);
});

test('a deferred income row already posted to the ledger is never changed', function (): void {
    grSetUp($this);
    $set = grScheduled($this);
    $dossier = $set['dossier']['id'];
    $this->postJson(GR_API.'/dossiers/'.$dossier.'/sync', ['first_quota_year' => 2027])->assertOk();

    DB::table('grants_deferred_income_schedules_oic16')->where('dossier_id', $dossier)->where('fiscal_year', 2027)->update(['is_posted' => true]);
    DB::table('eam_depreciation_schedules')->where('asset_id', $set['asset'])->where('period_code', '2027-12')->update(['depreciation_amount' => 90000]);

    $this->postJson(GR_API.'/dossiers/'.$dossier.'/sync', ['first_quota_year' => 2027])->assertUnprocessable()->assertJsonPath('code', 'deferred_posted_changed')->assertJsonPath('context.year', 2027);
});

test('without a depreciation plan the straight-line rate of the asset drives the schedule', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $asset = grAsset($this, [], 500000.0);
    $dossier = grDossier($this, $project['id'], ['fixed_asset_id' => $asset]);

    $rows = $this->postJson(GR_API.'/dossiers/'.$dossier['id'].'/sync', ['first_quota_year' => 2027])->assertOk()->json('data.deferred_income');

    // 20 percent a year on 500000 starting from the year of the first interconnection fallback (the clock year)
    expect($rows)->toHaveCount(5)
        ->and(array_unique(array_column($rows, 'asset_depreciation_amount')))->toEqual([100000])
        ->and(array_unique(array_column($rows, 'grant_revenue_recognized_amount')))->toEqual([70000])
        ->and(end($rows)['remaining_deferred_income_balance'])->toEqual(0);
});

test('the synchronisation needs an asset, a credit and an asset of the company', function (): void {
    grSetUp($this);
    $project = grProject($this);

    $noAsset = grDossier($this, $project['id']);
    $this->postJson(GR_API.'/dossiers/'.$noAsset['id'].'/sync', [])->assertUnprocessable()->assertJsonPath('code', 'asset_required');

    $unknown = grDossier($this, grProject($this, ['code' => 'P-2'])['id'], ['fixed_asset_id' => (string) Str::uuid()]);
    $this->postJson(GR_API.'/dossiers/'.$unknown['id'].'/sync', [])->assertNotFound()->assertJsonPath('code', 'asset_not_found');

    $noCredit = grDossier($this, grProject($this, ['code' => 'P-3'])['id'], ['fixed_asset_id' => grAsset($this), 'energy_reduction_facility_pct' => 1]);
    $this->postJson(GR_API.'/dossiers/'.$noCredit['id'].'/sync', [])->assertUnprocessable()->assertJsonPath('code', 'no_credit_to_sync');
});

test('the assets of another company cannot be synchronised', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $foreignAsset = grAsset($this);
    DB::table('eam_fixed_assets')->where('id', $foreignAsset)->update(['tenant_id' => $this->otherTenant->id]);
    $dossier = grDossier($this, $project['id'], ['fixed_asset_id' => $foreignAsset]);

    $this->postJson(GR_API.'/dossiers/'.$dossier['id'].'/sync', [])->assertNotFound()->assertJsonPath('code', 'asset_not_found');
});

test('a closed dossier is not synchronised', function (): void {
    grSetUp($this);
    $set = grScheduled($this);
    $this->postJson(GR_API.'/dossiers/'.$set['dossier']['id'].'/close')->assertOk();

    $this->postJson(GR_API.'/dossiers/'.$set['dossier']['id'].'/sync', [])->assertUnprocessable()->assertJsonPath('code', 'dossier_closed');
});

test('the OIC 16 entries are posted to the ledger once: recognition of the credit and the release of the years that have ended', function (): void {
    grSetUp($this);
    $set = grScheduled($this);
    $path = GR_API.'/dossiers/'.$set['dossier']['id'];

    $this->postJson($path.'/post-accounting', [])->assertUnprocessable()->assertJsonPath('code', 'not_synchronised');

    $this->travelTo('2028-06-01 10:00:00');
    $this->postJson($path.'/sync', ['first_quota_year' => 2027])->assertOk();
    $deferred = $this->getJson($path.'/deferred-income')->assertOk()->json('data');
    $due = array_values(array_filter($deferred, static fn (array $row): bool => $row['fiscal_year'] <= 2027 && $row['grant_revenue_recognized_amount'] > 0));

    $result = $this->postJson($path.'/post-accounting', [])->assertOk()->json('data');
    expect($result['recognition_entry_id'])->not->toBeNull()->and($result['released_years'])->toBe(array_column($due, 'fiscal_year'));

    $recognition = Modules\GeneralLedger\Models\JournalEntry::withoutGlobalScopes()->findOrFail($result['recognition_entry_id']);
    expect($recognition->lines()->withoutGlobalScopes()->sum('debit_amount'))->toEqual(350000);

    $released = Modules\GeneralLedger\Models\JournalEntry::withoutGlobalScopes()->where('source_document_type', 'grants_deferred_release')->get();
    expect($released)->toHaveCount(count($due));

    // Posting again changes nothing.
    $again = $this->postJson($path.'/post-accounting', [])->assertOk()->json('data');
    expect($again['released_years'])->toBe([])->and($again['recognition_entry_id'])->toBe($result['recognition_entry_id'])
        ->and(Modules\GeneralLedger\Models\JournalEntry::withoutGlobalScopes()->where('source_document_type', 'grants_deferred_release')->count())->toBe(count($due));
});