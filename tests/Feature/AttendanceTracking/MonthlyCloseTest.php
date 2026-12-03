<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Modules\AttendanceTracking\Domain\Events\AttendanceMonthClosedEvent;
use Modules\AttendanceTracking\Models\AttendanceMonthlyClosure;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\EmployeeTimeBankTransaction;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

/**
 * A week of four days of 600 minutes against a contract of 2000 minutes a week (400 a day): the 400 minutes above the contract fall on Thursday.
 * The employee is the signed-in user when the helper returns.
 *
 * @return array{tenant: Tenant, manager: User, user: User, employee: string}
 */
function atMonthWithOvertime(object $test, string $country = 'CH'): array
{
    $company = atCompany($country, true, ['weekly_contractual_minutes' => 2000]);
    atActAs($test, $company['tenant'], $company['user']);

    foreach (['2027-01-18', '2027-01-19', '2027-01-20', '2027-01-21'] as $day) {
        atWorkDay($test, $day, '07:00', '18:00');
    }

    return $company;
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function atClosePayload(string $employee, array $overrides = []): array
{
    return array_merge(['year' => 2027, 'month' => 1, 'employee_ids' => [$employee]], $overrides);
}

it('closes the month: the overtime is split between payroll and time bank, the days are locked and the payload is stored', function (): void {
    Event::fake([AttendanceMonthClosedEvent::class]);
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atMonthWithOvertime($this);
    expect(atSheet($employee, '2027-01-21')->swiss_ueberstunden_minutes)->toBe(400);

    atActAs($this, $tenant, $manager);
    $this->travelTo(atLocal('2027-02-02 10:00'));
    $response = $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee, ['default_mode' => 'time_bank_gleitzeit', 'allocations' => [['employee_id' => $employee, 'mode' => 'payroll_payout', 'approved_minutes' => 300]]]))
        ->assertOk()
        ->assertJsonPath('message', __('attendance_tracking.messages.month_closed'))
        ->assertJsonPath('data.blocked', [])
        ->assertJsonCount(1, 'data.closed')
        ->assertJsonPath('data.closed.0.approved_overtime_minutes', 300)
        ->assertJsonPath('data.closed.0.compensation_mode', 'payroll_payout')
        ->assertJsonPath('data.closed.0.payout_minutes', 300);

    $closure = AttendanceMonthlyClosure::query()->where('employee_id', $employee)->firstOrFail();
    $payload = $closure->payroll_payload;

    expect($closure->id)->toBe($response->json('data.closed.0.closure_id'))
        ->and($closure->totals)->toMatchArray(['worked_minutes' => 2400, 'scheduled_minutes' => 8000, 'delta_flextime_minutes' => -5600, 'ueberstunden_minutes' => 400, 'ueberzeit_minutes' => 0, 'approved_overtime_minutes' => 300, 'working_days' => 4])
        ->and($payload['jurisdiction'])->toBe('CH')
        ->and($payload['seco_regime'])->toBe('full_art_73')
        ->and($payload['period'])->toBe(['year' => 2027, 'month' => 1, 'from' => '2027-01-01', 'to' => '2027-01-31'])
        ->and($payload['overtime'])->toBe(['compensation_mode' => 'payroll_payout', 'approved_minutes' => 300, 'payout' => ['ueberzeit_minutes' => 0, 'ueberstunden_minutes' => 300, 'italian_overtime_minutes' => 0], 'time_bank_credit_minutes' => 0])
        ->and($payload['time_bank'])->toBe(['gleitzeit_balance_minutes' => -5900, 'ueberzeit_arg_balance_minutes' => 0])
        ->and($payload['employee']['id'])->toBe($employee);

    $thursday = atSheet($employee, '2027-01-21');
    expect($thursday->approved_overtime_minutes)->toBe(300)
        ->and($thursday->overtime_compensation_mode?->value)->toBe('payroll_payout')
        ->and(DailyAttendanceTimesheet::query()->where('employee_id', $employee)->where('status', '!=', 'closed_for_payroll')->count())->toBe(0)
        ->and($thursday->closed_by_user_id)->toBe((string) $manager->id)
        ->and(EmployeeTimeBankTransaction::query()->where('employee_id', $employee)->where('type', 'payroll_payout')->pluck('minutes')->all())->toBe([-300]);

    Event::assertDispatched(AttendanceMonthClosedEvent::class, static fn (AttendanceMonthClosedEvent $event): bool => $event->employeeId === $employee && $event->year === 2027 && $event->month === 1
        && $event->payload['overtime']['approved_minutes'] === 300 && $event->closureId === $closure->id);

    // The bank after the payout is the sum of its postings.
    $bank = $this->getJson(AT_API.'/time-bank/'.$employee)->assertOk();
    expect($bank->json('data.ledger.gleitzeit_balance_minutes'))->toBe(-5900);
});

