<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\TimeEntryAuditLog;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

it('shows the personnel office who is working, on a break or out', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-19 08:00', 'clock_in')->assertCreated();

    atActAs($this, $tenant, $manager);
    $presence = $this->getJson(AT_API.'/presence')->assertOk();
    $row = collect($presence->json('data.employees'))->firstWhere('employee_id', $employee);

    expect($row['state'])->toBe('working')
        ->and($row['last_event_type'])->toBe('clock_in')
        ->and($row['since'])->not->toBeNull()
        ->and($presence->json('data.totals.working'))->toBe(1)
        ->and($presence->json('data.totals.out'))->toBe(0);

    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-19 12:00', 'break_start')->assertCreated();
    atActAs($this, $tenant, $manager);
    expect($this->getJson(AT_API.'/presence?state=break')->assertOk()->json('data.employees.0.employee_id'))->toBe($employee)
        ->and($this->getJson(AT_API.'/presence?state=working')->assertOk()->json('data.employees'))->toBe([]);

    $this->getJson(AT_API.'/presence?state=nonsense')->assertStatus(422)->assertJsonValidationErrors('state');
});

it('counts an employee with a shift open for longer than the maximum as out', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-19 08:00', 'clock_in')->assertCreated();

    $this->travelTo(atLocal('2027-01-20 09:00'));
    atActAs($this, $tenant, $manager);

    expect($this->getJson(AT_API.'/presence')->assertOk()->json('data.totals.working'))->toBe(0);
});

it('keeps the presence board and the manual entry away from an employee without the attendance role', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);

    $this->getJson(AT_API.'/presence')->assertForbidden();
    $this->postJson(AT_API.'/manual-entry', ['employee_id' => $employee, 'event_type' => 'clock_in', 'occurred_at' => '2027-01-19T07:00:00Z', 'reason' => 'Forgot to punch'])->assertForbidden();
});

it('enters a manual punch with a mandatory reason, as a rectification with an audit log entry', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atCompany('CH', true);
    $this->travelTo(atLocal('2027-01-20 09:00'));
    atActAs($this, $tenant, $manager);

    $created = $this->postJson(AT_API.'/manual-entry', [
        'employee_id' => $employee, 'event_type' => 'clock_in', 'occurred_at' => '2027-01-19T07:00:00Z', 'reason' => 'Terminal was offline',
    ])->assertCreated()
        ->assertJsonPath('data.event.is_manual_correction', true)
        ->assertJsonPath('data.event.channel', 'correction')
        ->assertJsonPath('data.event.status', 'rectified')
        ->assertJsonPath('data.event.recorded_by_user_id', (string) $manager->id);

    $event = AttendanceClockEvent::query()->findOrFail($created->json('data.event.id'));
    $log = TimeEntryAuditLog::query()->where('time_entry_id', (string) $event->id)->firstOrFail();

    expect($log->action->value)->toBe('rectified')
        ->and($log->reason)->toBe('Terminal was offline')
        ->and($log->performed_by_user_id)->toBe((string) $manager->id);
});

it('refuses a manual punch without a reason or with a short one', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $manager);
    $body = ['employee_id' => $employee, 'event_type' => 'clock_in', 'occurred_at' => '2027-01-19T07:00:00Z'];

    $this->postJson(AT_API.'/manual-entry', $body)->assertStatus(422)->assertJsonValidationErrors('reason');
    $this->postJson(AT_API.'/manual-entry', $body + ['reason' => 'x'])->assertStatus(422)->assertJsonValidationErrors('reason');
    $this->postJson(AT_API.'/manual-entry', $body + ['reason' => 'Forgot', 'event_type' => 'simplified_daily_entry'])->assertStatus(422)->assertJsonValidationErrors('event_type');

    expect(AttendanceClockEvent::query()->count())->toBe(0);
});

it('refuses a manual punch that does not fit the shift', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atCompany('CH', true);
    $this->travelTo(atLocal('2027-01-20 09:00'));
    atActAs($this, $tenant, $manager);

    $this->postJson(AT_API.'/manual-entry', ['employee_id' => $employee, 'event_type' => 'clock_out', 'occurred_at' => '2027-01-19T16:00:00Z', 'reason' => 'No clock in exists'])
        ->assertStatus(422);
    expect(AttendanceClockEvent::query()->count())->toBe(0);
});

