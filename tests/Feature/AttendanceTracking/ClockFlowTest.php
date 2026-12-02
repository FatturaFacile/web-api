<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\EmployeeTimeBankLedger;
use Modules\AttendanceTracking\Models\EmployeeTimeBankTransaction;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

it('records a whole working day and builds the timesheet from the punches', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $user);

    $response = atWorkDay($this, '2027-01-19');

    $response->assertJsonPath('data.timesheet.actual_worked_minutes', 480)
        ->assertJsonPath('data.timesheet.break_minutes', 60)
        ->assertJsonPath('data.timesheet.scheduled_minutes', 504)
        ->assertJsonPath('data.timesheet.delta_flextime_minutes', -24)
        ->assertJsonPath('data.timesheet.compliance_status', 'compliant')
        ->assertJsonPath('data.timesheet.status', 'open')
        ->assertJsonPath('data.timesheet.work_mode', 'on_site_office');

    $sheet = atSheet($employee, '2027-01-19');
    expect($sheet->first_clock_in_at?->format('H:i'))->toBe('07:00')
        ->and($sheet->last_clock_out_at?->format('H:i'))->toBe('16:00')
        ->and($sheet->swiss_ueberstunden_minutes)->toBe(0)
        ->and($sheet->meal_voucher_eligible)->toBeFalse();

    $bank = $this->getJson(AT_API.'/time-bank/me')->assertOk();
    expect($bank->json('data.ledger.gleitzeit_balance_minutes'))->toBe(-24)
        ->and(array_sum(array_column($bank->json('data.transactions'), 'minutes')))->toBe(-24)
        ->and(collect($bank->json('data.transactions'))->pluck('type')->unique()->sort()->values()->all())->toBe(['adjustment', 'daily_delta']);
});

it('reports the shift state, the allowed actions and the live minutes of the widget', function (): void {
    ['tenant' => $tenant, 'user' => $user] = atCompany('CH');
    atActAs($this, $tenant, $user);

    $this->travelTo(atLocal('2027-01-19 07:00'));
    $this->getJson(AT_API.'/status')->assertOk()->assertJsonPath('data.state', 'clocked_out')->assertJsonPath('data.allowed_actions', ['clock_in']);

    atClock($this, '2027-01-19 08:00', 'clock_in')->assertCreated();
    $this->travelTo(atLocal('2027-01-19 14:00'));
    $working = $this->getJson(AT_API.'/status')->assertOk();
    expect($working->json('data.state'))->toBe('working')
        ->and($working->json('data.allowed_actions'))->toBe(['break_start', 'clock_out'])
        ->and($working->json('data.live_worked_minutes'))->toBe(360)
        ->and($working->json('data.required_break_minutes'))->toBe(15)
        ->and($working->json('data.remaining_break_minutes'))->toBe(15)
        ->and($working->json('data.work_mode'))->toBe('on_site_office')
        ->and($working->json('data.timezone'))->toBe('Europe/Zurich');

    atClock($this, '2027-01-19 11:00', 'break_start')->assertCreated();
    $this->getJson(AT_API.'/status')->assertOk()->assertJsonPath('data.state', 'on_break')->assertJsonPath('data.allowed_actions', ['break_end', 'clock_out'])
        ->assertJsonPath('data.closed_worked_minutes', 180);
});

it('rejects a punch that does not fit the shift with a stable error code', function (): void {
    ['tenant' => $tenant, 'user' => $user] = atCompany('CH');
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-19 17:00', 'clock_out')->assertStatus(422)->assertJsonPath('code', 'no_open_shift');
    atClock($this, '2027-01-19 08:00', 'break_start')->assertStatus(422)->assertJsonPath('code', 'no_open_shift');

    atClock($this, '2027-01-19 08:00', 'clock_in')->assertCreated();
    atClock($this, '2027-01-19 09:00', 'clock_in')->assertStatus(422)->assertJsonPath('code', 'already_clocked_in');
    atClock($this, '2027-01-19 09:00', 'break_end')->assertStatus(422)->assertJsonPath('code', 'no_open_shift');
    atClock($this, '2027-01-19 07:00', 'clock_in')->assertStatus(422)->assertJsonPath('code', 'event_out_of_order');
});