it('keeps the overtime in the time bank when the allocation says so, and by default approves all of it', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atMonthWithOvertime($this);

    atActAs($this, $tenant, $manager);
    $this->travelTo(atLocal('2027-02-02 10:00'));
    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertOk()->assertJsonCount(1, 'data.closed')->assertJsonPath('data.closed.0.payout_minutes', 0);

    $payload = AttendanceMonthlyClosure::query()->where('employee_id', $employee)->firstOrFail()->payroll_payload;

    expect($payload['overtime']['approved_minutes'])->toBe(400)
        ->and($payload['overtime']['time_bank_credit_minutes'])->toBe(400)
        ->and($payload['overtime']['payout']['ueberstunden_minutes'])->toBe(0)
        ->and($payload['time_bank']['gleitzeit_balance_minutes'])->toBe(-5600)
        ->and(atSheet($employee, '2027-01-21')->overtime_compensation_mode?->value)->toBe('time_bank_gleitzeit')
        ->and(EmployeeTimeBankTransaction::query()->where('employee_id', $employee)->where('type', 'payroll_payout')->count())->toBe(0);
});

it('hands the Italian overtime to the payroll in minutes of the Italian category', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atMonthWithOvertime($this, 'IT');

    expect(atSheet($employee, '2027-01-21')->italian_overtime_minutes)->toBe(400);

    atActAs($this, $tenant, $manager);
    $this->travelTo(atLocal('2027-02-02 10:00', 'Europe/Rome'));
    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee, ['default_mode' => 'payroll_payout']))->assertOk()->assertJsonCount(1, 'data.closed');

    $payload = AttendanceMonthlyClosure::query()->where('employee_id', $employee)->firstOrFail()->payroll_payload;

    expect($payload['jurisdiction'])->toBe('IT')
        ->and($payload['seco_regime'])->toBeNull()
        ->and($payload['overtime']['payout'])->toBe(['ueberzeit_minutes' => 0, 'ueberstunden_minutes' => 0, 'italian_overtime_minutes' => 400]);
});

it('refuses to close while a day waits for the personnel office and closes after the day was acknowledged', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    atActAs($this, $tenant, $user);
    atClock($this, '2027-01-19 08:00', 'clock_in')->assertCreated();

    atActAs($this, $tenant, $manager);
    $this->travelTo(atLocal('2027-02-02 10:00'));
    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertOk()
        ->assertJsonPath('message', __('attendance_tracking.messages.month_closed_partially'))
        ->assertJsonPath('data.closed', [])
        ->assertJsonPath('data.blocked.0.code', 'month_has_anomalies')
        ->assertJsonPath('data.blocked.0.context.count', 1)
        ->assertJsonPath('data.blocked.0.context.dates', ['2027-01-19']);

    expect(AttendanceMonthlyClosure::query()->count())->toBe(0)
        ->and(DailyAttendanceTimesheet::query()->where('status', 'closed_for_payroll')->count())->toBe(0);

    $sheet = atSheet($employee, '2027-01-19');
    expect($sheet->anomalyCodes())->toBe(['MISSING_CLOCK_OUT']);
    $this->postJson(AT_API."/timesheets/{$sheet->id}/validate", ['note' => 'The employee left at 17:00, confirmed by the team lead.'])->assertOk()
        ->assertJsonPath('data.status', 'validated')->assertJsonPath('data.validated_by_user_id', $manager->id)->assertJsonPath('data.validation_note', 'The employee left at 17:00, confirmed by the team lead.');

    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertOk()->assertJsonCount(1, 'data.closed')->assertJsonPath('data.blocked', []);
    expect(atSheet($employee, '2027-01-19')->status->value)->toBe('closed_for_payroll');
});

