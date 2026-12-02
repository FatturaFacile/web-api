<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DebtAndLeasing\Models\BankGuaranteeAlert;
use Modules\DebtAndLeasing\Models\BankGuaranteeCommission;

require_once __DIR__.'/DebtSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dlSetUp($this);
});

function dlCreateFacility(object $test, string $ceiling = '100000.00', string $code = 'CAST-001', string $currency = 'EUR'): string
{
    return (string) $test->postJson(DL_API.'/guarantee-facilities', [
        'issuer_bank_id' => (string) $test->lender->id, 'code' => $code, 'currency' => $currency, 'ceiling_amount' => $ceiling,
        'valid_from' => '2026-01-01', 'valid_until' => '2026-12-31',
    ])->assertCreated()->json('data.id');
}

/**
 * @param  array<string, mixed>  $overrides
 */
function dlCreateGuarantee(object $test, array $overrides = []): string
{
    return (string) $test->postJson(DL_API.'/guarantees', dlGuaranteePayload($test, $overrides))->assertCreated()->json('data.id');
}

test('a guarantee schedules its quarterly commissions, the last partial period pro rata', function (): void {
    $id = dlCreateGuarantee($this);

    $response = $this->getJson(DL_API.'/guarantees/'.$id.'/commissions')->assertOk()->assertJsonCount(4, 'data');

    expect(array_column($response->json('data'), 'due_date'))->toBe(['2026-01-10', '2026-04-10', '2026-07-10', '2026-10-10'])
        ->and(array_column($response->json('data'), 'commission_amount'))->toBe(['500.00', '500.00', '500.00', '451.09'])
        ->and($response->json('data.3.period_end_date'))->toBe('2026-12-31');

    $this->getJson(DL_API.'/guarantees/'.$id)->assertOk()
        ->assertJsonPath('data.status', 'active')
        ->assertJsonPath('data.guaranteed_amount', '100000.00')
        ->assertJsonPath('data.issuer_name', 'Banca Mutuante Spa');
});

test('the minimum commission applies and the commission forecast groups the expected commissions by month', function (): void {
    dlCreateGuarantee($this);
    dlCreateGuarantee($this, ['guarantee_number' => 'FID-MIN', 'guaranteed_amount' => '1000.00', 'minimum_commission_amount' => '25.00', 'issue_date' => '2026-07-20', 'expiry_date' => '2026-12-31']);

    $forecast = $this->getJson(DL_API.'/guarantee-commissions/forecast?from=2026-07-01&to=2026-12-31')->assertOk();

    expect($forecast->json('data.by_month'))->toBe(['2026-07' => '500.00', '2026-10' => '476.09'])
        ->and($forecast->json('data.total'))->toBe('976.09')
        ->and($forecast->json('data.items'))->toHaveCount(4);
});

test('a guarantee cannot exceed the ceiling or the currency of its facility', function (): void {
    $facility = dlCreateFacility($this);
    dlCreateGuarantee($this, ['credit_facility_line_id' => $facility, 'guaranteed_amount' => '95000.00']);

    $this->postJson(DL_API.'/guarantees', dlGuaranteePayload($this, ['guarantee_number' => 'FID-2', 'credit_facility_line_id' => $facility, 'guaranteed_amount' => '10000.00']))
        ->assertStatus(422)->assertJsonPath('code', 'facility_ceiling_exceeded');
    $this->postJson(DL_API.'/guarantees', dlGuaranteePayload($this, ['guarantee_number' => 'FID-3', 'credit_facility_line_id' => $facility, 'guaranteed_amount' => '1000.00', 'currency' => 'CHF']))
        ->assertStatus(422)->assertJsonPath('code', 'facility_currency_mismatch');

    $listed = $this->getJson(DL_API.'/guarantee-facilities')->assertOk();
    expect($listed->json('data.0.used_amount'))->toBe('95000.00')
        ->and($listed->json('data.0.available_amount'))->toBe('5000.00')
        ->and($listed->json('data.0.utilization_percent'))->toBe('95.00');
});

