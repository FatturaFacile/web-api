<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Hse\Domain\Enums\CertificateStatus;
use Modules\Hse\Domain\Enums\CertificateType;
use Modules\Hse\Infrastructure\Models\EmployeeSafetyCertificate;
use Modules\HumanResources\Contracts\ExpiryComplianceSourceInterface;
use Modules\HumanResources\Models\Department;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmploymentContract;
use Modules\HumanResources\Models\LeaveRequest;
use Modules\HumanResources\Models\LeaveType;
use Modules\Payroll\Models\PayrollEmployeeProfile;

uses(RefreshDatabase::class);

const HCMD_URL = '/api/v1/hr/hcm-dashboard';

function hcmdMember(Tenant $tenant, string $role = 'admin'): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.ch', 'password' => bcrypt(Str::random(24)), 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function hcmdApi(User $user, Tenant $tenant): mixed
{
    Sanctum::actingAs($user);

    return test()->withHeader('X-Tenant-Id', $tenant->id);
}

/**
 * @param  array<string, mixed>  $values
 */
function hcmdEmployee(array $values): Employee
{
    return Employee::factory()->create([
        'tenant_id' => test()->tenant->id,
        'position_id' => null,
        'job_grade_id' => null,
        'equipment_assigned' => [],
        ...$values,
    ]);
}

/**
 * A pending request of the Human Resources leave desk, submitted on a given day.
 */
function hcmdDeskRequest(Employee $employee, string $from, string $to, string $submittedOn): LeaveRequest
{
    $type = LeaveType::factory()->create(['tenant_id' => test()->tenant->id, 'category' => 'vacation']);
    $request = LeaveRequest::factory()->create(['tenant_id' => test()->tenant->id, 'employee_id' => $employee->id, 'leave_type_id' => $type->id, 'start_date' => $from, 'end_date' => $to, 'status' => 'pending_approval']);
    DB::table('hr_leave_requests')->where('id', $request->id)->update(['created_at' => $submittedOn.' 09:00:00']);

    return $request;
}

/**
 * A pending request of the Leave Management module (Mod 074).
 */
function hcmdManagedRequest(Employee $employee, string $from, string $to, string $submittedOn, ?string $mirrors = null): string
{
    $id = (string) Str::uuid7();
    DB::table('lm_leave_requests')->insert([
        'id' => $id,
        'tenant_id' => test()->tenant->id,
        'employee_id' => $employee->id,
        'hr_leave_request_id' => $mirrors,
        'request_number' => 'LM-'.Str::upper(Str::random(8)),
        'leave_type' => 'vacation',
        'start_date' => $from,
        'end_date' => $to,
        'status' => 'pending_approval',
        'requested_days' => 2,
        'created_at' => $submittedOn.' 10:00:00',
        'updated_at' => $submittedOn.' 10:00:00',
    ]);

    return $id;
}

