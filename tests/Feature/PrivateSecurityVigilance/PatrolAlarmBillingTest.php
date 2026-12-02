<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;
use Modules\PrivateSecurityVigilance\Models\ContractInvoice;
use Modules\PrivateSecurityVigilance\Models\NfcCheckpointScan;

require_once __DIR__.'/PrivateSecuritySupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    psSetUp($this);
});

/**
 * A started night shift on the tour NFC-1 .. NFC-4.
 *
 * @return array{0: string, 1: string}
 */
function psStartedPatrol(object $test): array
{
    $guard = psCompliantGuard($test);
    $siteId = psSite($test);
    $tourId = psTour($test, $siteId);
    $shiftId = psShift($test, $guard, ['site_id' => $siteId, 'patrol_tour_id' => $tourId]);
    $test->postJson(PS_API.'/guard-shifts/'.$shiftId.'/status', ['status' => 'in_progress'])->assertOk();
    $test->travelTo('2027-01-19 22:50:00');

    return [$shiftId, $tourId];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function psScanPayload(string $shiftId, string $uid, string $at, array $overrides = []): array
{
    return array_merge(['guard_shift_schedule_id' => $shiftId, 'scanned_nfc_uid' => $uid, 'scanned_at' => $at, 'latitude' => 45.4045, 'longitude' => 10.9981], $overrides);
}

test('the NFC scans are judged on sequence, time window and position', function (): void {
    [$shiftId] = psStartedPatrol($this);

    $this->postJson(PS_API.'/patrol-scans', ['scans' => [psScanPayload($shiftId, 'NFC-1', '2027-01-19 22:02:00')]])->assertCreated()->assertJsonPath('data.0.scan_status', 'on_time');
    $this->postJson(PS_API.'/patrol-scans', ['scans' => [psScanPayload($shiftId, 'NFC-2', '2027-01-19 22:40:00')]])->assertCreated()->assertJsonPath('data.0.scan_status', 'late');
    $this->postJson(PS_API.'/patrol-scans', ['scans' => [psScanPayload($shiftId, 'NFC-4', '2027-01-19 22:36:00')]])->assertCreated()->assertJsonPath('data.0.scan_status', 'out_of_sequence');
    $this->postJson(PS_API.'/patrol-scans', ['scans' => [psScanPayload($shiftId, 'NFC-3', '2027-01-19 22:21:00', ['latitude' => 45.5, 'longitude' => 11.1])]])
        ->assertCreated()->assertJsonPath('data.0.scan_status', 'geofence_mismatch');

    $this->getJson(PS_API.'/guard-shifts/'.$shiftId.'/patrol-progress')->assertOk()->assertJsonFragment(['checkpoint_name' => 'Checkpoint 1', 'scan_status' => 'on_time']);
    $this->getJson(PS_API.'/alerts')->assertOk()->assertJsonFragment(['alert_type' => 'out_of_sequence_scan']);
});

test('an offline batch is stored once even when the terminal sends it twice', function (): void {
    [$shiftId] = psStartedPatrol($this);
    $batch = ['scans' => [
        psScanPayload($shiftId, 'NFC-1', '2027-01-19 22:01:00', ['client_reference' => 'dev-1-0001']),
        psScanPayload($shiftId, 'NFC-2', '2027-01-19 22:11:00', ['client_reference' => 'dev-1-0002']),
    ]];

    $this->postJson(PS_API.'/patrol-scans', $batch)->assertCreated();
    $this->postJson(PS_API.'/patrol-scans', $batch)->assertCreated();

    expect(NfcCheckpointScan::query()->where('guard_shift_schedule_id', $shiftId)->count())->toBe(2);
});

test('an unknown tag is reported without losing the rest of the batch', function (): void {
    [$shiftId] = psStartedPatrol($this);

    $response = $this->postJson(PS_API.'/patrol-scans', ['scans' => [
        psScanPayload($shiftId, 'NFC-UNKNOWN', '2027-01-19 22:00:00'),
        psScanPayload($shiftId, 'NFC-1', '2027-01-19 22:01:00'),
    ]])->assertCreated();

    expect($response->json('data'))->toHaveCount(1)->and(NfcCheckpointScan::query()->count())->toBe(1);
});

test('a recorded scan can never be changed or removed', function (): void {
    [$shiftId] = psStartedPatrol($this);
    $this->postJson(PS_API.'/patrol-scans', ['scans' => [psScanPayload($shiftId, 'NFC-1', '2027-01-19 22:01:00')]])->assertCreated();

    $scan = NfcCheckpointScan::query()->firstOrFail();

    expect(fn () => $scan->forceFill(['anomaly_notes' => 'edited'])->save())->toThrow(Exception::class)
        ->and(fn () => $scan->delete())->toThrow(Exception::class);
});

test('a checkpoint that is not scanned before its tolerance window ends is a missed checkpoint with an alert, once', function (): void {
    [$shiftId] = psStartedPatrol($this);
    $this->postJson(PS_API.'/patrol-scans', ['scans' => [psScanPayload($shiftId, 'NFC-1', '2027-01-19 22:01:00')]])->assertCreated();

    $this->travelTo('2027-01-19 22:32:00');
    $this->postJson(PS_API.'/patrol-tours/evaluate-missed')->assertOk()->assertJsonCount(2, 'data');

    $this->travelTo('2027-01-19 23:30:00');
    $this->postJson(PS_API.'/patrol-tours/evaluate-missed')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson(PS_API.'/patrol-tours/evaluate-missed')->assertOk()->assertJsonCount(0, 'data');

    expect(NfcCheckpointScan::query()->where('scan_status', 'missed')->count())->toBe(3);
    $this->getJson(PS_API.'/alerts')->assertOk()->assertJsonFragment(['alert_type' => 'missed_patrol_checkpoint']);
});

test('the response time of an intervention is measured against the SLA of the contract and the signature seals the report', function (): void {
    $guard = psCompliantGuard($this);
    $customer = psCustomer($this);
    $contractId = psContract($this, $customer);

    $id = (string) $this->postJson(PS_API.'/alarm-interventions', [
        'customer_id' => (string) $customer->id, 'vigilance_contract_id' => $contractId, 'alarm_type' => 'intrusion', 'alarm_received_at' => '2027-01-17 02:00:00',
    ])->assertCreated()->assertJsonPath('data.sla_target_minutes', 15)->json('data.id');

    $this->postJson(PS_API.'/alarm-interventions/'.$id.'/arrive')->assertStatus(409)->assertJsonPath('code', 'alarm_not_dispatched');
    $this->postJson(PS_API.'/alarm-interventions/'.$id.'/dispatch', ['assigned_guard_id' => (string) $guard->id, 'guard_dispatched_at' => '2027-01-17 02:04:00'])->assertOk()
        ->assertJsonPath('data.dispatch_reaction_seconds', 240);
    $this->postJson(PS_API.'/alarm-interventions/'.$id.'/arrive', ['guard_arrived_at' => '2027-01-17 02:12:00'])->assertOk()
        ->assertJsonPath('data.total_response_minutes', 12)->assertJsonPath('data.sla_met', true);
    $this->postJson(PS_API.'/alarm-interventions/'.$id.'/close', ['outcome' => 'verified_break_in', 'findings_summary' => 'Forced door', 'intervention_closed_at' => '2027-01-17 02:50:00', 'police_notified' => true, 'police_case_number' => 'PS-1'])
        ->assertOk()->assertJsonPath('data.outcome', 'verified_break_in');

    $this->postJson(PS_API.'/alarm-interventions/'.$id.'/sign', ['customer_signature_data' => 'data:image/png;base64,AAAA', 'customer_signer_name' => 'Mario Bianchi'])->assertOk()->assertJsonPath('data.is_signed', true);
    $this->putJson(PS_API.'/alarm-interventions/'.$id, ['findings_summary' => 'Edited'])->assertStatus(409)->assertJsonPath('code', 'report_signed');
    $this->postJson(PS_API.'/alarm-interventions/'.$id.'/close', ['outcome' => 'other', 'findings_summary' => 'Edited'])->assertStatus(409)->assertJsonPath('code', 'report_signed');
});

test('an arrival after the target breaches the SLA and the report numbers are progressive', function (): void {
    $guard = psCompliantGuard($this);
    $customer = psCustomer($this);
    $contractId = psContract($this, $customer);
    $numbers = [];

    foreach (['02:00:00', '03:00:00'] as $index => $time) {
        $id = (string) $this->postJson(PS_API.'/alarm-interventions', [
            'customer_id' => (string) $customer->id, 'vigilance_contract_id' => $contractId, 'alarm_type' => 'panic_hold_up', 'alarm_received_at' => '2027-01-17 '.$time,
        ])->assertCreated()->json('data.id');
        $numbers[] = AlarmIntervention::query()->findOrFail($id)->report_number;
        $this->postJson(PS_API.'/alarm-interventions/'.$id.'/dispatch', ['assigned_guard_id' => (string) $guard->id, 'guard_dispatched_at' => '2027-01-17 '.$time])->assertOk();
        $this->postJson(PS_API.'/alarm-interventions/'.$id.'/arrive', ['guard_arrived_at' => $index === 0 ? '2027-01-17 02:20:00' : '2027-01-17 03:15:00'])->assertOk()
            ->assertJsonPath('data.sla_met', $index !== 0 ? true : false);
    }

    expect($numbers)->toBe(['AL-2027-000001', 'AL-2027-000002']);
});

test('an expired guard cannot be dispatched to an alarm', function (): void {
    $guard = psGuard($this);

    foreach (['prefectural_decree', 'medical_fitness_certificate', 'shooting_range_qualification'] as $type) {
        psLicense($this, $guard, $type, '2028-12-31');
    }

    psLicense($this, $guard, 'firearm_carry_license', '2027-01-01');
    $customer = psCustomer($this);
    $id = (string) $this->postJson(PS_API.'/alarm-interventions', ['customer_id' => (string) $customer->id, 'alarm_type' => 'intrusion', 'alarm_received_at' => '2027-01-17 02:00:00'])->assertCreated()->json('data.id');

    $this->postJson(PS_API.'/alarm-interventions/'.$id.'/dispatch', ['assigned_guard_id' => (string) $guard->id])->assertStatus(422)->assertJsonPath('code', 'guard_not_compliant');
});

/**
 * Closes an intervention of the contract on a day of January 2027 with the given outcome.
 */
function psClosedAlarm(object $test, string $customerId, string $contractId, string $guardId, string $day, string $outcome): void
{
    $id = (string) $test->postJson(PS_API.'/alarm-interventions', [
        'customer_id' => $customerId, 'vigilance_contract_id' => $contractId, 'alarm_type' => 'intrusion', 'alarm_received_at' => '2027-01-'.$day.' 02:00:00',
    ])->assertCreated()->json('data.id');
    $test->postJson(PS_API.'/alarm-interventions/'.$id.'/dispatch', ['assigned_guard_id' => $guardId, 'guard_dispatched_at' => '2027-01-'.$day.' 02:03:00'])->assertOk();
    $test->postJson(PS_API.'/alarm-interventions/'.$id.'/arrive', ['guard_arrived_at' => '2027-01-'.$day.' 02:10:00'])->assertOk();
    $test->postJson(PS_API.'/alarm-interventions/'.$id.'/close', ['outcome' => $outcome, 'findings_summary' => 'Checked', 'intervention_closed_at' => '2027-01-'.$day.' 02:40:00'])->assertOk();
}

test('the invoice of the month is the recurring fee plus the extra callouts and the false alarm surcharge', function (): void {
    psFakeInvoicing();
    $guard = psCompliantGuard($this);
    $customer = psCustomer($this);
    $contractId = psContract($this, $customer);

    psClosedAlarm($this, (string) $customer->id, $contractId, (string) $guard->id, '05', 'verified_break_in');
    psClosedAlarm($this, (string) $customer->id, $contractId, (string) $guard->id, '09', 'false_alarm_user');

    $preview = $this->postJson(PS_API.'/billing/preview', ['year' => 2027, 'month' => 1])->assertOk()
        ->assertJsonPath('data.contracts.0.status', 'ready')
        ->assertJsonPath('data.contracts.0.callouts.total', 2)
        ->assertJsonPath('data.contracts.0.callouts.covered', 1)
        ->assertJsonPath('data.contracts.0.callouts.extra', 1)
        ->assertJsonPath('data.contracts.0.totals.net', '545.00')
        ->assertJsonPath('data.contracts.0.totals.vat', '119.90')
        ->assertJsonPath('data.contracts.0.totals.gross', '664.90');

    expect(array_column($preview->json('data.contracts.0.lines'), 'kind'))->toBe(['recurring', 'extra_callout', 'false_alarm_surcharge'])
        ->and(ContractInvoice::query()->count())->toBe(0);
});

test('an invoice is generated once per period and the callouts are never billed twice', function (): void {
    psFakeInvoicing();
    $guard = psCompliantGuard($this);
    $customer = psCustomer($this);
    $contractId = psContract($this, $customer);

    psClosedAlarm($this, (string) $customer->id, $contractId, (string) $guard->id, '05', 'verified_break_in');
    psClosedAlarm($this, (string) $customer->id, $contractId, (string) $guard->id, '09', 'false_alarm_user');

    $this->postJson(PS_API.'/billing/generate', ['year' => 2027, 'month' => 1])->assertCreated()->assertJsonPath('data.contracts.0.status', 'invoiced');
    $this->postJson(PS_API.'/billing/generate', ['year' => 2027, 'month' => 1])->assertCreated()->assertJsonPath('data.contracts.0.status', 'skipped');

    $billed = AlarmIntervention::query()->whereNotNull('billed_invoice_id')->count();
    $row = ContractInvoice::query()->firstOrFail();

    expect(ContractInvoice::query()->count())->toBe(1)
        ->and($billed)->toBe(1)
        ->and((float) $row->total_net)->toBe(545.0)
        ->and($row->extra_callouts_count)->toBe(1);
});

test('a contract that is not in force in the month is skipped and an used contract cannot be removed', function (): void {
    psFakeInvoicing();
    $guard = psCompliantGuard($this);
    $customer = psCustomer($this);
    $contractId = psContract($this, $customer, null, ['start_date' => '2027-03-01']);

    $this->postJson(PS_API.'/billing/preview', ['year' => 2027, 'month' => 1])->assertOk()->assertJsonPath('data.contracts.0.skip_reason', 'contract_not_in_force');

    $active = psContract($this, $customer);
    psClosedAlarm($this, (string) $customer->id, $active, (string) $guard->id, '05', 'verified_break_in');

    $this->deleteJson(PS_API.'/vigilance-contracts/'.$active)->assertStatus(409)->assertJsonPath('code', 'contract_in_use');
    $this->deleteJson(PS_API.'/vigilance-contracts/'.$contractId)->assertOk();
});

test('the roles see and write only their own areas', function (): void {
    $guard = psCompliantGuard($this);
    $shiftId = psShift($this, $guard);
    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/status', ['status' => 'in_progress'])->assertOk();

    treasuryActor($this, 'member');

    $this->getJson(PS_API.'/dashboard')->assertOk();
    $this->getJson(PS_API.'/security-guards')->assertOk();
    $this->postJson(PS_API.'/security-guards', ['badge_number' => 'NOPE', 'full_name' => 'No Way', 'qualification' => 'armed_gpg', 'jurisdiction_profile' => 'IT_DM_269_2010'])->assertForbidden();
    $this->postJson(PS_API.'/guard-shifts', psShiftPayload($guard, ['scheduled_start_at' => '2027-01-25 20:00:00', 'scheduled_end_at' => '2027-01-26 04:00:00']))->assertForbidden();
    $this->postJson(PS_API.'/billing/generate', ['year' => 2027, 'month' => 1])->assertForbidden();
    $this->postJson(PS_API.'/billing/preview', ['year' => 2027, 'month' => 1])->assertForbidden();
    // The guard on the street triggers the man-down from their terminal.
    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/man-down')->assertOk();
    $this->postJson(PS_API.'/guard-shifts/'.$shiftId.'/man-down/acknowledge')->assertForbidden();
});
