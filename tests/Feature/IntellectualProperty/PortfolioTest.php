<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\IntellectualProperty\Models\IpAnnuitySchedule;
use Modules\IntellectualProperty\Models\IpFamily;

require_once __DIR__.'/IpSupport.php';

uses(RefreshDatabase::class);

test('a family is created with a generated code and listed with its filters', function (): void {
    ipSetUp($this);

    $first = $this->postJson(IP_API.'/families', ipFamilyPayload())->assertCreated()->assertJsonPath('data.status', 'FILED');
    $this->postJson(IP_API.'/families', ipFamilyPayload(['title' => 'Casing design', 'ip_type' => 'INDUSTRIAL_DESIGN', 'code' => 'DES-1']))->assertCreated()->assertJsonPath('data.code', 'DES-1');

    expect($first->json('data.code'))->toStartWith('IPF-');
    $this->getJson(IP_API.'/families?ip_type=INDUSTRIAL_DESIGN')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(IP_API.'/families?q=thermal')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1);
});

test('a duplicate family code and an unknown type are rejected', function (): void {
    ipSetUp($this);
    ipFamily($this, ['code' => 'PAT-1']);

    $this->postJson(IP_API.'/families', ipFamilyPayload(['code' => 'PAT-1']))->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson(IP_API.'/families', ipFamilyPayload(['ip_type' => 'GADGET']))->assertUnprocessable()->assertJsonValidationErrors(['ip_type']);
});

test('a filing gets its Paris priority deadline, PCT national phase and the 20 year annuity schedule', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);

    $filingId = ipFiling($this, (string) $family->id);

    $this->getJson(IP_API.'/filings/'.$filingId)->assertOk()
        ->assertJsonPath('data.priority_deadline_12m_6m', '2025-03-15')
        ->assertJsonPath('data.pct_national_phase_deadline_30m_31m', '2026-10-15')
        ->assertJsonPath('data.expiration_date', '2045-03-10')
        ->assertJsonCount(18, 'data.schedule')
        ->assertJsonPath('data.schedule.0.annuity_year_or_cycle', 3)
        ->assertJsonPath('data.schedule.0.due_date', '2027-03-31')
        ->assertJsonPath('data.schedule.0.grace_period_end_date', '2027-09-30')
        ->assertJsonPath('data.schedule.0.payment_status', 'DUE_SOON')
        ->assertJsonPath('data.schedule.1.payment_status', 'UPCOMING');
});

test('a design family has a six month priority window and a trademark family renews every ten years', function (): void {
    ipSetUp($this);
    $design = ipFamily($this, ['ip_type' => 'INDUSTRIAL_DESIGN', 'title' => 'Housing']);
    $mark = ipFamily($this, ['ip_type' => 'TRADEMARK', 'title' => 'VALVOLA', 'earliest_priority_date' => '2021-06-01']);

    $designFiling = ipFiling($this, (string) $design->id, ['jurisdiction_office' => 'EUIPO', 'country_code' => 'EM', 'application_number' => 'D-1', 'filing_date' => '2024-09-01']);
    $markFiling = ipFiling($this, (string) $mark->id, ['jurisdiction_office' => 'IPI_CH', 'country_code' => 'CH', 'application_number' => 'M-1', 'filing_date' => '2021-06-01', 'nice_class_numbers' => [9, 35, 42], 'trademark_mark_type' => '3D']);

    $this->getJson(IP_API.'/filings/'.$designFiling)->assertOk()->assertJsonPath('data.priority_deadline_12m_6m', '2024-09-15')->assertJsonPath('data.pct_national_phase_deadline_30m_31m', null)->assertJsonCount(5, 'data.schedule');
    $this->getJson(IP_API.'/filings/'.$markFiling)->assertOk()->assertJsonPath('data.nice_class_numbers', [9, 35, 42])->assertJsonPath('data.trademark_mark_type', '3D')
        ->assertJsonCount(3, 'data.schedule')->assertJsonPath('data.schedule.0.fee_type', 'TRADEMARK_RENEWAL')->assertJsonPath('data.schedule.0.annuity_year_or_cycle', 10);
});

test('nice classes are limited to 1 through 45 and to trademarks and designs', function (): void {
    ipSetUp($this);
    $patent = ipFamily($this);
    $mark = ipFamily($this, ['ip_type' => 'TRADEMARK', 'title' => 'VALVOLA']);

    $this->postJson(IP_API.'/families/'.$mark->id.'/filings', ipFilingPayload(['nice_class_numbers' => [9, 46]]))->assertUnprocessable()->assertJsonValidationErrors(['nice_class_numbers.1']);
    $this->postJson(IP_API.'/families/'.$patent->id.'/filings', ipFilingPayload(['nice_class_numbers' => [9]]))->assertUnprocessable()->assertJsonPath('code', 'nice_class_requires_trademark');
});

test('an application number is unique for its office', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    ipFiling($this, (string) $family->id);

    $this->postJson(IP_API.'/families/'.$family->id.'/filings', ipFilingPayload())->assertUnprocessable()->assertJsonValidationErrors(['application_number']);
    $this->postJson(IP_API.'/families/'.$family->id.'/filings', ipFilingPayload(['jurisdiction_office' => 'IPI_CH', 'country_code' => 'CH']))->assertCreated();
});