it('answers a repeated tap with the first punch instead of a second one', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $user);

    $first = atClock($this, '2027-01-19 08:00', 'clock_in')->assertCreated();
    $second = atClock($this, '2027-01-19 08:00', 'clock_in')->assertOk()->assertJsonPath('data.duplicate', true);

    expect($second->json('data.event.id'))->toBe($first->json('data.event.id'))
        ->and(AttendanceClockEvent::query()->where('employee_id', $employee)->count())->toBe(1);
});

it('lets an employee clock in after a forgotten clock out and flags the open day for the personnel office', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-18 08:00', 'clock_in')->assertCreated();
    atClock($this, '2027-01-19 08:00', 'clock_in')->assertCreated();

    $monday = atSheet($employee, '2027-01-18');
    expect($monday->status->value)->toBe('anomaly_pending')->and($monday->anomalyCodes())->toBe(['MISSING_CLOCK_OUT'])->and($monday->compliance_status->value)->toBe('warning');
});

it('reads the position only at the punch and never keeps it for remote work', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atSite($tenant);
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-19 08:00', 'clock_in', 'remote_smart_working', ['latitude' => 47.3769, 'longitude' => 8.5417, 'accuracy_meters' => 12, 'wifi_ssid' => 'Corp-WiFi'])
        ->assertCreated()
        ->assertJsonPath('data.event.geo_latitude', null)
        ->assertJsonPath('data.event.geo_longitude', null)
        ->assertJsonPath('data.event.is_within_geofence', null)
        ->assertJsonPath('data.event.virtual_geofence_site_id', null)
        ->assertJsonPath('data.event.wifi_ssid_matched', false);

    expect(AttendanceClockEvent::query()->where('employee_id', $employee)->whereNotNull('geo_latitude')->count())->toBe(0);
});

it('verifies the geofence of an on-site punch by the position and by the Wi-Fi network', function (): void {
    ['tenant' => $tenant, 'user' => $user] = atCompany('CH');
    $site = atSite($tenant);
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-19 08:00', 'clock_in', 'on_site_office', ['latitude' => 47.37695, 'longitude' => 8.5417, 'accuracy_meters' => 8])
        ->assertCreated()
        ->assertJsonPath('data.event.is_within_geofence', true)
        ->assertJsonPath('data.event.virtual_geofence_site_id', $site->id)
        ->assertJsonPath('data.event.geo_accuracy_meters', 8);

    atClock($this, '2027-01-19 12:00', 'break_start', 'on_site_office', ['latitude' => 47.40, 'longitude' => 8.60, 'wifi_ssid' => 'corp-wifi'])
        ->assertCreated()
        ->assertJsonPath('data.event.is_within_geofence', false)
        ->assertJsonPath('data.event.wifi_ssid_matched', true);
});

it('flags a punch outside the geofence when the profile requires the office', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['geofencing_required_onsite' => true]);
    atSite($tenant);
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-19 08:00', 'clock_in', 'on_site_office', ['latitude' => 47.5, 'longitude' => 8.8])->assertCreated();
    atClock($this, '2027-01-19 17:00', 'clock_out', 'on_site_office', ['latitude' => 47.5, 'longitude' => 8.8])->assertCreated();

    $sheet = atSheet($employee, '2027-01-19');
    expect($sheet->anomalyCodes())->toContain('OUTSIDE_GEOFENCE')->and($sheet->status->value)->toBe('anomaly_pending');
});

it('does not require a geofence for a punch without a position when the profile does not ask for it', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['geofencing_required_onsite' => false]);
    atSite($tenant);
    atActAs($this, $tenant, $user);

    atWorkDay($this, '2027-01-19');

    expect(atSheet($employee, '2027-01-19')->anomalyCodes())->not->toContain('OUTSIDE_GEOFENCE');
});

