<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Laravel\Sanctum\Sanctum;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;

const AT_API = '/api/v1/attendance';

/**
 * Builders of the attendance tests (Mod 072). The HR rows (employees) are written directly: the module reads them through its directory. The
 * clock is moved with travelTo to the wall-clock time of the establishment (Europe/Zurich and Europe/Rome are both UTC+1 in winter), the week
 * of Monday 18 January 2027 is the reference week.
 */
function atTenant(string $country = 'CH'): Tenant
{
    return Tenant::create([
        'name' => 'Attendance '.Str::random(5),
        'legal_name' => 'Attendance SA',
        'vat_number' => str_pad((string) random_int(1, 99999999999), 11, '0', STR_PAD_LEFT),
        'fiscal_code' => str_pad((string) random_int(1, 99999999999), 11, '0', STR_PAD_LEFT),
        'country' => $country,
        'default_currency' => $country === 'CH' ? 'CHF' : 'EUR',
    ]);
}

function atUser(Tenant $tenant, string $role = 'member'): User
{
    $user = User::create(['name' => $role, 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode([])]);

    return $user;
}

function atActAs(object $test, Tenant $tenant, User $user): User
{
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', (string) $tenant->id);
    app(TenantContext::class)->setTenant($tenant);

    return $user;
}

function atEmployee(Tenant $tenant, string $name = 'Anna Rossi', ?User $user = null, ?string $departmentId = null): string
{
    $id = (string) Str::uuid();
    [$first, $last] = array_pad(explode(' ', $name, 2), 2, 'Test');
    DB::table('hr_employees')->insert([
        'id' => $id, 'tenant_id' => $tenant->id, 'user_id' => $user?->id, 'employee_number' => 'E'.Str::random(6), 'first_name' => $first, 'last_name' => $last,
        'full_name' => $name, 'work_email' => Str::uuid().'@example.com', 'hire_date' => '2024-01-01', 'department_id' => $departmentId, 'created_at' => now(), 'updated_at' => now(),
    ]);

    return $id;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function atProfile(Tenant $tenant, string $employeeId, array $overrides = []): EmployeeAttendanceProfile
{
    app(TenantContext::class)->setTenant($tenant);

    return EmployeeAttendanceProfile::query()->create(array_merge([
        'employee_id' => $employeeId,
        'jurisdiction' => $tenant->country === 'CH' ? 'CH' : 'IT',
        'weekly_contractual_minutes' => $tenant->country === 'CH' ? 2520 : 2400,
        'swiss_max_weekly_legal_minutes' => 2700,
    ], $overrides));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function atSite(Tenant $tenant, array $overrides = []): VirtualGeofenceSite
{
    app(TenantContext::class)->setTenant($tenant);

    return VirtualGeofenceSite::query()->create(array_merge([
        'name' => 'Head office', 'code' => 'HQ-'.Str::random(4), 'country_code' => 'CH', 'latitude' => 47.3769, 'longitude' => 8.5417, 'radius_meters' => 150,
        'allowed_wifi_ssids' => ['Corp-WiFi'], 'is_active' => true,
    ], $overrides));
}

/**
 * A wall-clock time of the establishment as an instant.
 */
function atLocal(string $local, string $timezone = 'Europe/Zurich'): CarbonImmutable
{
    return CarbonImmutable::parse($local, $timezone)->utc();
}

/**
 * Moves the clock to a wall-clock time and sends a punch of the signed-in employee.
 *
 * @param  array<string, mixed>  $extra
 */
function atClock(object $test, string $local, string $type, string $mode = 'on_site_office', array $extra = []): TestResponse
{
    $test->travelTo(atLocal($local));

    return $test->postJson(AT_API.'/clock', array_merge(['event_type' => $type, 'work_mode' => $mode], $extra));
}

/**
 * A whole working day of punches with the break in the middle: the minutes worked are the span minus the break.
 */
function atWorkDay(object $test, string $date, string $in = '08:00', string $out = '17:00', string $breakFrom = '12:00', string $breakTo = '13:00', string $mode = 'on_site_office'): TestResponse
{
    atClock($test, "{$date} {$in}", 'clock_in', $mode)->assertCreated();

    if ($breakFrom !== '') {
        atClock($test, "{$date} {$breakFrom}", 'break_start', $mode)->assertCreated();
        atClock($test, "{$date} {$breakTo}", 'break_end', $mode)->assertCreated();
    }

    return atClock($test, "{$date} {$out}", 'clock_out', $mode)->assertCreated();
}

/**
 * The body of a correction request: the time is the wall-clock time of the employee, without an offset.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function atCorrection(string $date, string $type, ?string $time, array $overrides = []): array
{
    return array_merge([
        'work_date' => $date, 'requested_event_type' => $type, 'requested_timestamp' => $time === null ? null : $date.'T'.$time, 'requested_work_mode' => 'on_site_office', 'reason_code' => 'forgot_to_clock',
        'notes' => 'The badge was not read.',
    ], $overrides);
}

/**
 * The stored timesheet of an employee and day.
 */
function atSheet(string $employeeId, string $date): DailyAttendanceTimesheet
{
    return DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', $date)->firstOrFail();
}

/**
 * A company with an employee that is a signed-in member and a manager (owner), both ready to act.
 *
 * @return array{tenant: Tenant, manager: User, user: User, employee: string}
 */
function atCompany(string $country = 'CH', bool $profile = false, array $profileOverrides = []): array
{
    $tenant = atTenant($country);
    $manager = atUser($tenant, 'owner');
    $user = atUser($tenant);
    $employee = atEmployee($tenant, 'Anna Rossi', $user);

    if ($profile) {
        atProfile($tenant, $employee, $profileOverrides);
    }

    return ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee];
}