test('changing the priority date or the filing date re-dates the deadlines and the open annuities', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $filingId = ipFiling($this, (string) $family->id);

    $this->putJson(IP_API.'/families/'.$family->id, ipFamilyPayload(['earliest_priority_date' => '2024-06-30']))->assertOk();
    $this->getJson(IP_API.'/filings/'.$filingId)->assertOk()->assertJsonPath('data.priority_deadline_12m_6m', '2025-06-30');

    $this->putJson(IP_API.'/filings/'.$filingId, ipFilingPayload(['filing_date' => '2025-06-05', 'expiration_date' => '2045-06-05']))->assertOk();
    $this->getJson(IP_API.'/filings/'.$filingId)->assertOk()->assertJsonPath('data.schedule.0.due_date', '2027-06-30');
});

test('a paid annuity keeps its date when the schedule is regenerated', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $filingId = ipFiling($this, (string) $family->id);
    $row = IpAnnuitySchedule::query()->where('ip_national_filing_id', $filingId)->where('annuity_year_or_cycle', 3)->firstOrFail();
    $this->postJson(IP_API.'/annuities/'.$row->id.'/pay', ['paid_date' => '2027-01-10'])->assertOk();

    $this->putJson(IP_API.'/filings/'.$filingId, ipFilingPayload(['filing_date' => '2025-06-05', 'expiration_date' => '2045-06-05']))->assertOk();

    expect($row->refresh()->due_date->toDateString())->toBe('2027-03-31')
        ->and($row->payment_status->value)->toBe('PAID')
        ->and(IpAnnuitySchedule::query()->where('ip_national_filing_id', $filingId)->count())->toBe(18)
        ->and(IpAnnuitySchedule::query()->where('ip_national_filing_id', $filingId)->where('annuity_year_or_cycle', 4)->firstOrFail()->due_date->toDateString())->toBe('2028-06-30');
});

test('an abandoned filing has no open schedule', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $filingId = ipFiling($this, (string) $family->id);

    $this->putJson(IP_API.'/filings/'.$filingId, ipFilingPayload(['status' => 'ABANDONED']))->assertOk();

    expect(IpAnnuitySchedule::query()->where('ip_national_filing_id', $filingId)->count())->toBe(0);
});

test('catalog items are linked by SKU and unknown SKUs are refused', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    ipProduct($this->tenant, 'VALVE-1');

    $this->putJson(IP_API.'/families/'.$family->id.'/products', ['product_skus' => ['VALVE-1', 'NOPE-9']])->assertUnprocessable()->assertJsonPath('code', 'unknown_sku');
    $this->putJson(IP_API.'/families/'.$family->id.'/products', ['product_skus' => ['VALVE-1']])->assertOk()->assertJsonPath('data.protected_product_skus', ['VALVE-1']);
});

test('the intangible asset of a filing can be linked and unlinked and an unknown asset is refused', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $filingId = ipFiling($this, (string) $family->id);

    $this->putJson(IP_API.'/filings/'.$filingId.'/asset', ['intangible_asset_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors(['intangible_asset_id']);
    $this->putJson(IP_API.'/filings/'.$filingId.'/asset', ['intangible_asset_id' => null])->assertOk()->assertJsonPath('data.intangible_asset_id', null);
});

test('the timeline lists the statutory milestones of a family in date order', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    ipFiling($this, (string) $family->id, ['publication_date' => '2026-09-10', 'registration_grant_date' => '2027-01-05']);

    $types = collect($this->getJson(IP_API.'/families/'.$family->id.'/timeline')->assertOk()->json('data'))->pluck('type')->all();

    expect($types)->toBe(['PRIORITY_DATE', 'FILING', 'PRIORITY_DEADLINE', 'PUBLICATION', 'PCT_NATIONAL_PHASE', 'GRANT', 'EXPIRATION']);
});

test('another company never sees the family and cannot change it', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(IP_API.'/families')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(IP_API.'/families/'.$family->id)->assertNotFound()->assertJsonPath('code', 'family_not_found');
    $this->putJson(IP_API.'/families/'.$family->id, ipFamilyPayload())->assertNotFound();
    $this->deleteJson(IP_API.'/families/'.$family->id)->assertNotFound();

    expect(IpFamily::withoutGlobalScopes()->whereKey($family->id)->exists())->toBeTrue();
});

test('only finance and operations roles write and a member cannot even read', function (): void {
    ipSetUp($this, 'hr');

    $this->getJson(IP_API.'/families')->assertOk();
    $this->postJson(IP_API.'/families', ipFamilyPayload())->assertForbidden();

    treasuryActor($this, 'member');
    $this->getJson(IP_API.'/families')->assertForbidden();
});

test('a family can be deleted and disappears from the list', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);

    $this->deleteJson(IP_API.'/families/'.$family->id)->assertOk();
    $this->getJson(IP_API.'/families')->assertOk()->assertJsonCount(0, 'data');
});