it('refuses remote work to an employee who may not work remotely', function (): void {
    ['tenant' => $tenant, 'user' => $user] = atCompany('CH', true, ['allow_remote_smart_working' => false]);
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-19 08:00', 'clock_in', 'remote_smart_working')->assertStatus(422)->assertJsonPath('code', 'remote_not_allowed');
});

it('keeps punches away from a simplified employee and the daily entry away from a fully recorded one', function (): void {
    ['tenant' => $tenant, 'user' => $user] = atCompany('CH', true, ['swiss_seco_regime' => 'simplified_art_73b']);
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-19 08:00', 'clock_in')->assertStatus(422)->assertJsonPath('code', 'punches_not_allowed');
    $this->getJson(AT_API.'/status')->assertOk()->assertJsonPath('data.simplified_entry', true)->assertJsonPath('data.allowed_actions', ['simplified_daily_entry']);

    ['tenant' => $other, 'user' => $otherUser] = atCompany('CH', true);
    atActAs($this, $other, $otherUser);
    $this->travelTo(atLocal('2027-01-19 18:00'));
    $this->postJson(AT_API.'/simplified-daily', ['work_date' => '2027-01-19', 'duration_minutes' => 480, 'work_mode' => 'on_site_office'])
        ->assertStatus(422)->assertJsonPath('code', 'daily_entry_not_allowed');
});

it('records the daily duration of the simplified regime and judges the weekly cap without the breaks', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['swiss_seco_regime' => 'simplified_art_73b']);
    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-01-22 18:00'));

    foreach (['2027-01-18', '2027-01-19', '2027-01-20', '2027-01-21'] as $day) {
        $this->postJson(AT_API.'/simplified-daily', ['work_date' => $day, 'duration_minutes' => 600, 'work_mode' => 'on_site_office'])->assertCreated();
    }

    $response = $this->postJson(AT_API.'/simplified-daily', ['work_date' => '2027-01-22', 'duration_minutes' => 600, 'work_mode' => 'remote_smart_working'])->assertCreated();
    $friday = atSheet($employee, '2027-01-22');

    // 3000 minutes in the week: 180 up to the cap of 2700 are Ueberstunden, 300 above it are Ueberzeit; breaks and rest are never judged.
    expect($response->json('data.timesheet.actual_worked_minutes'))->toBe(600)
        ->and($friday->swiss_ueberstunden_minutes)->toBe(180)
        ->and($friday->swiss_ueberzeit_minutes)->toBe(300)
        ->and($friday->anomalyCodes())->toBe(['CH_ARG_WEEKLY_MAX_EXCEEDED'])
        ->and($friday->first_clock_in_at)->toBeNull()
        ->and($friday->work_mode?->value)->toBe('remote_smart_working');

    // Entering the same day again with another duration replaces the figure without touching the log: the last entry counts.
    $this->postJson(AT_API.'/simplified-daily', ['work_date' => '2027-01-22', 'duration_minutes' => 540, 'work_mode' => 'remote_smart_working'])->assertCreated();
    expect(atSheet($employee, '2027-01-22')->actual_worked_minutes)->toBe(540)
        ->and(AttendanceClockEvent::query()->where('employee_id', $employee)->where('work_date', '2027-01-22')->count())->toBe(2);
});

