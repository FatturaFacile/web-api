<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\CorporateInsurance\Models\CorporateClaim;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\Fleet\Models\FleetVehicle;

require_once __DIR__.'/InsuranceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    ciSetUp($this);
});

test('an Italian policy gets its protocol, the VAT exemption and the insurance tax of its category', function (): void {
    $response = $this->postJson(CI_API.'/policies', ciPolicyPayload())->assertCreated();

    $response->assertJsonPath('data.internal_protocol', 'POL-2027-000001')
        ->assertJsonPath('data.tax_kind', 'INSURANCE_TAX')
        ->assertJsonPath('data.tax_rate', 22.25)
        ->assertJsonPath('data.tax_amount', 2225.0)
        ->assertJsonPath('data.gross_premium', 12225.0)
        ->assertJsonPath('data.vat_exemption_code', 'ART_10_N_2_DPR_633_72')
        ->assertJsonPath('data.cancellation_notice_days', 60)
        ->assertJsonPath('data.alert_thresholds', [90, 60, 30]);

    $second = $this->postJson(CI_API.'/policies', ciPolicyPayload(['policy_number' => 'POL-RCT-002']))->assertCreated();
    $second->assertJsonPath('data.internal_protocol', 'POL-2027-000002');
});

test('a Swiss policy pays the federal stamp duty, an explicit rate overrides the preset', function (): void {
    $this->postJson(CI_API.'/policies', ciPolicyPayload(['policy_number' => 'POL-CH-1', 'category' => 'PROPERTY_ALL_RISKS', 'fiscal_jurisdiction' => 'CH', 'currency' => 'CHF']))
        ->assertCreated()
        ->assertJsonPath('data.tax_kind', 'STAMP_DUTY')
        ->assertJsonPath('data.tax_rate', 5.0)
        ->assertJsonPath('data.tax_amount', 500.0)
        ->assertJsonPath('data.gross_premium', 10500.0)
        ->assertJsonPath('data.vat_exemption_code', 'ART_21_CPV_2_N_18_LIVA');

    $this->postJson(CI_API.'/policies', ciPolicyPayload(['policy_number' => 'POL-CH-2', 'category' => 'OTHER', 'fiscal_jurisdiction' => 'CH', 'currency' => 'CHF', 'tax_rate' => 2.5]))
        ->assertCreated()
        ->assertJsonPath('data.tax_rate', 2.5)
        ->assertJsonPath('data.gross_premium', 10250.0);

    // Social insurance (UVG) carries no stamp duty.
    $this->postJson(CI_API.'/policies', ciPolicyPayload(['policy_number' => 'POL-UVG', 'category' => 'LAINF_UVG', 'fiscal_jurisdiction' => 'CH', 'currency' => 'CHF']))
        ->assertCreated()
        ->assertJsonPath('data.tax_amount', 0.0);
});

test('the term, the references and the unique policy number are validated inside the company', function (): void {
    $this->postJson(CI_API.'/policies', ciPolicyPayload(['expiration_date' => '2026-12-31']))->assertUnprocessable()->assertJsonValidationErrors(['expiration_date']);
    $this->postJson(CI_API.'/policies', ciPolicyPayload(['category' => 'NOT_A_CATEGORY']))->assertUnprocessable()->assertJsonValidationErrors(['category']);
    $this->postJson(CI_API.'/policies', ciPolicyPayload(['is_adjustable' => true]))->assertUnprocessable()->assertJsonValidationErrors(['adjustment_basis', 'adjustment_rate_per_mille']);
    $this->postJson(CI_API.'/policies', ciPolicyPayload(['insurer_id' => (string) Str::uuid()]))->assertUnprocessable()->assertJsonValidationErrors(['insurer_id']);

    ciPolicy($this);
    $this->postJson(CI_API.'/policies', ciPolicyPayload())->assertUnprocessable()->assertJsonValidationErrors(['policy_number']);

    // The same number is free in another company.
    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);
    $this->postJson(CI_API.'/policies', ciPolicyPayload())->assertCreated();
});

