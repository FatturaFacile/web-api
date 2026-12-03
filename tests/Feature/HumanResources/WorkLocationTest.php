<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\TimeAuditEntry;
use Modules\HumanResources\Models\TimeClockEvent;
use Modules\HumanResources\Models\TimeDailyRecord;
use Modules\HumanResources\Models\TimeRecordingProfile;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2026-11-06 10:00:00');

    $this->tenant = Tenant::create(['name' => 'Rossi SA', 'legal_name' => 'Rossi SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->manager = wlMember($this->tenant, 'admin');
    $this->employee = wlMember($this->tenant, 'member');
});

function wlMember(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.ch', 'password' => bcrypt('secret123'), 'locale' => 'it']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function wlApi(User $user)
{
    Sanctum::actingAs($user);

    return test()->withHeader('X-Tenant-Id', test()->tenant->id);
}

test('an employee clocks in with a work location and a note', function (): void {
    wlApi($this->employee)->postJson('/api/v1/hr/time/events', ['event_type' => 'In', 'work_location' => 'smart_working', 'work_location_note' => 'Home office day'])
        ->assertCreated()->assertJsonPath('data.work_location', 'smart_working')->assertJsonPath('data.work_location_note', 'Home office day');

    $event = TimeClockEvent::query()->firstOrFail();

    expect($event->work_location->value)->toBe('smart_working')
        ->and(TimeAuditEntry::query()->where('entity_type', 'TimeClockEvent')->first()->after_values['work_location'])->toBe('smart_working');
});

test('a clock event without a location stays unspecified and keeps the former audit shape', function (): void {
    wlApi($this->employee)->postJson('/api/v1/hr/time/events', ['event_type' => 'In'])->assertCreated()->assertJsonPath('data.work_location', null);

    expect(TimeAuditEntry::query()->first()->after_values)->not->toHaveKey('work_location');
});

test('an unknown work location is refused', function (): void {
    wlApi($this->employee)->postJson('/api/v1/hr/time/events', ['event_type' => 'In', 'work_location' => 'moon'])->assertUnprocessable()->assertJsonValidationErrors('work_location');
});

test('a manager enters and then corrects the location of an event, which keeps the history', function (): void {
    $created = wlApi($this->manager)->postJson('/api/v1/hr/time/events', [
        'employee_id' => $this->employee->id, 'event_type' => 'In', 'occurred_at' => '2026-11-05 08:00:00', 'reason' => 'Forgot to clock', 'work_location' => 'office',
    ])->assertCreated()->assertJsonPath('data.work_location', 'office');

    $corrected = wlApi($this->manager)->patchJson('/api/v1/hr/time/events/'.$created->json('data.id'), ['work_location' => 'client_site', 'work_location_note' => 'Customer Bianchi', 'reason' => 'It was at the customer'])
        ->assertOk()->assertJsonPath('data.work_location', 'client_site')->assertJsonPath('data.work_location_note', 'Customer Bianchi');

    expect(TimeClockEvent::withTrashed()->count())->toBe(2)
        ->and($corrected->json('data.amended_from_id'))->toBe($created->json('data.id'));

    // A correction that does not mention the location keeps it.
    wlApi($this->manager)->patchJson('/api/v1/hr/time/events/'.$corrected->json('data.id'), ['note' => 'Fixed note', 'reason' => 'Typo'])->assertOk()->assertJsonPath('data.work_location', 'client_site');
});

test('the daily record of a day carries a location', function (): void {
    wlApi($this->employee)->putJson('/api/v1/hr/time/daily-records', ['date' => '2026-11-05', 'worked_minutes' => 480, 'work_location' => 'remote', 'work_location_note' => 'Home'])
        ->assertOk()->assertJsonPath('data.work_location', 'remote');

    // Changing the minutes only keeps the location.
    wlApi($this->employee)->putJson('/api/v1/hr/time/daily-records', ['date' => '2026-11-05', 'worked_minutes' => 470, 'reason' => 'Rounding'])
        ->assertOk()->assertJsonPath('data.work_location', 'remote');
});

test('the report counts the worked days by location and the remote work days', function (): void {
    TimeRecordingProfile::factory()->simplified()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id]);
    TimeDailyRecord::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id, 'work_date' => '2026-11-02', 'worked_minutes' => 450, 'work_location' => 'remote']);
    TimeDailyRecord::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id, 'work_date' => '2026-11-03', 'worked_minutes' => 450, 'work_location' => 'smart_working']);
    TimeDailyRecord::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id, 'work_date' => '2026-11-04', 'worked_minutes' => 450, 'work_location' => 'office']);
    TimeClockEvent::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id, 'occurred_at' => '2026-11-05 08:00:00', 'event_type' => 'In', 'work_location' => 'field']);
    TimeClockEvent::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id, 'occurred_at' => '2026-11-06 08:00:00', 'event_type' => 'In']);

    $days = wlApi($this->employee)->getJson("/api/v1/hr/time/report?employee_id={$this->employee->id}&from=2026-11-02&to=2026-11-08")->assertOk()->json('data.work_location_days');

    expect($days)->toMatchArray(['remote' => 1, 'smart_working' => 1, 'office' => 1, 'field' => 1, 'client_site' => 0, 'unspecified' => 1, 'remote_work_days' => 2, 'total_days' => 5]);
});

test('the legal exports carry the work location', function (): void {
    TimeDailyRecord::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id, 'work_date' => '2026-11-02', 'worked_minutes' => 450, 'work_location' => 'remote']);

    $lul = wlApi($this->manager)->get('/api/v1/hr/time/export?format=lul_csv&jurisdiction=IT&from=2026-11-01&to=2026-11-30&employee_id='.$this->employee->id)->assertOk()->getContent();
    $seco = wlApi($this->manager)->get('/api/v1/hr/time/export?format=seco_csv&jurisdiction=CH&from=2026-11-01&to=2026-11-30&employee_id='.$this->employee->id)->assertOk()->getContent();

    expect($lul)->toContain('LUOGO_LAVORO')->toContain(';remote')
        ->and($seco)->toContain('Arbeitsort')->toContain(';remote');
});

test('a home based clock event never stores the GPS position even with consent', function (): void {
    Employee::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id]);
    TimeRecordingProfile::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id, 'geolocation_enabled' => true, 'privacy_notice_acknowledged_at' => now()]);

    wlApi($this->employee)->postJson('/api/v1/hr/me/clock', ['event_type' => 'In', 'gps_lat' => 46.0, 'gps_lng' => 8.95, 'work_location' => 'remote'])
        ->assertCreated()->assertJsonPath('data.has_gps', false);
    wlApi($this->employee)->postJson('/api/v1/hr/me/clock', ['event_type' => 'Out', 'gps_lat' => 46.0, 'gps_lng' => 8.95, 'work_location' => 'client_site'])
        ->assertCreated()->assertJsonPath('data.has_gps', true);
});

test('without consent the GPS position is dropped for any location', function (): void {
    Employee::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->employee->id]);

    wlApi($this->employee)->postJson('/api/v1/hr/me/clock', ['event_type' => 'In', 'gps_lat' => 46.0, 'gps_lng' => 8.95, 'work_location' => 'office'])
        ->assertCreated()->assertJsonPath('data.has_gps', false);
});