it('keeps no hours for the waiver of art. 73a but counts the days of work, the Sunday work and the remote days', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['swiss_seco_regime' => 'waiver_art_73a', 'individual_waiver_signed' => true, 'annual_gross_salary_chf' => 150000]);
    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-01-25 18:00'));

    $this->postJson(AT_API.'/simplified-daily', ['work_date' => '2027-01-24', 'duration_minutes' => 300, 'work_mode' => 'remote_smart_working'])->assertCreated();
    $this->postJson(AT_API.'/simplified-daily', ['work_date' => '2027-01-19', 'duration_minutes' => 900, 'work_mode' => 'on_site_office'])->assertCreated();

    $sunday = atSheet($employee, '2027-01-24');
    $tuesday = atSheet($employee, '2027-01-19');

    expect($sunday->sunday_holiday_minutes)->toBe(300)
        ->and($sunday->scheduled_minutes)->toBe(0)
        ->and($sunday->delta_flextime_minutes)->toBe(0)
        ->and($tuesday->anomalyCodes())->toBe([])
        ->and($tuesday->swiss_ueberstunden_minutes)->toBe(0)
        ->and($tuesday->swiss_ueberzeit_minutes)->toBe(0)
        ->and(EmployeeTimeBankLedger::query()->where('employee_id', $employee)->firstOrFail()->telework_days_ytd)->toBe(1);
});

it('refuses a duration outside the day and a day in the future', function (): void {
    ['tenant' => $tenant, 'user' => $user] = atCompany('CH', true, ['swiss_seco_regime' => 'simplified_art_73b']);
    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-01-19 18:00'));

    $this->postJson(AT_API.'/simplified-daily', ['work_date' => '2027-01-19', 'duration_minutes' => 1500, 'work_mode' => 'on_site_office'])->assertStatus(422)->assertJsonValidationErrors('duration_minutes');
    $this->postJson(AT_API.'/simplified-daily', ['work_date' => '2027-01-20', 'duration_minutes' => 480, 'work_mode' => 'on_site_office'])->assertStatus(422)->assertJsonPath('code', 'event_in_future');
});

it('refuses a punch in the future and validates the body of a punch', function (): void {
    ['tenant' => $tenant, 'user' => $user] = atCompany('CH');
    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-01-19 08:00'));

    $this->postJson(AT_API.'/clock', ['event_type' => 'simplified_daily_entry', 'work_mode' => 'on_site_office'])->assertStatus(422)->assertJsonValidationErrors('event_type');
    $this->postJson(AT_API.'/clock', ['event_type' => 'clock_in', 'work_mode' => 'teleporting'])->assertStatus(422)->assertJsonValidationErrors('work_mode');
    $this->postJson(AT_API.'/clock', ['event_type' => 'clock_in', 'work_mode' => 'on_site_office', 'latitude' => 47.0])->assertStatus(422)->assertJsonValidationErrors('longitude');
    $this->postJson(AT_API.'/clock', ['event_type' => 'clock_in', 'work_mode' => 'on_site_office', 'latitude' => 120, 'longitude' => 8])->assertStatus(422)->assertJsonValidationErrors('latitude');
});

it('refuses a user that is not linked to an employee', function (): void {
    $tenant = atTenant('CH');
    $user = atUser($tenant);
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-19 08:00', 'clock_in')->assertStatus(404)->assertJsonPath('code', 'employee_not_linked');
    $this->getJson(AT_API.'/status')->assertStatus(404)->assertJsonPath('code', 'employee_not_linked');
});

it('keeps the log of punches and the time bank postings immutable', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19');

    $event = AttendanceClockEvent::query()->where('employee_id', $employee)->firstOrFail();
    $posting = EmployeeTimeBankTransaction::query()->where('employee_id', $employee)->firstOrFail();

    foreach ([static fn () => $event->update(['work_mode' => 'remote_smart_working']), static fn () => $event->delete(), static fn () => $posting->update(['minutes' => 1]), static fn () => $posting->delete()] as $change) {
        expect($change)->toThrow(AttendanceException::class);
    }
});

it('refuses a punch for a day that is closed for payroll', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-19 08:00', 'clock_in')->assertCreated();
    atClock($this, '2027-01-19 17:00', 'clock_out')->assertCreated();

    atSheet($employee, '2027-01-19')->forceFill(['status' => 'closed_for_payroll'])->save();

    $this->travelTo(atLocal('2027-01-19 18:00'));
    $this->postJson(AT_API.'/clock', ['event_type' => 'clock_in', 'work_mode' => 'on_site_office'])->assertStatus(409)->assertJsonPath('code', 'period_closed');
});
