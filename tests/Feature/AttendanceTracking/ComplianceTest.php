<?php

declare(strict_types=1);

use App\Models\Tenant;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

/**
 * Sheets of earlier working days of the year, to give the telework counters a history.
 *
 * @param  list<string>  $remoteDates
 */
function atHistory(Tenant $tenant, string $employee, array $remoteDates): void
{
    foreach (['2027-02-01', '2027-02-02', '2027-02-03', '2027-02-04', '2027-02-05', '2027-02-08', '2027-02-09', '2027-02-10', '2027-02-11', '2027-02-12', '2027-02-15', '2027-02-16',
        '2027-02-17', '2027-02-18', '2027-02-19', '2027-02-22', '2027-02-23', '2027-02-24', '2027-02-25'] as $date) {
        DailyAttendanceTimesheet::query()->create([
            'employee_id' => $employee, 'work_date' => $date, 'jurisdiction' => 'CH', 'work_mode' => in_array($date, $remoteDates, true) ? 'remote_smart_working' : 'on_site_office',
            'scheduled_minutes' => 504, 'actual_worked_minutes' => 480,
        ]);
    }
}

it('splits the week into contractual overtime and statutory overtime and keeps the balances', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['weekly_contractual_minutes' => 2400]);
    atActAs($this, $tenant, $user);

    foreach (['2027-01-18', '2027-01-19', '2027-01-20', '2027-01-21', '2027-01-22'] as $day) {
        atWorkDay($this, $day, '07:00', '19:00');
    }

    // 660 minutes a day: 2640 minutes after Thursday (240 above the contract), 3300 after Friday (60 more contractual, 600 above the legal cap of 2700).
    $thursday = atSheet($employee, '2027-01-21');
    $friday = atSheet($employee, '2027-01-22');

    expect(atSheet($employee, '2027-01-20')->swiss_ueberstunden_minutes)->toBe(0)
        ->and($thursday->swiss_ueberstunden_minutes)->toBe(240)
        ->and($thursday->swiss_ueberzeit_minutes)->toBe(0)
        ->and($thursday->compliance_status->value)->toBe('compliant')
        ->and($friday->swiss_ueberstunden_minutes)->toBe(60)
        ->and($friday->swiss_ueberzeit_minutes)->toBe(600)
        ->and($friday->anomalyCodes())->toBe(['CH_ARG_WEEKLY_MAX_EXCEEDED'])
        ->and($friday->compliance_status->value)->toBe('violation')
        ->and($friday->status->value)->toBe('anomaly_pending');

    $bank = $this->getJson(AT_API.'/time-bank/me')->assertOk();
    expect($bank->json('data.ledger.gleitzeit_balance_minutes'))->toBe(900)->and($bank->json('data.ledger.ueberzeit_arg_balance_minutes'))->toBe(600);
});

it('reports the daily rest of 11 hours and the missing break of a Swiss employee', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $user);

    atWorkDay($this, '2027-01-18', '12:00', '22:00', '');
    atWorkDay($this, '2027-01-19', '06:00', '10:00', '');

    $monday = atSheet($employee, '2027-01-18');
    $tuesday = atSheet($employee, '2027-01-19');

    expect($monday->anomalyCodes())->toBe(['CH_ARG_ART15_BREAK_SHORTFALL'])
        ->and($monday->compliance_anomalies[0]['params'])->toMatchArray(['required_minutes' => 60, 'recorded_minutes' => 0, 'shortfall_minutes' => 60])
        ->and($tuesday->anomalyCodes())->toBe(['CH_ARG_DAILY_REST_UNDER_11H'])
        ->and($tuesday->compliance_anomalies[0]['params'])->toMatchArray(['rest_minutes' => 480, 'required_minutes' => 660])
        ->and($tuesday->status->value)->toBe('anomaly_pending');
});

it('counts the night and the Sunday minutes of a shift that crosses midnight to the day of the clock in', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $user);

    atClock($this, '2027-01-23 22:00', 'clock_in')->assertCreated();
    atClock($this, '2027-01-24 06:00', 'clock_out')->assertCreated();

    $saturday = atSheet($employee, '2027-01-23');

    // 22:00 to 06:00: eight hours worked, seven of them in the Swiss night (23:00-06:00) and six in the Sunday.
    expect($saturday->actual_worked_minutes)->toBe(480)
        ->and($saturday->night_shift_minutes)->toBe(420)
        ->and($saturday->sunday_holiday_minutes)->toBe(360)
        ->and(DailyAttendanceTimesheet::query()->where('employee_id', $employee)->count())->toBe(1);
});

it('judges an Italian employee by D.Lgs. 66/2003 and deducts the missing break only when the profile says so', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('IT', true);
    $second = atUser($tenant);
    $secondEmployee = atEmployee($tenant, 'Bruno Bianchi', $second);
    atProfile($tenant, $secondEmployee, ['auto_deduct_mandatory_break' => true]);

    atActAs($this, $tenant, $user);
    atWorkDay($this, '2027-01-19', '08:00', '15:00', '');
    atActAs($this, $tenant, $second);
    atWorkDay($this, '2027-01-19', '08:00', '15:00', '');

    $plain = atSheet($employee, '2027-01-19');
    $deducted = atSheet($secondEmployee, '2027-01-19');

    expect($plain->jurisdiction->value)->toBe('IT')
        ->and($plain->seco_regime)->toBeNull()
        ->and($plain->anomalyCodes())->toBe(['IT_DLGS66_BREAK_6H_MISSING'])
        ->and($plain->compliance_status->value)->toBe('violation')
        ->and($plain->actual_worked_minutes)->toBe(420)
        ->and($plain->mandatory_unpaid_break_deducted_minutes)->toBe(0)
        ->and($plain->scheduled_minutes)->toBe(480)
        ->and($deducted->actual_worked_minutes)->toBe(410)
        ->and($deducted->mandatory_unpaid_break_deducted_minutes)->toBe(10)
        ->and($deducted->compliance_status->value)->toBe('warning')
        ->and($deducted->status->value)->toBe('open')
        ->and($deducted->delta_flextime_minutes)->toBe(-70);
});

