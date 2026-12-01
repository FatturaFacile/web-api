<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

it('approves a missing clock out: the manual punch is written and the day and the time bank follow', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['weekly_contractual_minutes' => 2400]);
    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-18 08:00', 'clock_in')->assertCreated();
    expect(atSheet($employee, '2027-01-18')->delta_flextime_minutes)->toBe(-480);

    $this->travelTo(atLocal('2027-01-19 09:00'));
    $filed = $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_out', '17:00'))->assertCreated()
        ->assertJsonPath('data.status', 'pending')
        ->assertJsonPath('data.requested_timestamp', '2027-01-18T16:00:00+00:00')
        ->assertJsonPath('data.reason_code', 'forgot_to_clock');
    $id = (string) $filed->json('data.id');

    // Nothing is written to the log until the personnel office decides.
    expect(AttendanceClockEvent::query()->where('employee_id', $employee)->count())->toBe(1);

    atActAs($this, $tenant, $manager);
    $approved = $this->postJson(AT_API."/corrections/{$id}/approve")->assertOk()->assertJsonPath('data.status', 'approved')->assertJsonPath('data.reviewed_by_user_id', $manager->id);
    $event = AttendanceClockEvent::query()->findOrFail($approved->json('data.resulting_event_id'));

    expect($event->is_manual_correction)->toBeTrue()
        ->and($event->channel->value)->toBe('correction')
        ->and($event->event_type->value)->toBe('clock_out')
        ->and($event->anomaly_reason)->toBe('forgot_to_clock')
        ->and($event->correction_request_id)->toBe($id)
        ->and($event->recorded_by_user_id)->toBe((string) $manager->id)
        ->and($event->work_date->format('Y-m-d'))->toBe('2027-01-18');

    $monday = atSheet($employee, '2027-01-18');
    expect($monday->actual_worked_minutes)->toBe(540)
        ->and($monday->delta_flextime_minutes)->toBe(60)
        ->and($monday->anomalyCodes())->toBe(['CH_ARG_ART15_BREAK_SHORTFALL']);

    atActAs($this, $tenant, $user);
    $bank = $this->getJson(AT_API.'/time-bank/me')->assertOk();
    expect($bank->json('data.ledger.gleitzeit_balance_minutes'))->toBe(60)
        ->and(collect($bank->json('data.transactions'))->pluck('type')->sort()->values()->all())->toBe(['adjustment', 'daily_delta'])
        ->and(array_sum(array_column($bank->json('data.transactions'), 'minutes')))->toBe(60);
});

it('rebuilds the overtime of the following days when a missing day is entered late', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['weekly_contractual_minutes' => 2400]);
    atActAs($this, $tenant, $user);

    foreach (['2027-01-19', '2027-01-20', '2027-01-21'] as $day) {
        atWorkDay($this, $day, '07:00', '19:00');
    }

    expect(atSheet($employee, '2027-01-21')->swiss_ueberstunden_minutes)->toBe(0);

    $this->travelTo(atLocal('2027-01-22 09:00'));
    $in = (string) $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_in', '07:00'))->assertCreated()->json('data.id');
    $out = (string) $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_out', '19:00'))->assertCreated()->json('data.id');

    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API."/corrections/{$in}/approve")->assertOk();
    $this->postJson(AT_API."/corrections/{$out}/approve")->assertOk();

    // Monday 720 + 3 x 660 = 2700 minutes: the 300 above the contract of 2400 fall on Thursday, which used to have none.
    expect(atSheet($employee, '2027-01-18')->actual_worked_minutes)->toBe(720)
        ->and(atSheet($employee, '2027-01-21')->swiss_ueberstunden_minutes)->toBe(300)
        ->and(atSheet($employee, '2027-01-20')->swiss_ueberstunden_minutes)->toBe(0);

    atActAs($this, $tenant, $user);
    expect($this->getJson(AT_API.'/time-bank/me')->assertOk()->json('data.ledger.gleitzeit_balance_minutes'))->toBe(780);
});

it('requires a reason to reject, keeps the log untouched and decides a request only once', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-01-19 09:00'));
    $id = (string) $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_in', '08:00', ['reason_code' => 'badge_malfunction']))->assertCreated()->json('data.id');

    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API."/corrections/{$id}/reject")->assertStatus(422)->assertJsonValidationErrors('rejection_reason');
    $this->postJson(AT_API."/corrections/{$id}/reject", ['rejection_reason' => 'The badge reader logged nothing that day.'])->assertOk()
        ->assertJsonPath('data.status', 'rejected')->assertJsonPath('data.rejection_reason', 'The badge reader logged nothing that day.');

    expect(AttendanceClockEvent::query()->where('employee_id', $employee)->count())->toBe(0);

    $this->postJson(AT_API."/corrections/{$id}/approve")->assertStatus(409)->assertJsonPath('code', 'correction_already_reviewed');
    $this->postJson(AT_API.'/corrections/'.fake()->uuid().'/approve')->assertStatus(404);
});

