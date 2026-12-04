<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Database\Seeders\LeaveManagementSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\HumanResources\Models\Employee;
use Modules\LeaveManagement\Domain\Enums\LeaveTypeCode;
use Modules\LeaveManagement\Models\EmployeeLeaveAccrualLedger;
use Modules\LeaveManagement\Models\LeaveRequest;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = Tenant::create(['name' => 'Chain Org', 'legal_name' => 'Chain Org SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->hr = lcUser($this->tenant, 'hr');
    $this->managerUser = lcUser($this->tenant, 'member');
    $this->staffUser = lcUser($this->tenant, 'member');
    $this->delegate = lcUser($this->tenant, 'member');
    $this->outsider = lcUser($this->tenant, 'member');

    app(LeaveManagementSeeder::class)->seedForTenant((string) $this->tenant->id, 2026);

    $this->managerEmployee = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id, 'user_id' => $this->managerUser->id, 'hire_date' => '2020-01-01', 'nationality' => 'CH']);
    $this->staff = Employee::factory()->active()->create([
        'tenant_id' => $this->tenant->id, 'user_id' => $this->staffUser->id, 'manager_id' => $this->managerEmployee->id,
        'hire_date' => '2020-01-01', 'birth_date' => '1990-01-01', 'fte_ratio' => '1.00', 'nationality' => 'CH',
    ]);

    foreach (range(1, 12) as $month) {
        lcApi($this->hr)->postJson('/api/v1/leave-management/ledgers/calculate-monthly', ['fiscal_year' => 2026, 'month' => $month])->assertOk();
    }

    $this->steps = [['approver_kind' => 'line_manager'], ['approver_kind' => 'role', 'approver_role' => 'hr']];
});

function lcUser(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.ch', 'password' => bcrypt('secret123'), 'locale' => 'it']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid7(), 'role' => $role]);

    return $user;
}

function lcApi(User $user, ?Tenant $tenant = null)
{
    Sanctum::actingAs($user);

    return test()->withHeader('X-Tenant-Id', (string) ($tenant ?? test()->tenant)->id);
}

function lcChain(array $steps, array $overrides = []): void
{
    lcApi(test()->hr)->postJson('/api/v1/leave-management/approval-chains', [
        'name' => 'Vacation chain', 'leave_type' => LeaveTypeCode::AnnualVacation_Ferie_Ferien->value, 'steps' => $steps, ...$overrides,
    ])->assertCreated();
}

function lcSubmit(): string
{
    return (string) lcApi(test()->staffUser)->postJson('/api/v1/leave-management/requests', [
        'employee_id' => (string) test()->staff->id, 'country' => 'CH', 'leave_type' => LeaveTypeCode::AnnualVacation_Ferie_Ferien->value,
        'start_date' => '2026-06-15', 'end_date' => '2026-06-15', 'half_day_or_hourly_duration' => 'morning',
    ])->assertCreated()->json('data.id');
}

function lcLedger(): EmployeeLeaveAccrualLedger
{
    return EmployeeLeaveAccrualLedger::query()->where('employee_id', test()->staff->id)->firstOrFail();
}

function lcDecide(User $user, string $id, string $decision = 'approve', ?string $comment = null, ?Tenant $tenant = null)
{
    return lcApi($user, $tenant)->postJson("/api/v1/leave-management/requests/{$id}/decisions", ['decision' => $decision, 'comment' => $comment]);
}

test('a request goes through two steps and the balance moves only on the final approval', function (): void {
    lcChain($this->steps);
    $id = lcSubmit();

    $steps = lcApi($this->hr)->getJson("/api/v1/leave-management/requests/{$id}/approval-steps")->assertOk();
    expect($steps->json('data'))->toHaveCount(2)->and($steps->json('data.0.approver_user_id'))->toBe($this->managerUser->id)
        ->and($steps->json('data.1.approver_role'))->toBe('hr');
    $pending = (float) lcLedger()->pending_approval_amount;
    expect($pending)->toBeGreaterThan(0.0);

    lcDecide($this->managerUser, $id, 'approve', 'Fine by me')->assertOk()->assertJsonPath('data.status', 'in_approval');
    expect((float) lcLedger()->pending_approval_amount)->toBe($pending)->and((float) lcLedger()->taken_ytd + (float) lcLedger()->planned_approved_future)->toBe(0.0);

    lcDecide($this->hr, $id)->assertOk()->assertJsonPath('data.status', 'approved')->assertJsonPath('data.approval_steps.1.decision', 'approved');
    expect((float) lcLedger()->pending_approval_amount)->toBe(0.0)->and((float) lcLedger()->taken_ytd + (float) lcLedger()->planned_approved_future)->toBe($pending);
});

test('only the approver of the current step can decide, in order, and never the requester', function (): void {
    lcChain($this->steps);
    $id = lcSubmit();

    lcDecide($this->outsider, $id)->assertForbidden();
    lcDecide($this->hr, $id)->assertForbidden();
    lcDecide($this->staffUser, $id)->assertForbidden();
    lcDecide($this->managerUser, $id)->assertOk();
    lcDecide($this->managerUser, $id)->assertForbidden();
});

test('a rejection at the first step rejects the request, skips the rest and releases the balance', function (): void {
    lcChain($this->steps);
    $id = lcSubmit();

    lcDecide($this->managerUser, $id, 'reject')->assertUnprocessable()->assertJsonValidationErrors('comment');
    lcDecide($this->managerUser, $id, 'reject', 'Team is short')->assertOk()->assertJsonPath('data.status', 'rejected');

    expect((float) lcLedger()->pending_approval_amount)->toBe(0.0)
        ->and(LeaveRequest::query()->findOrFail($id)->approvalSteps->pluck('decision')->map->value->all())->toBe(['rejected', 'skipped']);
    lcDecide($this->hr, $id)->assertStatus(409);
});