beforeEach(function (): void {
    $this->travelTo('2026-11-06 10:00:00');
    $this->tenant = Tenant::create(['name' => 'Capitale SA', 'legal_name' => 'Capitale SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->other = Tenant::create(['name' => 'Altra SA', 'legal_name' => 'Altra SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->admin = hcmdMember($this->tenant);
    $this->sales = Department::factory()->create(['tenant_id' => $this->tenant->id, 'name' => 'Sales']);
    $this->ops = Department::factory()->create(['tenant_id' => $this->tenant->id, 'name' => 'Operations']);

    $this->veteran = hcmdEmployee(['department_id' => $this->sales->id, 'hire_date' => '2020-01-15', 'probation_end_date' => '2020-04-15', 'confirmation_date' => '2020-04-15']);
    $this->partTime = hcmdEmployee(['department_id' => $this->sales->id, 'employment_type' => 'part_time', 'hire_date' => '2023-03-01', 'probation_end_date' => '2023-06-01', 'confirmation_date' => '2023-06-01']);
    $this->newcomer = hcmdEmployee(['department_id' => $this->sales->id, 'employment_status' => 'probation', 'hire_date' => '2026-02-01', 'probation_end_date' => '2026-11-20', 'confirmation_date' => null]);
    $this->onLeave = hcmdEmployee(['department_id' => $this->ops->id, 'employment_status' => 'on_leave', 'hire_date' => '2022-01-01', 'probation_end_date' => '2022-04-01', 'confirmation_date' => '2022-04-01']);
    $this->leaver = hcmdEmployee(['department_id' => $this->ops->id, 'employment_status' => 'terminated', 'hire_date' => '2021-05-01', 'termination_date' => '2026-06-30']);
    hcmdEmployee(['department_id' => $this->ops->id, 'employment_status' => 'candidate', 'hire_date' => '2026-12-01', 'probation_end_date' => null, 'confirmation_date' => null]);
});

test('the headcount counts the employed people by status, type and department', function (): void {
    $response = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL)->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonStructure(['success', 'message', 'data' => [
            'as_of', 'window_days',
            'headcount' => ['total', 'active', 'probation', 'on_leave', 'suspended', 'terminated_last_12m', 'by_employment_type', 'by_department'],
            'expiring' => ['contracts' => ['count', 'items'], 'probations' => ['count', 'items'], 'work_permits' => ['count', 'items'], 'safety_certificates' => ['count', 'items'], 'ppe_replacements' => ['count', 'items'], 'medical_visits' => ['count', 'items']],
            'pending_leave_approvals' => ['count', 'oldest_days', 'items'],
            'payroll_readiness' => ['year', 'month', 'closing_status', 'blocking_anomalies', 'warning_anomalies', 'ready'],
        ], 'meta']);
    $data = $response->json('data');
    $headcount = $data['headcount'];

    expect($data['as_of'])->toBe('2026-11-06')
        ->and($data['window_days'])->toBe(60)
        ->and($headcount['total'])->toBe(4)
        ->and($headcount['active'])->toBe(2)
        ->and($headcount['probation'])->toBe(1)
        ->and($headcount['on_leave'])->toBe(1)
        ->and($headcount['suspended'])->toBe(0)
        ->and($headcount['terminated_last_12m'])->toBe(1)
        ->and(collect($headcount['by_employment_type'])->firstWhere('employment_type', 'full_time')['headcount'])->toBe(3)
        ->and(collect($headcount['by_employment_type'])->firstWhere('employment_type', 'part_time')['headcount'])->toBe(1)
        ->and($headcount['by_department'][0])->toMatchArray(['department_id' => $this->sales->id, 'department_name' => 'Sales', 'headcount' => 3]);
});

test('contracts and probations ending inside the window are listed with their days left', function (): void {
    EmploymentContract::factory()->create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->veteran->id, 'contract_type' => 'fixed_term', 'is_active' => true, 'end_date' => '2026-11-30']);
    EmploymentContract::factory()->create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->partTime->id, 'contract_type' => 'fixed_term', 'is_active' => true, 'end_date' => '2027-03-01']);

    $expiring = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL)->assertOk()->json('data.expiring');

    expect($expiring['contracts']['count'])->toBe(1)
        ->and($expiring['contracts']['items'][0])->toMatchArray(['employee_id' => $this->veteran->id, 'end_date' => '2026-11-30', 'days_remaining' => 24])
        ->and($expiring['probations']['count'])->toBe(1)
        ->and($expiring['probations']['items'][0])->toMatchArray(['employee_id' => $this->newcomer->id, 'probation_end_date' => '2026-11-20', 'days_remaining' => 14]);

    $short = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL.'?days=10')->assertOk();
    expect($short->json('data.window_days'))->toBe(10)
        ->and($short->json('data.expiring.contracts.count'))->toBe(0)
        ->and($short->json('data.expiring.probations.count'))->toBe(0);
});

test('work permits and safety certificates come from the Payroll and Health and Safety modules', function (): void {
    PayrollEmployeeProfile::factory()->create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->newcomer->id, 'swiss_permit_type' => 'B', 'swiss_permit_valid_until' => '2026-12-01']);
    EmployeeSafetyCertificate::query()->create([
        'tenant_id' => $this->tenant->id,
        'employee_id' => $this->veteran->id,
        'certificate_type' => CertificateType::FirstAid,
        'issued_at' => '2021-11-20',
        'expires_at' => '2026-11-20',
        'status' => CertificateStatus::ExpiringSoon,
    ]);

    $expiring = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL)->assertOk()->json('data.expiring');

    expect($expiring['work_permits']['count'])->toBe(1)
        ->and($expiring['work_permits']['items'][0])->toMatchArray(['employee_id' => $this->newcomer->id, 'permit_type' => 'B', 'valid_until' => '2026-12-01', 'days_left' => 25, 'status' => 'expiring'])
        ->and($expiring['safety_certificates']['count'])->toBe(1)
        ->and($expiring['safety_certificates']['items'][0])->toMatchArray(['employee_id' => $this->veteran->id, 'subject_type' => 'certificate', 'label' => 'first_aid_primo_soccorso', 'due_date' => '2026-11-20', 'days_left' => 14])
        ->and($expiring['safety_certificates']['items'][0]['employee_name'])->toBe($this->veteran->full_name);

    $short = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL.'?days=10')->assertOk();
    expect($short->json('data.expiring.work_permits.count'))->toBe(0)->and($short->json('data.expiring.safety_certificates.count'))->toBe(0);
});

test('PPE replacements and medical visits are read through the expiry source contract', function (): void {
    $this->app->instance(ExpiryComplianceSourceInterface::class, new class($this->veteran->id) implements ExpiryComplianceSourceInterface
    {
        public function __construct(private readonly string $employeeId) {}

        public function expiring(CarbonImmutable $today, int $withinDays): array
        {
            $item = fn (string $type): array => ['subject_type' => $type, 'subject_id' => 'x', 'employee_id' => $this->employeeId, 'employee_name' => null, 'label' => $type, 'due_date' => '2026-11-10', 'days_left' => 4];

            return ['work_permits' => [], 'safety_certificates' => [], 'ppe_replacements' => [$item('ppe')], 'medical_visits' => [$item('medical_visit'), $item('medical_visit')]];
        }
    });

    $expiring = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL)->assertOk()->json('data.expiring');

    expect($expiring['ppe_replacements']['count'])->toBe(1)
        ->and($expiring['medical_visits']['count'])->toBe(2)
        ->and($expiring['work_permits']['count'])->toBe(0);
});

