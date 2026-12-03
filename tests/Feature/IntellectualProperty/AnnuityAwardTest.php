<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\IntellectualProperty\Models\IpAnnuitySchedule;
use Modules\IntellectualProperty\Models\IpNationalFiling;

require_once __DIR__.'/IpSupport.php';

uses(RefreshDatabase::class);

function ipFirstAnnuity(string $filingId): IpAnnuitySchedule
{
    return IpAnnuitySchedule::query()->where('ip_national_filing_id', $filingId)->where('annuity_year_or_cycle', 3)->firstOrFail();
}

test('a payment closes the annuity and cannot be recorded twice', function (): void {
    ipSetUp($this);
    $filingId = ipFiling($this, (string) ipFamily($this)->id);
    $row = ipFirstAnnuity($filingId);

    $this->postJson(IP_API.'/annuities/'.$row->id.'/pay', ['paid_date' => '2027-01-12'])->assertOk()->assertJsonPath('data.payment_status', 'PAID')->assertJsonPath('data.paid_date', '2027-01-12');
    $this->postJson(IP_API.'/annuities/'.$row->id.'/pay', ['paid_date' => '2027-01-13'])->assertUnprocessable()->assertJsonPath('code', 'annuity_closed');
    $this->postJson(IP_API.'/annuities/'.$row->id.'/waive')->assertUnprocessable()->assertJsonPath('code', 'annuity_closed');
});