test('policies are isolated by company', function (): void {
    $policy = ciPolicy($this);

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $this->getJson(CI_API.'/policies')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(CI_API.'/policies/'.$policy->id)->assertNotFound();
    $this->putJson(CI_API.'/policies/'.$policy->id, ['notes' => 'x'])->assertNotFound();
    $this->deleteJson(CI_API.'/policies/'.$policy->id)->assertNotFound();
});

test('the register filters by status, category, jurisdiction and text', function (): void {
    ciPolicy($this, ['policy_number' => 'POL-A', 'insurer_name' => 'Zurich Insurance']);
    ciPolicy($this, ['policy_number' => 'POL-B', 'category' => 'CYBER_RISK', 'status' => 'DRAFT', 'fiscal_jurisdiction' => 'CH', 'currency' => 'CHF']);

    $this->getJson(CI_API.'/policies')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(CI_API.'/policies?status=DRAFT')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.policy_number', 'POL-B');
    $this->getJson(CI_API.'/policies?category=RCT_RCO')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(CI_API.'/policies?fiscal_jurisdiction=CH')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(CI_API.'/policies?q=zurich')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.policy_number', 'POL-A');
});

test('changing the premium recomputes the tax, a new category goes back to the preset rate', function (): void {
    $policy = ciPolicy($this, ['category' => 'GOODS_IN_TRANSIT']);
    expect((string) $policy->tax_rate)->toBe('2.500');

    $this->putJson(CI_API.'/policies/'.$policy->id, ['provisional_premium' => 20000])->assertOk()
        ->assertJsonPath('data.tax_amount', 500.0)
        ->assertJsonPath('data.gross_premium', 20500.0);

    $this->putJson(CI_API.'/policies/'.$policy->id, ['category' => 'PROPERTY_ALL_RISKS'])->assertOk()
        ->assertJsonPath('data.tax_rate', 22.25)
        ->assertJsonPath('data.tax_amount', 4450.0);

    $this->putJson(CI_API.'/policies/'.$policy->id, ['expiration_date' => '2026-06-01'])->assertUnprocessable();
});

test('a policy with claims cannot be deleted, a clean one can', function (): void {
    $clean = ciPolicy($this, ['policy_number' => 'POL-CLEAN']);
    $withClaim = ciPolicy($this, ['policy_number' => 'POL-CLAIM']);
    ciClaim($this, $withClaim);

    $this->deleteJson(CI_API.'/policies/'.$withClaim->id)->assertUnprocessable()->assertJsonPath('code', 'policy_has_claims');
    $this->deleteJson(CI_API.'/policies/'.$clean->id)->assertOk();

    expect(CorporatePolicy::query()->count())->toBe(1)->and(CorporateClaim::query()->count())->toBe(1);
});