it('does not let the personnel office decide a request about its own time', function (): void {
    $tenant = atTenant('CH');
    $hrUser = atUser($tenant, 'hr');
    $hrEmployee = atEmployee($tenant, 'Hanna Huber', $hrUser);
    $owner = atUser($tenant, 'owner');

    atActAs($this, $tenant, $hrUser);
    $this->travelTo(atLocal('2027-01-19 09:00'));
    $id = (string) $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_in', '08:00'))->assertCreated()->json('data.id');

    $this->postJson(AT_API."/corrections/{$id}/approve")->assertForbidden()->assertJsonPath('code', 'self_review_forbidden');

    atActAs($this, $tenant, $owner);
    $this->postJson(AT_API."/corrections/{$id}/approve")->assertOk();
    expect(AttendanceClockEvent::query()->where('employee_id', $hrEmployee)->count())->toBe(1);
});

it('refuses a duplicate pending request, a day that is closed, the future and a time outside the day', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-18 08:00', 'clock_in')->assertCreated();
    atClock($this, '2027-01-18 17:00', 'clock_out')->assertCreated();
    $this->travelTo(atLocal('2027-01-19 09:00'));

    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-19', 'clock_in', '08:00'))->assertCreated();
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-19', 'clock_in', '08:00', ['notes' => 'Again']))->assertStatus(409)->assertJsonPath('code', 'correction_already_pending');
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-20', 'clock_in', '08:00'))->assertStatus(422)->assertJsonPath('code', 'event_in_future');
    $this->postJson(AT_API.'/corrections', ['work_date' => '2027-01-19', 'requested_event_type' => 'clock_in', 'requested_timestamp' => '2027-01-25T08:00', 'requested_work_mode' => 'on_site_office', 'reason_code' => 'other'])
        ->assertStatus(422)->assertJsonPath('code', 'timestamp_outside_day');
    $this->postJson(AT_API.'/corrections', ['work_date' => '2027-01-19', 'requested_event_type' => 'clock_in', 'requested_work_mode' => 'on_site_office', 'reason_code' => 'other'])
        ->assertStatus(422)->assertJsonValidationErrors('requested_timestamp');

    atSheet($employee, '2027-01-18')->forceFill(['status' => 'closed_for_payroll'])->save();
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_in', '08:00'))->assertStatus(409)->assertJsonPath('code', 'period_closed');
});

it('turns an approved simplified daily entry into the day of a simplified employee', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['swiss_seco_regime' => 'simplified_art_73b']);
    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-01-19 09:00'));

    $id = (string) $this->postJson(AT_API.'/corrections', [
        'work_date' => '2027-01-18', 'requested_event_type' => 'simplified_daily_entry', 'requested_duration_minutes' => 480, 'requested_work_mode' => 'remote_smart_working', 'reason_code' => 'forgot_to_clock',
    ])->assertCreated()->assertJsonPath('data.requested_duration_minutes', 480)->json('data.id');

    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API."/corrections/{$id}/approve")->assertOk();

    $monday = atSheet($employee, '2027-01-18');
    expect($monday->actual_worked_minutes)->toBe(480)->and($monday->work_mode?->value)->toBe('remote_smart_working');
});

it('lets the personnel office file a request for an employee and shows each employee only the own requests', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    $colleague = atUser($tenant);
    $colleagueEmployee = atEmployee($tenant, 'Carla Verdi', $colleague);

    atActAs($this, $tenant, $manager);
    $this->travelTo(atLocal('2027-01-19 09:00'));
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_in', '08:00', ['employee_id' => $employee]))->assertCreated()->assertJsonPath('data.employee_id', $employee);

    atActAs($this, $tenant, $colleague);
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_in', '09:00'))->assertCreated()->assertJsonPath('data.employee_id', $colleagueEmployee);
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-18', 'clock_in', '09:00', ['employee_id' => $employee, 'notes' => 'Other']))->assertForbidden();

    expect($this->getJson(AT_API.'/corrections')->assertOk()->json('data'))->toHaveCount(1)
        ->and($this->postJson(AT_API.'/corrections/'.AttendanceCorrectionRequest::query()->firstOrFail()->id.'/approve')->status())->toBe(403);

    atActAs($this, $tenant, $user);
    expect($this->getJson(AT_API.'/corrections')->assertOk()->json('data'))->toHaveCount(1);

    atActAs($this, $tenant, $manager);
    expect($this->getJson(AT_API.'/corrections')->assertOk()->json('data'))->toHaveCount(2)
        ->and($this->getJson(AT_API.'/corrections?employee_id='.$employee.'&status=pending')->assertOk()->json('data'))->toHaveCount(1);
});