test('the payload of a guarantee is validated', function (): void {
    $this->postJson(DL_API.'/guarantees', dlGuaranteePayload($this, ['expiry_date' => '2026-01-01']))->assertStatus(422)->assertJsonValidationErrors(['expiry_date']);
    $this->postJson(DL_API.'/guarantees', dlGuaranteePayload($this, ['guarantee_purpose' => 'other']))->assertStatus(422)->assertJsonValidationErrors(['guarantee_purpose']);

    dlCreateGuarantee($this);
    $this->postJson(DL_API.'/guarantees', dlGuaranteePayload($this))->assertStatus(422)->assertJsonValidationErrors(['guarantee_number']);
});

test('the check raises the expiry, renewal notice, release request and facility alerts once', function (): void {
    $facility = dlCreateFacility($this);
    $id = dlCreateGuarantee($this, [
        'credit_facility_line_id' => $facility, 'guaranteed_amount' => '95000.00', 'expiry_date' => '2026-07-01',
        'project_completion_expected_date' => '2026-06-01', 'auto_renewal_flag' => true, 'auto_renewal_notice_days' => 60,
    ]);

    $this->postJson(DL_API.'/guarantee-alerts/check')->assertOk()
        ->assertJsonPath('data.guarantees_checked', 1)
        ->assertJsonPath('data.alerts_created', 4)
        ->assertJsonPath('data.status_changes', 2)
        ->assertJsonPath('data.facilities_checked', 1);

    $alerts = $this->getJson(DL_API.'/guarantee-alerts')->assertOk()->assertJsonCount(4, 'data');
    $byType = collect($alerts->json('data'))->keyBy('alert_type');

    expect($byType->keys()->sort()->values()->all())->toBe(['expiry_approaching', 'facility_utilization_high', 'release_request_due', 'renewal_notice_deadline'])
        ->and($byType['expiry_approaching']['params']['days_left'])->toBe(16)
        ->and($byType['expiry_approaching']['severity'])->toBe('warning')
        ->and($byType['renewal_notice_deadline']['due_date'])->toBe('2026-05-02')
        ->and($byType['renewal_notice_deadline']['severity'])->toBe('critical')
        ->and($byType['release_request_due']['params']['commission_per_period'])->toBe('475.00')
        ->and($byType['facility_utilization_high']['params']['percent'])->toBe('95.00');

    $this->getJson(DL_API.'/guarantees/'.$id)->assertJsonPath('data.status', 'pending_release')->assertJsonPath('data.renewal_notice_deadline', '2026-05-02');

    // Running it again changes nothing.
    $this->postJson(DL_API.'/guarantee-alerts/check')->assertOk()->assertJsonPath('data.alerts_created', 0)->assertJsonPath('data.status_changes', 0);
    expect(BankGuaranteeAlert::query()->count())->toBe(4);
});

test('an expired guarantee that was not released raises a critical alert unless it renews tacitly', function (): void {
    dlCreateGuarantee($this, ['guarantee_number' => 'FID-OLD', 'issue_date' => '2025-01-10', 'expiry_date' => '2026-06-01']);
    dlCreateGuarantee($this, ['guarantee_number' => 'FID-TACIT', 'issue_date' => '2025-01-10', 'expiry_date' => '2026-06-01', 'auto_renewal_flag' => true]);

    $this->postJson(DL_API.'/guarantee-alerts/check')->assertOk()->assertJsonPath('data.alerts_created', 1);

    $alert = $this->getJson(DL_API.'/guarantee-alerts')->json('data.0');
    expect($alert['alert_type'])->toBe('expired_not_released')->and($alert['severity'])->toBe('critical')->and($alert['params']['days_overdue'])->toBe(14);
});

test('an alert can be acknowledged', function (): void {
    dlCreateGuarantee($this, ['expiry_date' => '2026-07-01']);
    $this->postJson(DL_API.'/guarantee-alerts/check')->assertOk();
    $alertId = (string) $this->getJson(DL_API.'/guarantee-alerts')->json('data.0.id');

    $this->postJson(DL_API.'/guarantee-alerts/'.$alertId.'/acknowledge')->assertOk()->assertJsonPath('data.status', 'acknowledged');
    $this->getJson(DL_API.'/guarantee-alerts?status=acknowledged')->assertJsonCount(1, 'data');
});