test('the cancellation alerts fire at 90, 60 and 30 days before the notice deadline and flag a lapsed deadline', function (): void {
    // Today is 2027-01-18; the notice period is 60 days, so the deadline is the expiration minus 60 days.
    ciPolicy($this, ['policy_number' => 'POL-L90', 'effective_date' => '2026-04-10', 'expiration_date' => '2027-04-10']);      // deadline 2027-02-09: 22 days
    ciPolicy($this, ['policy_number' => 'POL-L60', 'effective_date' => '2026-05-15', 'expiration_date' => '2027-05-15']);      // deadline 2027-03-16: 57 days
    ciPolicy($this, ['policy_number' => 'POL-D90', 'effective_date' => '2026-06-10', 'expiration_date' => '2027-06-10']);      // deadline 2027-04-11: 83 days
    ciPolicy($this, ['policy_number' => 'POL-D93', 'effective_date' => '2026-06-20', 'expiration_date' => '2027-06-20']);      // deadline 2027-04-21: 93 days
    ciPolicy($this, ['policy_number' => 'POL-LAPSED', 'effective_date' => '2026-02-20', 'expiration_date' => '2027-02-20']);   // deadline 2026-12-22: gone
    ciPolicy($this, ['policy_number' => 'POL-FAR', 'effective_date' => '2027-01-01', 'expiration_date' => '2028-01-01']);      // deadline 2027-11-02: far
    ciPolicy($this, ['policy_number' => 'POL-CANC', 'status' => 'CANCELLED', 'effective_date' => '2026-04-10', 'expiration_date' => '2027-04-10']);

    $rows = collect($this->getJson(CI_API.'/policies/expiring-alerts')->assertOk()->json('data'))->keyBy(fn (array $row): string => $row['policy']['policy_number']);

    expect($rows->keys()->sort()->values()->all())->toBe(['POL-D90', 'POL-L60', 'POL-L90', 'POL-LAPSED'])
        ->and($rows['POL-L90']['alert_level'])->toBe(30)
        ->and($rows['POL-L90']['days_to_deadline'])->toBe(22)
        ->and($rows['POL-L60']['alert_level'])->toBe(60)
        ->and($rows['POL-L60']['days_to_deadline'])->toBe(57)
        ->and($rows['POL-LAPSED']['lapsed'])->toBeTrue()
        ->and($rows['POL-LAPSED']['alert_level'])->toBeNull()
        ->and($rows['POL-D90']['alert_level'])->toBe(90);

    // 93 days to the deadline: outside the 90 day threshold, not listed yet.
    expect($rows->has('POL-D93'))->toBeFalse();

    $dashboard = $this->getJson(CI_API.'/dashboard')->assertOk();
    $dashboard->assertJsonPath('data.cancellation_deadlines.30', 1)
        ->assertJsonPath('data.cancellation_deadlines.60', 1)
        ->assertJsonPath('data.cancellation_deadlines.90', 1)
        ->assertJsonPath('data.cancellation_deadlines.lapsed', 1)
        ->assertJsonPath('data.active_policies', 6);
});

test('the gap detection finds the active fixed assets and vehicles without a cover of a fit category', function (): void {
    $asset = FixedAsset::factory()->create(['tenant_id' => $this->tenant->id, 'status' => 'in_service', 'asset_number' => 'AST-1', 'name' => 'CNC 5 axes', 'replacement_cost' => 90000, 'acquisition_date' => '2027-01-10']);
    $retired = FixedAsset::factory()->create(['tenant_id' => $this->tenant->id, 'status' => 'disposed', 'asset_number' => 'AST-OLD']);
    $vehicle = FleetVehicle::factory()->create(['tenant_id' => $this->tenant->id, 'license_plate' => 'TI123456', 'purchase_value' => 35000]);
    $sold = FleetVehicle::factory()->create(['tenant_id' => $this->tenant->id, 'status' => FleetVehicle::Sold]);

    $gap = collect($this->getJson(CI_API.'/policies/uncovered-assets-gap')->assertOk()->json('data'))->keyBy('asset_id');

    expect($gap->keys()->sort()->values()->all())->toBe(collect([(string) $asset->id, (string) $vehicle->id])->sort()->values()->all())
        ->and($gap->has((string) $retired->id))->toBeFalse()
        ->and($gap->has((string) $sold->id))->toBeFalse()
        ->and($gap[(string) $asset->id]['suggested_value'])->toBe('90000.00')
        ->and($gap[(string) $asset->id]['newly_acquired'])->toBeTrue()
        ->and($gap[(string) $vehicle->id]['required_categories'])->toBe(['FLEET_RCA_KASKO']);

    $this->getJson(CI_API.'/dashboard')->assertOk()->assertJsonPath('data.uninsured_assets', 2);

    // A policy of an unfit category does not close the gap of the asset.
    $dno = ciPolicy($this, ['policy_number' => 'POL-DO', 'category' => 'D_AND_O']);
    $this->postJson(CI_API.'/policies/'.$dno->id.'/assets', ['assets' => [['asset_type' => 'fixed_asset', 'asset_id' => (string) $asset->id]]])->assertCreated();
    expect($this->getJson(CI_API.'/policies/uncovered-assets-gap')->json('data'))->toHaveCount(2);

    // The property policy covers the asset, the fleet policy the vehicle; a property policy does not fit a vehicle.
    $property = ciPolicy($this, ['policy_number' => 'POL-PROP', 'category' => 'PROPERTY_ALL_RISKS']);
    $fleet = ciPolicy($this, ['policy_number' => 'POL-FLEET', 'category' => 'FLEET_RCA_KASKO']);

    $attached = $this->postJson(CI_API.'/policies/'.$property->id.'/assets', ['assets' => [
        ['asset_type' => 'fixed_asset', 'asset_id' => (string) $asset->id],
        ['asset_type' => 'vehicle', 'asset_id' => (string) $vehicle->id, 'declared_value' => 30000],
    ]])->assertCreated();
    $attached->assertJsonPath('data.0.declared_value', 90000.0)->assertJsonPath('data.1.declared_value', 30000.0);

    $remaining = $this->getJson(CI_API.'/policies/uncovered-assets-gap')->json('data');
    expect($remaining)->toHaveCount(1)->and($remaining[0]['asset_id'])->toBe((string) $vehicle->id);

    $this->postJson(CI_API.'/policies/'.$fleet->id.'/assets', ['assets' => [['asset_type' => 'vehicle', 'asset_id' => (string) $vehicle->id]]])->assertCreated();
    expect($this->getJson(CI_API.'/policies/uncovered-assets-gap')->json('data'))->toBe([]);

    // Detaching the vehicle from the fleet policy opens the gap again.
    $linkId = $this->getJson(CI_API.'/policies/'.$fleet->id.'/assets')->assertOk()->json('data.0.id');
    $this->deleteJson(CI_API.'/policies/'.$fleet->id.'/assets/'.$linkId)->assertOk();
    expect($this->getJson(CI_API.'/policies/uncovered-assets-gap')->json('data'))->toHaveCount(1);
});