test('a payment cannot be dated in the future and the expense invoice must exist', function (): void {
    ipSetUp($this);
    $row = ipFirstAnnuity(ipFiling($this, (string) ipFamily($this)->id));

    $this->postJson(IP_API.'/annuities/'.$row->id.'/pay', ['paid_date' => '2027-02-01'])->assertUnprocessable()->assertJsonValidationErrors(['paid_date']);
    $this->postJson(IP_API.'/annuities/'.$row->id.'/pay', ['paid_date' => '2027-01-12', 'expense_invoice_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors(['expense_invoice_id']);
});

test('waiving an annuity abandons the maintenance of the right', function (): void {
    ipSetUp($this);
    $row = ipFirstAnnuity(ipFiling($this, (string) ipFamily($this)->id));

    $this->postJson(IP_API.'/annuities/'.$row->id.'/waive')->assertOk()->assertJsonPath('data.payment_status', 'WAIVED_ABANDONED');
});

test('the ledger is filtered by status and by due date range', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    ipFiling($this, (string) $family->id);

    $this->getJson(IP_API.'/annuities?status=DUE_SOON')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.filing.application_number', 'EP24160001.4');
    $this->getJson(IP_API.'/annuities?from=2027-01-01&to=2028-12-31')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(IP_API.'/annuities?family_id='.$family->id)->assertOk()->assertJsonCount(18, 'data');
});

test('the daily scan raises the alerts, moves overdue rows into the grace period and lapses them after it', function (): void {
    ipSetUp($this);
    $filingId = ipFiling($this, (string) ipFamily($this)->id);
    $row = ipFirstAnnuity($filingId);

    $this->artisan('ip:check-statutory-deadlines', ['--date' => '2027-01-15'])->assertExitCode(0);
    $row->refresh();
    expect($row->payment_status->value)->toBe('DUE_SOON')
        ->and($row->alert_90d_sent_at)->not->toBeNull()
        ->and($row->alert_60d_sent_at)->toBeNull()
        ->and(DB::table('notifications')->count())->toBe(1);

    // Running again the same day sends nothing new.
    $this->artisan('ip:check-statutory-deadlines', ['--date' => '2027-01-15'])->assertExitCode(0);
    expect(DB::table('notifications')->count())->toBe(1);

    $this->artisan('ip:check-statutory-deadlines', ['--date' => '2027-03-05'])->assertExitCode(0);
    $row->refresh();
    expect($row->alert_60d_sent_at)->not->toBeNull()
        ->and($row->alert_30d_sent_at)->not->toBeNull()
        ->and(DB::table('notifications')->count())->toBe(2);

    $this->artisan('ip:check-statutory-deadlines', ['--date' => '2027-04-15'])->assertExitCode(0);
    expect($row->refresh()->payment_status->value)->toBe('IN_GRACE_PERIOD');

    $this->artisan('ip:check-statutory-deadlines', ['--date' => '2027-10-05'])->assertExitCode(0);
    expect($row->refresh()->payment_status->value)->toBe('LAPSED')
        ->and(IpNationalFiling::query()->findOrFail($filingId)->status->value)->toBe('LAPSED_EXPIRED');
});

test('the daily scan leaves paid annuities alone and can be limited to one company', function (): void {
    ipSetUp($this);
    $row = ipFirstAnnuity(ipFiling($this, (string) ipFamily($this)->id));
    $this->postJson(IP_API.'/annuities/'.$row->id.'/pay', ['paid_date' => '2027-01-12'])->assertOk();

    $this->artisan('ip:check-statutory-deadlines', ['--date' => '2027-10-05', '--tenant' => $this->otherTenant->id])->assertExitCode(0);
    $this->artisan('ip:check-statutory-deadlines', ['--date' => '2027-10-05', '--tenant' => $this->tenant->id])->assertExitCode(0);

    expect($row->refresh()->payment_status->value)->toBe('PAID');
});

test('the scan expires the active agreements past their end date', function (): void {
    ipSetUp($this);
    $counterparty = ipContact($this->tenant);
    $agreement = ipAgreement($this, (string) $counterparty->id, ['expiration_date' => '2027-06-30']);

    $this->artisan('ip:check-statutory-deadlines', ['--date' => '2027-07-01'])->assertExitCode(0);

    expect($agreement->refresh()->status->value)->toBe('EXPIRED');
});

function ipAwardPayload(array $overrides = []): array
{
    return array_merge([
        'legal_regime' => 'IT_ART_64_CPI', 'invention_category' => 'COMPANY_INVENTION', 'patent_value' => 200000, 'annual_salary' => 60000, 'company_contribution_pct' => 40,
        'contribution_percentage' => 50, 'external_inventor_name' => 'Giulia Rossi', 'currency' => 'EUR',
    ], $overrides);
}

test('the fair award is previewed without being saved', function (): void {
    ipSetUp($this);

    $this->postJson(IP_API.'/awards/preview', ipAwardPayload())->assertOk()->assertJsonPath('data.award_amount', 60000)->assertJsonPath('data.basis.fair_value', 60000);
    $this->postJson(IP_API.'/awards/preview', ipAwardPayload(['legal_regime' => 'CH_ART_332_CO', 'invention_category' => 'OCCASIONAL_INVENTION', 'patent_value' => 500000, 'company_contribution_pct' => 20, 'annual_salary' => 100000, 'contribution_percentage' => 100]))
        ->assertOk()->assertJsonPath('data.award_amount', 200000)->assertJsonPath('data.basis.capped', true);
    $this->postJson(IP_API.'/awards/preview', ipAwardPayload(['legal_regime' => 'FR']))->assertUnprocessable()->assertJsonValidationErrors(['legal_regime']);
});

test('an inventor award is saved with its basis and goes through approval and payment', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);

    $id = (string) $this->postJson(IP_API.'/families/'.$family->id.'/awards', ipAwardPayload())->assertCreated()
        ->assertJsonPath('data.award_amount', 60000)->assertJsonPath('data.payment_status', 'CALCULATED')->assertJsonPath('data.award_calculation_basis.fair_value', 60000)->json('data.id');

    $this->postJson(IP_API.'/awards/'.$id.'/pay', ['paid_date' => '2027-01-14'])->assertUnprocessable()->assertJsonPath('code', 'award_invalid_transition');
    $this->postJson(IP_API.'/awards/'.$id.'/approve')->assertOk()->assertJsonPath('data.payment_status', 'APPROVED');
    $this->postJson(IP_API.'/awards/'.$id.'/pay', ['paid_date' => '2027-01-14'])->assertOk()->assertJsonPath('data.payment_status', 'PAID');
    $this->putJson(IP_API.'/awards/'.$id, ipAwardPayload(['patent_value' => 1]))->assertUnprocessable()->assertJsonPath('code', 'award_paid');
    $this->deleteJson(IP_API.'/awards/'.$id)->assertUnprocessable()->assertJsonPath('code', 'award_paid');
    $this->getJson(IP_API.'/families/'.$family->id.'/awards')->assertOk()->assertJsonCount(1, 'data');
});

test('an unpaid award is calculated again when changed and can be deleted', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);
    $id = (string) $this->postJson(IP_API.'/families/'.$family->id.'/awards', ipAwardPayload())->assertCreated()->json('data.id');

    $this->putJson(IP_API.'/awards/'.$id, ipAwardPayload(['patent_value' => 100000]))->assertOk()->assertJsonPath('data.award_amount', 30000);
    $this->deleteJson(IP_API.'/awards/'.$id)->assertOk();
    $this->getJson(IP_API.'/families/'.$family->id.'/awards')->assertOk()->assertJsonCount(0, 'data');
});

test('an award needs an inventor and the contributions of a family cannot exceed one hundred percent', function (): void {
    ipSetUp($this);
    $family = ipFamily($this);

    $this->postJson(IP_API.'/families/'.$family->id.'/awards', ipAwardPayload(['external_inventor_name' => null]))->assertUnprocessable()->assertJsonPath('code', 'inventor_required');

    $this->postJson(IP_API.'/families/'.$family->id.'/awards', ipAwardPayload(['contribution_percentage' => 70]))->assertCreated();
    $this->postJson(IP_API.'/families/'.$family->id.'/awards', ipAwardPayload(['contribution_percentage' => 40, 'external_inventor_name' => 'Marco Bianchi']))->assertUnprocessable()->assertJsonPath('code', 'contribution_exceeds_total');
});
