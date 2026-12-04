<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\HumanResources\Models\OvertimeRule;
use Modules\HumanResources\Models\TimeBankEntry;
use Modules\HumanResources\Models\TimeClockEvent;
use Modules\HumanResources\Models\TimePeriodClosing;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2026-11-06 10:00:00');

    $this->tenant = Tenant::create(['name' => 'Rossi SA', 'legal_name' => 'Rossi SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->otherTenant = Tenant::create(['name' => 'Bianchi SA', 'legal_name' => 'Bianchi SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->manager = tbMember($this->tenant, 'admin');
    $this->employee = tbMember($this->tenant, 'member');
    $this->colleague = tbMember($this->tenant, 'member');
    $this->stranger = tbMember($this->otherTenant, 'admin');
});

function tbMember(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.ch', 'password' => bcrypt('secret123'), 'locale' => 'it']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function tbApi(User $user, ?Tenant $tenant = null)
{
    Sanctum::actingAs($user);

    return test()->withHeader('X-Tenant-Id', ($tenant ?? test()->tenant)->id);
}

/** A worked day of 510 minutes: 30 minutes above an 8 hour daily threshold. */
function tbWorkDay(User $user, string $day): void
{
    foreach ([['08:00', 'In'], ['12:00', 'Out'], ['12:45', 'In'], ['17:15', 'Out']] as [$time, $type]) {
        TimeClockEvent::factory()->create(['tenant_id' => test()->tenant->id, 'user_id' => $user->id, 'occurred_at' => "{$day} {$time}:00", 'event_type' => $type]);
    }
}

function tbRule(array $attributes = []): OvertimeRule
{
    return OvertimeRule::factory()->create(['tenant_id' => test()->tenant->id, 'code' => 'OT25', 'threshold_minutes' => 480, 'time_bank_eligible' => true, 'time_bank_credit_percent' => '100.00', ...$attributes]);
}

function tbOpening(int $minutes = 600): void
{
    tbApi(test()->manager)->postJson('/api/v1/hr/time-bank/opening-balance', ['employee_id' => test()->employee->id, 'minutes' => $minutes, 'as_of' => '2026-10-01', 'reason' => 'Migrated from the old system'])->assertCreated();
}

test('the opening balance is booked once and shows in the balance and the ledger', function (): void {
    tbOpening(600);

    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/opening-balance', ['employee_id' => $this->employee->id, 'minutes' => 10, 'as_of' => '2026-10-02', 'reason' => 'Again'])
        ->assertUnprocessable()->assertJsonValidationErrors('minutes');

    tbApi($this->employee)->getJson('/api/v1/hr/time-bank/balance')->assertOk()
        ->assertJsonPath('data.balance_minutes', 600)->assertJsonPath('data.employee_id', $this->employee->id);
    tbApi($this->employee)->getJson('/api/v1/hr/time-bank/ledger')->assertOk()->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.entry_type', 'opening')->assertJsonPath('data.0.reason', 'Migrated from the old system');
});

test('a manual adjustment needs a reason, a non zero amount and keeps who made it', function (): void {
    $payload = ['employee_id' => $this->employee->id, 'minutes' => 90, 'reason' => 'Agreed with the manager'];

    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', [...$payload, 'reason' => ''])->assertUnprocessable()->assertJsonValidationErrors('reason');
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', [...$payload, 'minutes' => 0])->assertUnprocessable()->assertJsonValidationErrors('minutes');
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', $payload)->assertCreated()
        ->assertJsonPath('data.entry_type', 'adjustment')->assertJsonPath('data.minutes', 90)->assertJsonPath('data.actor_id', $this->manager->id);
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', [...$payload, 'minutes' => -30, 'reason' => 'Correction'])->assertCreated();

    tbApi($this->manager)->getJson("/api/v1/hr/time-bank/balance?employee_id={$this->employee->id}")->assertOk()->assertJsonPath('data.balance_minutes', 60);
});

test('time off debits the bank and is refused when the balance does not cover it', function (): void {
    tbOpening(120);

    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/time-off', ['employee_id' => $this->employee->id, 'date' => '2026-11-05', 'minutes' => 180])
        ->assertUnprocessable()->assertJsonValidationErrors('minutes');
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/time-off', ['employee_id' => $this->employee->id, 'date' => '2026-11-05', 'minutes' => 90])
        ->assertCreated()->assertJsonPath('data.minutes', -90);

    tbApi($this->employee)->getJson('/api/v1/hr/time-bank/balance')->assertJsonPath('data.balance_minutes', 30);
});

test('the overtime of eligible rules is converted with the credit percent and the conversion is idempotent', function (): void {
    tbRule(['time_bank_credit_percent' => '150.00']);
    // A weekly rule above the daily one: it is paid, never converted into time off.
    tbRule(['code' => 'OTPAID', 'basis' => 'weekly', 'threshold_minutes' => 900, 'time_bank_eligible' => false]);
    tbWorkDay($this->employee, '2026-11-02');
    tbWorkDay($this->employee, '2026-11-03');

    $first = tbApi($this->manager)->postJson('/api/v1/hr/time-bank/conversions', ['employee_id' => $this->employee->id, 'month' => '2026-11'])->assertOk();
    $again = tbApi($this->manager)->postJson('/api/v1/hr/time-bank/conversions', ['employee_id' => $this->employee->id, 'month' => '2026-11'])->assertOk();

    expect($first->json('data.credited_minutes'))->toBe(90)
        ->and($first->json('data.entries.0.source_key'))->toBe('overtime:2026-11:OT25')
        ->and($again->json('data.credited_minutes'))->toBe(0)
        ->and(TimeBankEntry::query()->where('user_id', $this->employee->id)->count())->toBe(1);

    tbWorkDay($this->employee, '2026-11-04');
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/conversions', ['employee_id' => $this->employee->id, 'month' => '2026-11'])->assertJsonPath('data.credited_minutes', 45);
    tbApi($this->employee)->getJson('/api/v1/hr/time-bank/balance')->assertJsonPath('data.balance_minutes', 135);
});

test('the cap of the employee limits the credit and reports the minutes left out', function (): void {
    tbRule();
    tbWorkDay($this->employee, '2026-11-02');
    tbWorkDay($this->employee, '2026-11-03');
    tbApi($this->manager)->putJson("/api/v1/hr/time-bank/settings/{$this->employee->id}", ['cap_minutes' => 45, 'expiry_months' => null])->assertOk()->assertJsonPath('data.cap_minutes', 45);

    $result = tbApi($this->manager)->postJson('/api/v1/hr/time-bank/conversions', ['employee_id' => $this->employee->id, 'month' => '2026-11'])->assertOk();

    expect($result->json('data.credited_minutes'))->toBe(45)->and($result->json('data.capped_minutes'))->toBe(15)
        ->and($result->json('data.entries.0.capped_minutes'))->toBe(15);
});

test('a credit expires after the months set on the profile and expired minutes leave the balance', function (): void {
    tbRule();
    tbWorkDay($this->employee, '2026-11-02');
    tbApi($this->manager)->putJson("/api/v1/hr/time-bank/settings/{$this->employee->id}", ['cap_minutes' => null, 'expiry_months' => 1])->assertOk();
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/conversions', ['employee_id' => $this->employee->id, 'month' => '2026-11'])->assertOk();

    tbApi($this->employee)->getJson('/api/v1/hr/time-bank/balance')->assertJsonPath('data.balance_minutes', 30)->assertJsonPath('data.expiring.0.expires_on', '2026-12-06');

    $this->travelTo('2027-01-10 10:00:00');
    tbApi($this->employee)->getJson('/api/v1/hr/time-bank/balance')->assertJsonPath('data.balance_minutes', 0)->assertJsonPath('data.expired_minutes', 30);

    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', ['employee_id' => $this->employee->id, 'minutes' => 10, 'reason' => 'Goodwill'])->assertCreated();
    expect(TimeBankEntry::query()->where('entry_type', 'expiry')->sum('minutes'))->toBe(-30);
    tbApi($this->employee)->getJson('/api/v1/hr/time-bank/balance')->assertJsonPath('data.balance_minutes', 10);
});

test('debits consume the credits that expire first', function (): void {
    tbRule();
    tbWorkDay($this->employee, '2026-11-02');
    tbApi($this->manager)->putJson("/api/v1/hr/time-bank/settings/{$this->employee->id}", ['cap_minutes' => null, 'expiry_months' => 1])->assertOk();
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/conversions', ['employee_id' => $this->employee->id, 'month' => '2026-11'])->assertOk();
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', ['employee_id' => $this->employee->id, 'minutes' => 60, 'reason' => 'Non expiring'])->assertCreated();
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/time-off', ['employee_id' => $this->employee->id, 'date' => '2026-11-06', 'minutes' => 30])->assertCreated();

    $this->travelTo('2027-01-10 10:00:00');

    tbApi($this->employee)->getJson('/api/v1/hr/time-bank/balance')->assertJsonPath('data.balance_minutes', 60)->assertJsonPath('data.expired_minutes', 0);
});

test('nothing is written into a closed month and reopening allows it again', function (): void {
    $closing = TimePeriodClosing::factory()->create(['tenant_id' => $this->tenant->id, 'year' => 2026, 'month' => 11]);
    $payload = ['employee_id' => $this->employee->id, 'minutes' => 60, 'reason' => 'Late correction'];

    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', $payload)->assertStatus(409);
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', [...$payload, 'date' => '2026-12-01'])->assertCreated();

    $closing->update(['status' => TimePeriodClosing::StatusReopened]);
    tbApi($this->manager)->postJson('/api/v1/hr/time-bank/adjustments', $payload)->assertCreated();
});

test('employees read their own bank only and cannot change any', function (): void {
    tbOpening(100);

    tbApi($this->colleague)->getJson("/api/v1/hr/time-bank/balance?employee_id={$this->employee->id}")->assertForbidden();
    tbApi($this->colleague)->getJson("/api/v1/hr/time-bank/ledger?employee_id={$this->employee->id}")->assertForbidden();
    tbApi($this->employee)->postJson('/api/v1/hr/time-bank/adjustments', ['employee_id' => $this->employee->id, 'minutes' => 500, 'reason' => 'Self service'])->assertForbidden();
    tbApi($this->employee)->postJson('/api/v1/hr/time-bank/conversions', ['employee_id' => $this->employee->id, 'month' => '2026-11'])->assertForbidden();
    tbApi($this->employee)->putJson("/api/v1/hr/time-bank/settings/{$this->employee->id}", ['cap_minutes' => 1, 'expiry_months' => 1])->assertForbidden();
});

test('the bank of another tenant is not reachable', function (): void {
    tbOpening(100);

    tbApi($this->stranger, $this->otherTenant)->getJson("/api/v1/hr/time-bank/balance?employee_id={$this->employee->id}")->assertNotFound();
    tbApi($this->stranger, $this->otherTenant)->postJson('/api/v1/hr/time-bank/adjustments', ['employee_id' => $this->employee->id, 'minutes' => 5, 'reason' => 'Intruder'])->assertNotFound();
});

test('ledger lines can neither be changed nor deleted', function (): void {
    tbOpening(100);
    $entry = TimeBankEntry::query()->firstOrFail();

    expect(fn () => $entry->update(['minutes' => 1]))->toThrow(LogicException::class)
        ->and(fn () => $entry->delete())->toThrow(LogicException::class)
        ->and(fn () => TimeBankEntry::query()->update(['minutes' => 1]))->toThrow(LogicException::class);
});

test('an overtime rule can opt in to the time bank through the rules api', function (): void {
    tbApi($this->manager)->postJson('/api/v1/hr/overtime-rules', [
        'code' => 'OT-TOIL', 'name' => 'TOIL', 'basis' => 'daily', 'threshold_minutes' => 480, 'premium_percent' => '25.00',
        'time_bank_eligible' => true, 'time_bank_credit_percent' => '125.00',
    ])->assertCreated();

    expect(OvertimeRule::query()->where('code', 'OT-TOIL')->first()->time_bank_eligible)->toBeTrue();
});