test('an asset is attached once per period and must exist in the company', function (): void {
    $asset = FixedAsset::factory()->create(['tenant_id' => $this->tenant->id, 'status' => 'in_service']);
    $policy = ciPolicy($this, ['category' => 'PROPERTY_ALL_RISKS']);
    $payload = ['assets' => [['asset_type' => 'fixed_asset', 'asset_id' => (string) $asset->id]]];

    $this->postJson(CI_API.'/policies/'.$policy->id.'/assets', $payload)->assertCreated();
    $this->postJson(CI_API.'/policies/'.$policy->id.'/assets', $payload)->assertUnprocessable()->assertJsonPath('code', 'asset_already_covered');

    $foreign = app(TenantContext::class)->runWithTenant($this->otherTenant, fn (): FixedAsset => FixedAsset::factory()->create(['tenant_id' => $this->otherTenant->id, 'status' => 'in_service']));
    $this->postJson(CI_API.'/policies/'.$policy->id.'/assets', ['assets' => [['asset_type' => 'fixed_asset', 'asset_id' => (string) $foreign->id]]])->assertNotFound()->assertJsonPath('code', 'asset_not_found');
});

test('the dictionary serves the texts of the module in the language of the request with its catalogues', function (): void {
    $response = $this->withHeader('Accept-Language', 'de')->getJson(CI_API.'/dictionaries')->assertOk();

    $response->assertJsonPath('data.locale', 'de')
        ->assertJsonPath('data.catalogs.alert_thresholds', [90, 60, 30]);

    expect($response->json('data.texts')['corporate_insurance.kpi.active_policies'])->toBe('Aktive Policen');

    $categories = collect($response->json('data.catalogs.policy_categories'));
    expect($categories->pluck('value')->all())->toContain('RCT_RCO', 'D_AND_O', 'LAINF_UVG', 'IGM_KTG')
        ->and($categories->firstWhere('value', 'CYBER_RISK')['label'])->toBe('Cyberrisiken')
        ->and($response->json('data.catalogs.tax_presets.rates.CH.PROPERTY_ALL_RISKS'))->toBe(5.0);
});

test('a member without the finance roles cannot reach the module', function (): void {
    treasuryActAs($this, treasuryActor($this, 'member'), $this->tenant);

    $this->getJson(CI_API.'/policies')->assertForbidden();
    $this->postJson(CI_API.'/policies', ciPolicyPayload())->assertForbidden();
});