test('the release of the original deed closes the guarantee, stops the commissions and resolves its alerts', function (): void {
    $id = dlCreateGuarantee($this, ['project_completion_expected_date' => '2026-06-01']);
    $this->postJson(DL_API.'/guarantee-alerts/check')->assertOk();
    expect(BankGuaranteeAlert::query()->where('status', 'open')->count())->toBeGreaterThan(0);

    $this->postJson(DL_API.'/guarantees/'.$id.'/release', ['event_date' => '2026-06-20', 'notes' => 'Originale restituito'])->assertOk()
        ->assertJsonPath('data.status', 'released_returned')
        ->assertJsonPath('data.released_returned_at', '2026-06-20');

    // Only the commissions that start before the release stay.
    $this->getJson(DL_API.'/guarantees/'.$id.'/commissions')->assertJsonCount(2, 'data');
    expect(BankGuaranteeAlert::query()->where('status', 'open')->count())->toBe(0)
        ->and(BankGuaranteeCommission::query()->where('status', 'scheduled')->count())->toBe(2);

    $this->postJson(DL_API.'/guarantees/'.$id.'/release', ['event_date' => '2026-06-21'])->assertStatus(422)->assertJsonPath('code', 'guarantee_closed');
    $this->putJson(DL_API.'/guarantees/'.$id, ['description' => 'x'])->assertStatus(422)->assertJsonPath('code', 'guarantee_closed');
});

test('a called guarantee is escussed for the amount asked by the beneficiary', function (): void {
    $id = dlCreateGuarantee($this);

    $this->postJson(DL_API.'/guarantees/'.$id.'/call', ['event_date' => '2026-06-10', 'called_amount' => '200000.00'])->assertStatus(422)->assertJsonPath('code', 'called_amount_exceeds_guarantee');
    $this->postJson(DL_API.'/guarantees/'.$id.'/call', ['event_date' => '2026-06-10', 'called_amount' => '30000.00'])->assertOk()
        ->assertJsonPath('data.status', 'called_escussed')
        ->assertJsonPath('data.called_amount', '30000.00');
});

test('a renewed expiry date reactivates an expiring guarantee and rebuilds the commissions', function (): void {
    $id = dlCreateGuarantee($this, ['expiry_date' => '2026-07-01']);
    $this->postJson(DL_API.'/guarantee-alerts/check')->assertOk();
    $this->getJson(DL_API.'/guarantees/'.$id)->assertJsonPath('data.status', 'expiring_soon');

    $this->putJson(DL_API.'/guarantees/'.$id, ['expiry_date' => '2027-06-30'])->assertOk()->assertJsonPath('data.status', 'active');
    $this->getJson(DL_API.'/guarantees/'.$id.'/commissions')->assertJsonCount(6, 'data');
});

test('a commission is posted to the Prima Nota once', function (): void {
    $id = dlCreateGuarantee($this);
    $commissionId = (string) $this->getJson(DL_API.'/guarantees/'.$id.'/commissions')->json('data.0.id');

    $this->postJson(DL_API.'/guarantee-commissions/'.$commissionId.'/post')->assertOk()->assertJsonPath('data.status', 'posted');

    expect(treasuryPostings('guarantee_commission', $commissionId))->toBe([
        ['6830', '500.00', '0.00'],
        ['1100', '0.00', '500.00'],
    ]);
    $this->postJson(DL_API.'/guarantee-commissions/'.$commissionId.'/post')->assertStatus(422)->assertJsonPath('code', 'commission_already_posted');

    // A posted commission survives a rebuild of the schedule.
    $this->putJson(DL_API.'/guarantees/'.$id, ['commission_rate_percent' => '1'])->assertOk();
    $commissions = $this->getJson(DL_API.'/guarantees/'.$id.'/commissions')->json('data');
    expect($commissions)->toHaveCount(4)->and($commissions[0]['status'])->toBe('posted')->and($commissions[0]['commission_amount'])->toBe('500.00')->and($commissions[1]['commission_amount'])->toBe('1000.00');
});

test('a guarantee of another company is not reachable', function (): void {
    $id = dlCreateGuarantee($this);

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(DL_API.'/guarantees/'.$id)->assertNotFound();
    $this->postJson(DL_API.'/guarantees/'.$id.'/release', ['event_date' => '2026-06-20'])->assertNotFound();
    $this->getJson(DL_API.'/guarantees')->assertOk()->assertJsonCount(0, 'data');
});
