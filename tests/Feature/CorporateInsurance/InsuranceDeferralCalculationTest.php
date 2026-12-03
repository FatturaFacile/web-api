<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\CorporateInsurance\Models\DeferralSchedule;

require_once __DIR__.'/InsuranceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    ciSetUp($this);
});

test('the plan of an annual Italian policy splits the premium and the insurance tax pro rata temporis by month', function (): void {
    $policy = ciPolicy($this, ['provisional_premium' => 12000]); // IT, RCT/RCO: 22.25% insurance tax, gross 14,670.00

    $response = $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertCreated();

    $rows = $response->json('data.rows');
    expect($rows)->toHaveCount(12)
        ->and($rows[0]['period_start'])->toBe('2027-01-01')
        ->and($rows[0]['period_end'])->toBe('2027-01-31')
        ->and($rows[0]['days'])->toBe(31)
        ->and($rows[0]['total_days'])->toBe(365)
        ->and($rows[0]['amount'])->toBe(1245.95)
        ->and($rows[0]['status'])->toBe('pending')
        ->and($rows[1]['days'])->toBe(28)
        ->and($rows[11]['period_end'])->toBe('2027-12-31');

    // The plan always adds up to the cost of the term, rounding included.
    $response->assertJsonPath('data.summary.total_amount', 14670.0)->assertJsonPath('data.summary.posted_amount', 0.0);
    expect(DeferralSchedule::query()->where('policy_id', $policy->id)->sum('amount'))->toEqualWithDelta(14670.0, 0.001);
});

test('a Swiss policy spreads the premium with the federal stamp duty, another jurisdiction another cost', function (): void {
    $swiss = ciPolicy($this, ['policy_number' => 'POL-CH', 'category' => 'PROPERTY_ALL_RISKS', 'fiscal_jurisdiction' => 'CH', 'currency' => 'CHF', 'provisional_premium' => 10000]);
    $italian = ciPolicy($this, ['policy_number' => 'POL-IT', 'category' => 'RCT_RCO', 'fiscal_jurisdiction' => 'IT', 'provisional_premium' => 10000]);

    $this->postJson(CI_API.'/policies/'.$swiss->id.'/generate-deferral-schedule')->assertCreated()->assertJsonPath('data.summary.total_amount', 10500.0);
    $this->postJson(CI_API.'/policies/'.$italian->id.'/generate-deferral-schedule')->assertCreated()->assertJsonPath('data.summary.total_amount', 12225.0);

    // Posting the whole year books exactly the cost of each term on the premium cost account.
    $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2027-12-31', 'policy_id' => (string) $swiss->id])->assertOk()->assertJsonPath('data.posted', 12);
    expect(ciDebitsOn($this, '6310'))->toBe('10500.00');

    $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2027-12-31', 'policy_id' => (string) $italian->id])->assertOk()->assertJsonPath('data.posted', 12);
    expect(ciDebitsOn($this, '6310'))->toBe('22725.00');
});

test('a multi-year policy splits exactly at the fiscal year end', function (): void {
    $policy = ciPolicy($this, [
        'policy_number' => 'POL-3Y', 'category' => 'PROPERTY_ALL_RISKS', 'fiscal_jurisdiction' => 'CH', 'currency' => 'CHF', 'provisional_premium' => 10000,
        'effective_date' => '2026-07-01', 'expiration_date' => '2028-07-01',
    ]);

    $response = $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertCreated();
    $years = collect($response->json('data.summary.by_fiscal_year'))->keyBy('fiscal_year');

    // 10,500 a year for 24 months = 21,000 over 731 days: 184 days in 2026, 365 in 2027 and 182 in 2028.
    $response->assertJsonPath('data.summary.total_amount', 21000.0);
    expect($response->json('data.rows'))->toHaveCount(24)
        ->and($years->keys()->all())->toBe([2026, 2027, 2028])
        ->and($years[2026]['pending'])->toEqualWithDelta(5285.91, 0.1)
        ->and($years[2027]['pending'])->toEqualWithDelta(10485.64, 0.1)
        ->and($years[2028]['pending'])->toEqualWithDelta(5228.45, 0.1)
        ->and($years[2026]['pending'] + $years[2027]['pending'] + $years[2028]['pending'])->toEqualWithDelta(21000.0, 0.001);
});

test('an explicit total cost overrides the premium of the policy', function (): void {
    $policy = ciPolicy($this);

    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule', ['total_cost' => 1200])->assertCreated()->assertJsonPath('data.summary.total_amount', 1200.0);
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule', ['total_cost' => 0])->assertUnprocessable()->assertJsonValidationErrors(['total_cost']);
});