it('reports why an employee cannot be closed without stopping the others', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atMonthWithOvertime($this);
    $colleagueUser = atUser($tenant);
    $colleague = atEmployee($tenant, 'Bruno Bianchi', $colleagueUser);
    atProfile($tenant, $colleague);
    atActAs($this, $tenant, $colleagueUser);
    atWorkDay($this, '2027-01-19', '08:00', '17:00');

    atActAs($this, $tenant, $manager);
    $this->travelTo(atLocal('2027-02-02 10:00'));
    $response = $this->postJson(AT_API.'/timesheets/monthly-close', ['year' => 2027, 'month' => 1, 'allocations' => [['employee_id' => $employee, 'mode' => 'payroll_payout', 'approved_minutes' => 500]]])->assertOk();

    // 500 approved minutes exceed the 400 of the month; the colleague has nothing above the contract and closes.
    expect(collect($response->json('data.blocked'))->pluck('code', 'employee_id')->all())->toBe([$employee => 'approved_exceeds_overtime'])
        ->and(collect($response->json('data.blocked'))->first()['context'])->toMatchArray(['approved' => 500, 'overtime' => 400])
        ->and(collect($response->json('data.closed'))->pluck('employee_id')->all())->toBe([$colleague])
        ->and(atSheet($employee, '2027-01-21')->status->value)->not->toBe('closed_for_payroll');
});

it('does not close a month that is not over, a month twice, or a month with a pending correction', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atMonthWithOvertime($this);

    atActAs($this, $tenant, $manager);
    $this->travelTo(atLocal('2027-01-31 20:00'));
    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertOk()->assertJsonPath('data.blocked.0.code', 'month_not_finished');

    atActAs($this, $tenant, $user);
    $this->travelTo(atLocal('2027-02-01 09:00'));
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-26', 'clock_in', '08:00'))->assertCreated();

    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertOk()
        ->assertJsonPath('data.blocked.0.code', 'month_has_pending_corrections')->assertJsonPath('data.blocked.0.context.count', 1);

    $pending = (string) $this->getJson(AT_API.'/corrections?status=pending')->assertOk()->json('data.0.id');
    $this->postJson(AT_API."/corrections/{$pending}/reject", ['rejection_reason' => 'Not a working day.'])->assertOk();

    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertOk()->assertJsonCount(1, 'data.closed');
    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertOk()->assertJsonPath('data.blocked.0.code', 'month_already_closed')->assertJsonPath('data.closed', []);
});

it('locks the closed month against corrections and validates the body of the close', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'user' => $user, 'employee' => $employee] = atMonthWithOvertime($this);

    atActAs($this, $tenant, $manager);
    $this->travelTo(atLocal('2027-02-02 10:00'));
    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertOk()->assertJsonCount(1, 'data.closed');

    atActAs($this, $tenant, $user);
    $this->postJson(AT_API.'/corrections', atCorrection('2027-01-19', 'clock_out', '19:00'))->assertStatus(409)->assertJsonPath('code', 'period_closed');

    atActAs($this, $tenant, $manager);
    $this->postJson(AT_API.'/timesheets/monthly-close', ['year' => 1999, 'month' => 13])->assertStatus(422)->assertJsonValidationErrors(['year', 'month']);
    $this->postJson(AT_API.'/timesheets/monthly-close', ['year' => 2027, 'month' => 1, 'allocations' => [['employee_id' => $employee, 'mode' => 'unknown']]])->assertStatus(422)->assertJsonValidationErrors('allocations.0.mode');
    $this->postJson(AT_API.'/timesheets/'.atSheet($employee, '2027-01-19')->id.'/validate')->assertStatus(409)->assertJsonPath('code', 'period_closed');

    atActAs($this, $tenant, $user);
    $this->postJson(AT_API.'/timesheets/monthly-close', atClosePayload($employee))->assertForbidden();
});