test('a substitute decides for the approver during the delegation and not after it', function (): void {
    lcChain($this->steps);
    $id = lcSubmit();

    lcApi($this->managerUser)->postJson('/api/v1/leave-management/approval-delegations', ['delegate_user_id' => $this->delegate->id, 'valid_from' => '2020-01-01', 'valid_to' => '2020-01-31'])->assertCreated();
    lcDecide($this->delegate, $id)->assertForbidden();

    $delegation = lcApi($this->managerUser)->postJson('/api/v1/leave-management/approval-delegations', ['delegate_user_id' => $this->delegate->id, 'valid_from' => '2020-01-01', 'valid_to' => '2099-12-31'])->assertCreated();
    lcApi($this->delegate)->getJson('/api/v1/leave-management/approvals/pending')->assertOk()->assertJsonCount(1, 'data');

    lcDecide($this->delegate, $id)->assertOk()->assertJsonPath('data.status', 'in_approval');
    $step = LeaveRequest::query()->findOrFail($id)->approvalSteps->first();
    expect($step->decided_by_user_id)->toBe($this->delegate->id)->and($step->on_behalf_of_user_id)->toBe($this->managerUser->id);

    lcApi($this->managerUser)->deleteJson('/api/v1/leave-management/approval-delegations/'.$delegation->json('data.id'))->assertOk();
});

test('a request without a configured chain keeps the single step flow', function (): void {
    $id = lcSubmit();

    expect(LeaveRequest::query()->findOrFail($id)->approvalSteps)->toHaveCount(0);
    lcApi($this->hr)->postJson("/api/v1/leave-management/requests/{$id}/approve")->assertOk()->assertJsonPath('data.status', 'approved');
});

test('the single approve endpoint decides the current step of a chained request', function (): void {
    lcChain($this->steps);
    $id = lcSubmit();

    lcApi($this->hr)->postJson("/api/v1/leave-management/requests/{$id}/approve")->assertForbidden();
    lcApi($this->hr)->postJson("/api/v1/leave-management/requests/{$id}/reject", ['reason' => 'No'])->assertForbidden();
});

test('a chain needs 1 to 3 valid steps, one active chain per leave type, and HR rights', function (): void {
    $payload = ['name' => 'Chain', 'leave_type' => LeaveTypeCode::AnnualVacation_Ferie_Ferien->value];
    $four = array_fill(0, 4, ['approver_kind' => 'line_manager']);

    lcApi($this->hr)->postJson('/api/v1/leave-management/approval-chains', [...$payload, 'steps' => $four])->assertUnprocessable();
    lcApi($this->hr)->postJson('/api/v1/leave-management/approval-chains', [...$payload, 'steps' => [['approver_kind' => 'role']]])->assertUnprocessable();
    lcApi($this->hr)->postJson('/api/v1/leave-management/approval-chains', [...$payload, 'steps' => [['approver_kind' => 'user', 'approver_user_id' => (string) Str::uuid()]]])->assertUnprocessable();
    lcApi($this->staffUser)->postJson('/api/v1/leave-management/approval-chains', [...$payload, 'steps' => $this->steps])->assertForbidden();

    lcChain([...$this->steps, ['approver_kind' => 'user', 'approver_user_id' => $this->outsider->id]]);
    lcApi($this->hr)->postJson('/api/v1/leave-management/approval-chains', [...$payload, 'steps' => $this->steps])->assertStatus(409);
});

test('a change of the chain does not alter the steps of a request in flight', function (): void {
    lcChain($this->steps);
    $id = lcSubmit();
    $chainId = lcApi($this->hr)->getJson('/api/v1/leave-management/approval-chains')->json('data.0.id');

    lcApi($this->hr)->putJson("/api/v1/leave-management/approval-chains/{$chainId}", [
        'name' => 'Short', 'leave_type' => LeaveTypeCode::AnnualVacation_Ferie_Ferien->value, 'steps' => [['approver_kind' => 'role', 'approver_role' => 'admin']],
    ])->assertOk()->assertJsonCount(1, 'data.steps');

    expect(LeaveRequest::query()->findOrFail($id)->approvalSteps)->toHaveCount(2);
});

test('another tenant cannot see or decide the request', function (): void {
    lcChain($this->steps);
    $id = lcSubmit();
    $other = Tenant::create(['name' => 'Other', 'legal_name' => 'Other SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $otherHr = lcUser($other, 'hr');

    lcApi($otherHr, $other)->getJson("/api/v1/leave-management/requests/{$id}/approval-steps")->assertNotFound();
    lcDecide($otherHr, $id, 'approve', null, $other)->assertStatus(404);
    lcApi($otherHr, $other)->getJson('/api/v1/leave-management/approval-chains')->assertOk()->assertJsonCount(0, 'data');
});

test('an in approval request can still be cancelled by the requester', function (): void {
    lcChain($this->steps);
    $id = lcSubmit();
    lcDecide($this->managerUser, $id)->assertOk();

    lcApi($this->staffUser)->postJson("/api/v1/leave-management/requests/{$id}/cancel", ['reason' => 'Plans changed'])->assertOk()->assertJsonPath('data.status', 'cancelled');
    expect((float) lcLedger()->pending_approval_amount)->toBe(0.0);
});