it('does not let anybody enter punches about their own time', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    $this->travelTo(atLocal('2027-01-20 09:00'));
    $owner = atUser($tenant, 'owner');
    DB::table('hr_employees')->where('id', $employee)->update(['user_id' => $owner->id]);
    atActAs($this, $tenant, $owner);

    $this->postJson(AT_API.'/manual-entry', ['employee_id' => $employee, 'event_type' => 'clock_in', 'occurred_at' => '2027-01-19T07:00:00Z', 'reason' => 'My own punch'])
        ->assertForbidden();
    expect($user->id)->not->toBe($owner->id);
});

it('reads the position of an Italian employee only after the privacy notice was accepted', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('IT', true);
    $site = atSite($tenant, ['country_code' => 'IT']);
    atActAs($this, $tenant, $user);
    $position = ['latitude' => 47.3769, 'longitude' => 8.5417, 'accuracy_meters' => 8];

    atClock($this, '2027-01-19 08:00', 'clock_in', 'on_site_office', $position)->assertCreated()
        ->assertJsonPath('data.event.geo_latitude', null)
        ->assertJsonPath('data.event.is_within_geofence', null)
        ->assertJsonPath('data.event.virtual_geofence_site_id', null);

    $this->postJson(AT_API.'/gps-consent', ['accepted' => true])->assertOk();

    atClock($this, '2027-01-19 12:00', 'break_start', 'on_site_office', $position)->assertCreated()
        ->assertJsonPath('data.event.is_within_geofence', true)
        ->assertJsonPath('data.event.virtual_geofence_site_id', $site->id)
        ->assertJsonPath('data.event.geo_accuracy_meters', 8);

    expect(AttendanceClockEvent::query()->where('employee_id', $employee)->whereNotNull('geo_latitude')->count())->toBe(1);
});

it('does not ask a Swiss employee for the GPS consent of the Italian statute', function (): void {
    ['tenant' => $tenant, 'user' => $user] = atCompany('CH', true);
    $site = atSite($tenant);
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-19 08:00', 'clock_in', 'on_site_office', ['latitude' => 47.3769, 'longitude' => 8.5417])->assertCreated()
        ->assertJsonPath('data.event.virtual_geofence_site_id', $site->id);
});

it('blocks an Italian strict-block punch while the privacy notice is not accepted', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user] = atCompany('IT', true);
    atSite($tenant, ['country_code' => 'IT']);
    atActAs($this, $tenant, $manager);
    $this->putJson(AT_API.'/settings', ['geofence_enforcement_mode' => 'strict_block'])->assertOk();

    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-19 08:00', 'clock_in', 'on_site_office', ['latitude' => 47.3769, 'longitude' => 8.5417])->assertStatus(422);
    expect(AttendanceClockEvent::query()->count())->toBe(0);

    $this->postJson(AT_API.'/gps-consent', ['accepted' => true])->assertOk();
    atClock($this, '2027-01-19 08:01', 'clock_in', 'on_site_office', ['latitude' => 47.3769, 'longitude' => 8.5417])->assertCreated();
});

it('exports the Swiss audit, the Italian LUL and the SECO report as an Excel workbook', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19');

    atActAs($this, $tenant, $manager);
    $audit = $this->get(AT_API.'/audit-export?jurisdiction=CH&from=2027-01-18&to=2027-01-24&format=xlsx')->assertOk();
    $seco = $this->get(AT_API.'/exports/seco?from=2027-01-18&to=2027-01-24&format=xlsx')->assertOk();
    $lul = $this->get(AT_API.'/exports/lul?month=2027-01&format=xlsx')->assertOk();

    foreach ([$audit, $seco, $lul] as $response) {
        expect($response->headers->get('Content-Type'))->toContain('spreadsheetml.sheet')
            ->and($response->headers->get('Content-Disposition'))->toContain('.xlsx')
            ->and(substr((string) $response->getContent(), 0, 2))->toBe('PK');
    }
});