test('pending leave approvals merge both leave modules without counting a mirrored request twice', function (): void {
    $mirrored = hcmdDeskRequest($this->veteran, '2026-11-20', '2026-11-21', '2026-11-01');
    $managed = hcmdManagedRequest($this->veteran, '2026-11-20', '2026-11-21', '2026-11-01', $mirrored->id);
    $desk = hcmdDeskRequest($this->partTime, '2026-12-01', '2026-12-02', '2026-11-04');
    $second = hcmdManagedRequest($this->newcomer, '2026-11-25', '2026-11-26', '2026-11-05');

    $pending = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL)->assertOk()->json('data.pending_leave_approvals');

    expect($pending['count'])->toBe(3)
        ->and($pending['oldest_days'])->toBe(5)
        ->and(array_column($pending['items'], 'request_id'))->toBe([$managed, $desk->id, $second])
        ->and($pending['items'][0])->toMatchArray(['source' => 'leave_management', 'employee_id' => $this->veteran->id, 'days_waiting' => 5, 'start_date' => '2026-11-20', 'end_date' => '2026-11-21'])
        ->and($pending['items'][1]['source'])->toBe('human_resources')
        ->and($pending['items'][1]['leave_type'])->not->toBeNull();
});

test('the pending leave list is capped at ten items but counts every request', function (): void {
    for ($index = 0; $index < 12; $index++) {
        hcmdDeskRequest($this->veteran, '2026-12-01', '2026-12-02', '2026-11-03');
    }

    $pending = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL)->assertOk()->json('data.pending_leave_approvals');

    expect($pending['count'])->toBe(12)->and($pending['items'])->toHaveCount(10);
});

test('the payroll readiness is the previous month by default and a blocking anomaly makes it not ready', function (): void {
    $readiness = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL)->assertOk()->json('data.payroll_readiness');

    expect($readiness['year'])->toBe(2026)
        ->and($readiness['month'])->toBe(10)
        ->and($readiness['closing_status'])->toBe('open')
        ->and($readiness['blocking_anomalies'])->toBe(0)
        ->and($readiness['warning_anomalies'])->toBe(4)
        ->and($readiness['ready'])->toBeTrue();

    hcmdManagedRequest($this->veteran, '2026-11-20', '2026-11-21', '2026-11-01');
    $november = hcmdApi($this->admin, $this->tenant)->getJson(HCMD_URL.'?year=2026&month=11')->assertOk()->json('data.payroll_readiness');

    expect($november['month'])->toBe(11)
        ->and($november['blocking_anomalies'])->toBe(1)
        ->and($november['ready'])->toBeFalse();
});

test('the dashboard of a company never shows another company', function (): void {
    hcmdDeskRequest($this->veteran, '2026-11-20', '2026-11-21', '2026-11-01');
    EmploymentContract::factory()->create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->veteran->id, 'contract_type' => 'fixed_term', 'is_active' => true, 'end_date' => '2026-11-30']);

    $data = hcmdApi(hcmdMember($this->other), $this->other)->getJson(HCMD_URL)->assertOk()->json('data');

    expect($data['headcount']['total'])->toBe(0)
        ->and($data['headcount']['by_department'])->toBe([])
        ->and($data['expiring']['contracts']['count'])->toBe(0)
        ->and($data['expiring']['probations']['count'])->toBe(0)
        ->and($data['pending_leave_approvals'])->toBe(['count' => 0, 'oldest_days' => 0, 'items' => []])
        ->and($data['payroll_readiness']['warning_anomalies'])->toBe(0);
});

test('the window and the month are validated', function (): void {
    $api = fn () => hcmdApi($this->admin, $this->tenant);

    $api()->getJson(HCMD_URL.'?days=0')->assertUnprocessable()->assertJsonValidationErrors('days');
    $api()->getJson(HCMD_URL.'?days=366')->assertUnprocessable()->assertJsonValidationErrors('days');
    $api()->getJson(HCMD_URL.'?days=abc')->assertUnprocessable()->assertJsonValidationErrors('days');
    $api()->getJson(HCMD_URL.'?year=2026')->assertUnprocessable()->assertJsonValidationErrors('month');
    $api()->getJson(HCMD_URL.'?year=2026&month=13')->assertUnprocessable()->assertJsonValidationErrors('month');
});

test('only the HR roles and signed-in callers reach the dashboard', function (): void {
    hcmdApi(hcmdMember($this->tenant, 'member'), $this->tenant)->getJson(HCMD_URL)->assertForbidden();
    hcmdApi(hcmdMember($this->tenant, 'hr'), $this->tenant)->getJson(HCMD_URL)->assertOk();
});

test('an anonymous caller is refused the dashboard', function (): void {
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson(HCMD_URL)->assertUnauthorized();
});