test('posting is cumulative by date and each month reaches the ledger once', function (): void {
    $policy = ciPolicy($this, ['provisional_premium' => 12000]);
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertCreated();

    $first = $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2027-03-31'])->assertOk();
    $first->assertJsonPath('data.posted', 3)->assertJsonPath('data.skipped', 0);

    $firstAmount = (float) $first->json('data.amount');
    $posted = DeferralSchedule::query()->where('policy_id', $policy->id)->where('status', 'posted')->orderBy('period_start')->get();
    expect($posted)->toHaveCount(3)
        ->and($posted->pluck('journal_entry_id')->filter()->unique()->count())->toBe(3)
        ->and($posted->sum('amount'))->toEqualWithDelta($firstAmount, 0.001)
        ->and(ciDebitsOn($this, '6310'))->toBe(number_format($firstAmount, 2, '.', ''))
        ->and(ciCreditsOn($this, '1850'))->toBe(number_format($firstAmount, 2, '.', ''));

    // The same date again posts nothing: idempotent.
    $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2027-03-31'])->assertOk()->assertJsonPath('data.posted', 0);
    expect(DB::table('journal_entries')->where('tenant_id', $this->tenant->id)->where('source_document_type', 'corporate_insurance_deferral')->count())->toBe(3);

    // The next month only.
    $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2027-04-30'])->assertOk()->assertJsonPath('data.posted', 1);
    expect(DB::table('journal_entries')->where('tenant_id', $this->tenant->id)->where('source_document_type', 'corporate_insurance_deferral')->count())->toBe(4);

    // The entry of a month is dated at the end of the month and balances.
    $entry = DB::table('journal_entries')->where('tenant_id', $this->tenant->id)->where('source_document_type', 'corporate_insurance_deferral')->orderBy('posting_date')->first();
    expect((string) $entry->posting_date)->toStartWith('2027-01-31')->and($entry->status)->toBe('posted');
});

test('a month already marked as posted is not posted again', function (): void {
    $policy = ciPolicy($this, ['provisional_premium' => 12000]);
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertCreated();

    $row = DeferralSchedule::query()->where('policy_id', $policy->id)->orderBy('period_start')->firstOrFail();
    DB::table('policy_deferral_schedules')->where('id', $row->id)->update(['status' => 'posted', 'journal_entry_id' => (string) Str::uuid7()]);

    $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2027-01-31'])->assertOk()->assertJsonPath('data.posted', 0);
    expect(DB::table('journal_entries')->where('tenant_id', $this->tenant->id)->where('source_document_type', 'corporate_insurance_deferral')->count())->toBe(0);
});

test('the plan is built once, rebuilt only before any month is posted, and can book the premium on the prepaid account', function (): void {
    $policy = ciPolicy($this, ['provisional_premium' => 12000]);

    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule', ['book_inception' => true])->assertCreated();
    expect(ciDebitsOn($this, '1850'))->toBe('14670.00')->and(ciCreditsOn($this, '2010'))->toBe('14670.00');
    expect(CorporatePolicy::query()->findOrFail($policy->id)->inception_journal_entry_id)->not->toBeNull();

    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertUnprocessable()->assertJsonPath('code', 'schedule_exists');
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule', ['regenerate' => true, 'total_cost' => 6000])->assertCreated()->assertJsonPath('data.summary.total_amount', 6000.0);
    // The inception entry is not booked twice.
    expect(ciDebitsOn($this, '1850'))->toBe('14670.00');

    $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2027-01-31', 'policy_id' => (string) $policy->id])->assertOk()->assertJsonPath('data.posted', 1);
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule', ['regenerate' => true])->assertUnprocessable()->assertJsonPath('code', 'deferral_already_posted');

    // A policy with postings cannot be deleted.
    $this->deleteJson(CI_API.'/policies/'.$policy->id)->assertUnprocessable()->assertJsonPath('code', 'policy_has_postings');
});

test('a month without an open fiscal period is refused and stays pending', function (): void {
    $policy = ciPolicy($this, ['policy_number' => 'POL-2029', 'effective_date' => '2029-01-01', 'expiration_date' => '2030-01-01']);
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertCreated();

    $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2029-01-31'])->assertUnprocessable()->assertJsonPath('code', 'fiscal_period');

    expect(DeferralSchedule::query()->where('policy_id', $policy->id)->where('status', 'posted')->count())->toBe(0);
});

test('the plan of a policy of another company is not reachable', function (): void {
    $policy = ciPolicy($this);
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertCreated();

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $this->getJson(CI_API.'/policies/'.$policy->id.'/deferrals')->assertNotFound();
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertNotFound();
    $this->postJson(CI_API.'/deferrals/post-accounting-entries', ['as_of' => '2027-12-31'])->assertOk()->assertJsonPath('data.posted', 0);
});

test('the closing command posts the pending months of every company up to the end of the previous month, once', function (): void {
    $policy = ciPolicy($this, ['provisional_premium' => 12000]);
    $this->postJson(CI_API.'/policies/'.$policy->id.'/generate-deferral-schedule')->assertCreated();

    // Today is 2027-01-18: the previous month ended on 2026-12-31, nothing of this plan is due yet.
    $this->artisan('insurance:post-deferrals')->assertSuccessful();
    expect(DeferralSchedule::query()->where('policy_id', $policy->id)->where('status', 'posted')->count())->toBe(0);

    $this->artisan('insurance:post-deferrals', ['--as-of' => '2027-02-28'])->assertSuccessful();
    expect(DeferralSchedule::query()->where('policy_id', $policy->id)->where('status', 'posted')->count())->toBe(2);

    // Running it again for the same date posts nothing more.
    $this->artisan('insurance:post-deferrals', ['--as-of' => '2027-02-28'])->assertSuccessful();
    expect(DeferralSchedule::query()->where('policy_id', $policy->id)->where('status', 'posted')->count())->toBe(2)
        ->and(DB::table('journal_entries')->where('tenant_id', $this->tenant->id)->where('source_document_type', 'corporate_insurance_deferral')->count())->toBe(2);
});