it('computes the Italian overtime above the contractual week and the meal voucher by the worked time and the work mode', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('IT', true, ['meal_voucher_eligible' => true, 'meal_voucher_min_worked_minutes' => 360]);
    atActAs($this, $tenant, $user);

    // A week of five days of 480 minutes (nine hours with a one hour break), the Friday at home: exactly the contractual 2400 minutes, no overtime.
    foreach (['2027-01-18', '2027-01-19', '2027-01-20', '2027-01-21'] as $day) {
        atWorkDay($this, $day);
    }

    atWorkDay($this, '2027-01-22', '08:00', '17:00', '12:00', '13:00', 'remote_smart_working');

    expect(atSheet($employee, '2027-01-19')->meal_voucher_eligible)->toBeTrue()
        ->and(atSheet($employee, '2027-01-22')->meal_voucher_eligible)->toBeFalse('a remote day gives no meal voucher')
        ->and(atSheet($employee, '2027-01-22')->italian_overtime_minutes)->toBe(0);

    // The next week has five days of 540 minutes: 2700 in the week, the 300 above the contractual week fall on Friday.
    foreach (['2027-01-25', '2027-01-26', '2027-01-27', '2027-01-28', '2027-01-29'] as $day) {
        atWorkDay($this, $day, '08:00', '18:00');
    }

    expect(atSheet($employee, '2027-01-28')->italian_overtime_minutes)->toBe(0)
        ->and(atSheet($employee, '2027-01-29')->italian_overtime_minutes)->toBe(300)
        ->and(atSheet($employee, '2027-01-29')->actual_worked_minutes)->toBe(540)
        ->and((int) DailyAttendanceTimesheet::query()->where('employee_id', $employee)->where('work_date', '>=', '2027-01-25')->sum('italian_overtime_minutes'))->toBe(300);
});

it('gives the Italian public holidays no scheduled time and counts the work on them', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('IT', true);
    atActAs($this, $tenant, $user);

    atWorkDay($this, '2027-01-06', '08:00', '12:00', '');

    $epiphany = atSheet($employee, '2027-01-06');

    expect($epiphany->scheduled_minutes)->toBe(0)
        ->and($epiphany->delta_flextime_minutes)->toBe(240)
        ->and($epiphany->sunday_holiday_minutes)->toBe(240)
        ->and($epiphany->compliance_status->value)->toBe('compliant');
});

it('warns a cross-border commuter at the telework quota and raises a violation above it', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['is_cross_border_commuter' => true]);
    atHistory($tenant, $employee, ['2027-02-01', '2027-02-02', '2027-02-03', '2027-02-04']);
    atActAs($this, $tenant, $user);

    // 4 remote days of 19 plus today: 5 of 20 working days is exactly the 25% quota.
    atWorkDay($this, '2027-03-15', '08:00', '16:30', '12:00', '12:30', 'remote_smart_working');
    $sheet = atSheet($employee, '2027-03-15');

    expect($sheet->anomalyCodes())->toBe(['FRONTALIERE_TELEWORK_25PCT_THRESHOLD_WARNING'])
        ->and($sheet->compliance_anomalies[0]['severity'])->toBe('warning')
        ->and($sheet->compliance_anomalies[0]['params'])->toMatchArray(['percentage' => 25.0, 'maximum' => 25.0, 'telework_days' => 5, 'working_days' => 20])
        ->and($sheet->status->value)->toBe('open');

    $status = $this->getJson(AT_API.'/status')->assertOk();
    expect($status->json('data.telework.applicable'))->toBeTrue()
        ->and($status->json('data.telework.telework_days'))->toBe(5)
        ->and($status->json('data.telework.working_days'))->toBe(20)
        ->and($status->json('data.telework.percentage'))->toEqual(25.0)
        ->and($status->json('data.telework.maximum_percentage'))->toEqual(25.0)
        ->and($status->json('data.telework.warning_percentage'))->toEqual(20.0);
});

it('reports a violation of the telework quota above 25 percent and ignores employees who are not cross-border commuters', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true, ['is_cross_border_commuter' => true]);
    atHistory($tenant, $employee, ['2027-02-01', '2027-02-02', '2027-02-03', '2027-02-04', '2027-02-05', '2027-02-08']);
    atActAs($this, $tenant, $user);

    atWorkDay($this, '2027-03-15', '08:00', '16:30', '12:00', '12:30', 'remote_smart_working');
    $sheet = atSheet($employee, '2027-03-15');

    expect($sheet->compliance_anomalies[0]['severity'])->toBe('violation')
        ->and($sheet->compliance_anomalies[0]['params']['percentage'])->toEqual(35.0)
        ->and($sheet->status->value)->toBe('anomaly_pending');

    ['tenant' => $other, 'user' => $otherUser, 'employee' => $otherEmployee] = atCompany('CH', true);
    atHistory($other, $otherEmployee, ['2027-02-01', '2027-02-02', '2027-02-03', '2027-02-04', '2027-02-05', '2027-02-08']);
    atActAs($this, $other, $otherUser);
    atWorkDay($this, '2027-03-15', '08:00', '16:30', '12:00', '12:30', 'remote_smart_working');

    expect(atSheet($otherEmployee, '2027-03-15')->anomalyCodes())->toBe([]);
});
