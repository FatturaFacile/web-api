<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Database\Seeders\FrontierCrossBorderDictionarySeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Testing\TestResponse;
use Modules\HumanResources\Models\AttendanceRecord;
use Modules\HumanResources\Models\Employee;
use Modules\Payroll\Models\PayrollEmployeeProfile;
use Modules\Payroll\Models\PayrollFrontierMunicipality;
use Modules\Payroll\Models\PayrollFrontierTaxStatement;
use Modules\Payroll\Models\PayrollFrontierWorkLog;
use Modules\Payroll\Models\Payslip;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2026-11-06 10:00:00');
    (new FrontierCrossBorderDictionarySeeder)->run();
    $this->tenant = payrollTenant();
    $this->otherTenant = payrollTenant();
    $this->manager = payrollMember($this->tenant, 'owner');
    $this->otherManager = payrollMember($this->otherTenant, 'owner');
    payrollSwissSetup($this->tenant, $this->manager);
    $this->employee = payrollEmployee($this->tenant);
    payrollProfile($this->tenant, $this->employee, [
        'is_withholding_tax_subject' => true,
        'withholding_tax_code' => 'R0N',
        'withholding_tax_rate_percent' => '10',
        'residence_country' => 'IT',
        'work_canton' => 'TI',
        'street' => 'Via Roma',
        'house_number' => '1',
        'postal_code' => '22100',
        'city' => 'Como',
    ]);
});

function xbApi(): mixed
{
    return payrollApi(test()->manager, test()->tenant);
}

/**
 * @param  array<string, mixed>  $values
 */
function xbProfile(array $values = [], ?Employee $employee = null): TestResponse
{
    return xbApi()->putJson('/api/v1/employees/'.($employee ?? test()->employee)->id.'/frontier-profile', [
        'continuous_employment_since' => '2024-02-01',
        'residence_municipality_istat' => '013075',
        'swiss_permit_type' => 'G',
        'returns_daily' => true,
        ...$values,
    ]);
}

/**
 * Weekdays from Thursday 1 October 2026, with the same location.
 *
 * @return list<array{work_date: string, location: string}>
 */
function xbDays(int $count, string $location = 'italy_remote', string $from = '2026-10-01'): array
{
    $day = CarbonImmutable::parse($from);
    $days = [];

    while (count($days) < $count) {
        if (! $day->isWeekend()) {
            $days[] = ['work_date' => $day->format('Y-m-d'), 'location' => $location];
        }

        $day = $day->addDay();
    }

    return $days;
}

function xbHiredInOctober(): Employee
{
    $employee = payrollEmployee(test()->tenant, ['first_name' => 'Anna', 'last_name' => 'Bianchi', 'full_name' => 'Anna Bianchi', 'hire_date' => '2026-10-01']);
    payrollProfile(test()->tenant, $employee, ['residence_country' => 'IT', 'work_canton' => 'TI']);
    xbProfile(employee: $employee)->assertOk();

    return $employee;
}

// --- profile and eligibility ---

test('the profile carries the municipality and the eligibility of an old frontier worker', function (): void {
    $data = xbProfile(['continuous_employment_since' => '2019-03-01'])->assertOk()->json('data');

    expect($data['municipality'])->toMatchArray(['istat_code' => '013075', 'name' => 'Como', 'in_border_zone' => true])
        ->and($data['permit_type'])->toBe('G')
        ->and($data['eligibility'])->toMatchArray(['suggested_regime' => 'old', 'effective_regime' => 'old', 'regime_matches' => true]);

    $shown = xbApi()->getJson("/api/v1/employees/{$this->employee->id}/frontier-profile?year=2026")->assertOk()->json('data');
    expect($shown['continuous_employment_since'])->toBe('2019-03-01')
        ->and($shown['employee_name'])->toBe('Mario Rossi')
        ->and($shown['residence_country'])->toBe('IT');
});

test('a worker hired after the cut-off is a new frontier worker and the stored regime is checked against the data', function (): void {
    $data = xbProfile(['regime' => 'old'])->assertOk()->json('data.eligibility');

    expect($data['suggested_regime'])->toBe('new')
        ->and($data['effective_regime'])->toBe('old')
        ->and($data['regime_matches'])->toBeFalse()
        ->and($data['issues'])->toContain('hired_after_transition', 'regime_mismatch');
});

test('a municipality outside the list or a permit other than G is reported as a code', function (): void {
    expect(xbProfile(['residence_municipality_istat' => '999999'])->assertOk()->json('data.eligibility.issues'))->toContain('municipality_unverified')
        ->and(xbProfile(['swiss_permit_type' => 'B'])->assertOk()->json('data.eligibility'))->toMatchArray(['suggested_regime' => 'not_covered'])
        ->and(xbProfile(['swiss_permit_type' => 'B'])->json('data.eligibility.issues'))->toContain('permit_not_g');
});

test('a municipality known as outside the zone excludes the worker', function (): void {
    PayrollFrontierMunicipality::query()->create(['tenant_id' => $this->tenant->id, 'istat_code' => '015146', 'name' => 'Milano', 'province' => 'MI', 'in_border_zone' => false]);

    $eligibility = xbProfile(['residence_municipality_istat' => '015146'])->assertOk()->json('data.eligibility');

    expect($eligibility['suggested_regime'])->toBe('not_covered')
        ->and($eligibility['issues'])->toContain('municipality_outside_zone');
});

test('the profile of a missing employee or of another company answers 404 and a bad value 422', function (): void {
    payrollApi($this->otherManager, $this->otherTenant)->getJson("/api/v1/employees/{$this->employee->id}/frontier-profile")->assertNotFound();
    xbApi()->getJson('/api/v1/employees/'.fake()->uuid().'/frontier-profile')->assertNotFound();

    xbProfile(['residence_municipality_istat' => '123'])->assertUnprocessable()->assertJsonValidationErrors('residence_municipality_istat');
    xbProfile(['regime' => 'weekly'])->assertUnprocessable()->assertJsonValidationErrors('regime');
    xbProfile(['continuous_employment_since' => '01/02/2024'])->assertUnprocessable()->assertJsonValidationErrors('continuous_employment_since');
});

test('the municipalities list holds the generic ones and a company can add its own', function (): void {
    expect(collect(xbApi()->getJson('/api/v1/frontier-workers/border-municipalities')->assertOk()->json('data'))->pluck('name')->all())->toContain('Como', 'Varese')
        ->and(collect(xbApi()->getJson('/api/v1/frontier-workers/border-municipalities?search=varese')->json('data'))->pluck('name')->all())->toBe(['Varese']);

    xbApi()->postJson('/api/v1/frontier-workers/border-municipalities', ['istat_code' => '103073', 'name' => 'Verbania', 'province' => 'vb', 'distance_km' => 18.5])
        ->assertCreated()->assertJsonPath('data.name', 'Verbania')->assertJsonPath('data.is_generic', false)->assertJsonPath('data.verified', false);

    expect(collect(xbApi()->getJson('/api/v1/frontier-workers/border-municipalities?search=verbania')->json('data'))->pluck('istat_code')->all())->toBe(['103073'])
        ->and(collect(payrollApi($this->otherManager, $this->otherTenant)->getJson('/api/v1/frontier-workers/border-municipalities?search=verbania')->json('data')))->toBeEmpty();

    xbApi()->postJson('/api/v1/frontier-workers/border-municipalities', ['istat_code' => '12', 'name' => ''])->assertUnprocessable();
});

// --- teleworking ---

test('the days are logged once per employee and day and the summary follows', function (): void {
    $employee = xbHiredInOctober();
    $days = [...xbDays(3, 'italy_remote'), ...xbDays(2, 'swiss_office', '2026-10-06')];

    $saved = xbApi()->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => $days])->assertOk()->json('data');

    expect($saved['summary'])->toMatchArray(['remote_days' => 3.0, 'ch_days' => 2.0, 'expected_working_days' => 66.0, 'level' => 'ok'])
        ->and($saved['alert'])->toBeNull()
        ->and($saved['logs'])->toHaveCount(5);

    xbApi()->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => [['work_date' => '2026-10-01', 'location' => 'swiss_office', 'day_fraction' => 0.5]]])->assertOk();
    $logs = xbApi()->getJson("/api/v1/frontier-workers/{$employee->id}/telework-logs?year=2026")->assertOk()->json('data');

    expect($logs['logs'])->toHaveCount(5)
        ->and($logs['summary']['remote_days'])->toBe(2.0)
        ->and(PayrollFrontierWorkLog::query()->where('employee_id', $employee->id)->where('work_date', '2026-10-01')->value('location'))->toBe('swiss_office');
});

test('the logs are validated', function (array $logs): void {
    $employee = xbHiredInOctober();

    xbApi()->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => $logs])->assertUnprocessable();
})->with([
    'unknown location' => [[['work_date' => '2026-10-01', 'location' => 'moon']]],
    'date of another year' => [[['work_date' => '2025-10-01', 'location' => 'italy_remote']]],
    'same day twice' => [[['work_date' => '2026-10-01', 'location' => 'italy_remote'], ['work_date' => '2026-10-01', 'location' => 'swiss_office']]],
    'fraction above one' => [[['work_date' => '2026-10-01', 'location' => 'italy_remote', 'day_fraction' => 1.5]]],
    'no logs' => [[]],
]);

test('HR and the employee are alerted when the ratio rises to the warning level and to the breach', function (): void {
    $employee = xbHiredInOctober();
    $url = "/api/v1/frontier-workers/{$employee->id}/telework-logs";

    $warning = xbApi()->putJson($url, ['year' => 2026, 'logs' => xbDays(14)])->assertOk()->json('data');
    expect($warning['summary']['level'])->toBe('warning')
        ->and($warning['alert'])->toBe(['level' => 'warning', 'risks' => []]);

    $breach = xbApi()->putJson($url, ['year' => 2026, 'logs' => xbDays(17)])->assertOk()->json('data');
    expect($breach['summary'])->toMatchArray(['level' => 'breach', 'remote_days' => 17.0, 'remaining_remote_days' => 0.0])
        ->and($breach['summary']['projected_ratio_percent'])->toBe(25.76)
        ->and($breach['alert']['level'])->toBe('breach')
        ->and($breach['alert']['risks'])->toBe(['frontier_status_loss', 'permanent_establishment', 'social_security_coordination']);

    $notifications = $this->manager->notifications()->get();
    expect($notifications->pluck('data.level')->all())->toContain('warning', 'breach')
        ->and($notifications->first()->data['employee_id'])->toBe((string) $employee->id);

    $again = xbApi()->putJson($url, ['year' => 2026, 'logs' => xbDays(17)])->assertOk()->json('data');
    expect($again['alert'])->toBeNull();
});

test('the dashboard counts the frontier workers by regime and threshold', function (): void {
    $employee = xbHiredInOctober();
    xbApi()->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => xbDays(17)])->assertOk();
    xbProfile(['continuous_employment_since' => '2019-03-01'])->assertOk();

    $data = xbApi()->getJson('/api/v1/frontier-workers/telework-dashboard?year=2026')->assertOk()->json('data');

    expect($data['thresholds'])->toBe(['warning' => 20.0, 'critical' => 23.0, 'breach' => 25.0])
        ->and($data['kpis'])->toBe(['total_frontier_workers' => 2, 'old_regime' => 1, 'new_regime' => 1, 'warning_zone' => 1, 'at_risk' => 1, 'breached' => 1])
        ->and($data['workers'][0])->toMatchArray(['employee_name' => 'Anna Bianchi', 'regime' => 'new', 'level' => 'breach'])
        ->and($data['workers'][1])->toMatchArray(['employee_name' => 'Mario Rossi', 'regime' => 'old', 'level' => 'ok']);
});

test('a request is checked against the threshold before the approval', function (): void {
    $employee = xbHiredInOctober();
    xbApi()->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => xbDays(14)])->assertOk();
    $url = "/api/v1/frontier-workers/{$employee->id}/telework-requests/validate";

    $refused = xbApi()->postJson($url, ['start_date' => '2026-11-02', 'end_date' => '2026-11-04'])->assertOk()->json('data');
    expect($refused)->toMatchArray(['approved' => false, 'requested_days' => 3.0, 'level_after' => 'breach'])
        ->and($refused['warnings'])->toBe(['telework_over_threshold'])
        ->and($refused['risks'])->toContain('frontier_status_loss');

    $warned = xbApi()->postJson($url, ['start_date' => '2026-11-02', 'end_date' => '2026-11-02'])->assertOk()->json('data');
    expect($warned)->toMatchArray(['approved' => true, 'level_after' => 'warning', 'warnings' => ['telework_near_threshold'], 'risks' => []]);

    $weekend = xbApi()->postJson($url, ['start_date' => '2026-11-07', 'end_date' => '2026-11-08'])->assertOk()->json('data');
    expect($weekend['requested_days'])->toBe(0.0);

    xbApi()->postJson($url, ['start_date' => '2026-11-04', 'end_date' => '2026-11-02'])->assertUnprocessable();
    xbApi()->postJson($url, ['start_date' => '2026-12-30', 'end_date' => '2027-01-05'])->assertUnprocessable();
});

test('days already logged as remote are not counted twice in a request', function (): void {
    $employee = xbHiredInOctober();
    xbApi()->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => xbDays(14)])->assertOk();

    $data = xbApi()->postJson("/api/v1/frontier-workers/{$employee->id}/telework-requests/validate", ['start_date' => '2026-10-01', 'end_date' => '2026-10-02'])->assertOk()->json('data');

    expect($data['requested_days'])->toBe(0.0);
});

test('an HR notice reaches HR and the employee', function (): void {
    $employee = xbHiredInOctober();
    $user = payrollMember($this->tenant, 'member', ['payroll.read']);
    Employee::query()->whereKey($employee->id)->update(['user_id' => $user->id]);

    $data = xbApi()->postJson("/api/v1/frontier-workers/{$employee->id}/telework-notices", ['year' => 2026, 'message' => 'Please plan the office days.'])->assertStatus(202)->json('data');

    expect($data['notified'])->toBe(['hr', 'employee'])
        ->and($user->notifications()->count())->toBe(1)
        ->and($user->notifications()->first()->data['message'])->toBe('Please plan the office days.');

    xbApi()->postJson("/api/v1/frontier-workers/{$employee->id}/telework-notices", ['message' => 'x'])->assertUnprocessable();
});

test('the clock-in records become days in the Swiss office without touching the logged days', function (): void {
    $employee = xbHiredInOctober();
    xbApi()->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => [['work_date' => '2026-10-01', 'location' => 'italy_remote']]])->assertOk();

    foreach (['2026-10-01', '2026-10-02', '2026-10-05'] as $date) {
        AttendanceRecord::factory()->create(['tenant_id' => $this->tenant->id, 'employee_id' => $employee->id, 'work_date' => $date]);
    }

    $data = xbApi()->postJson("/api/v1/frontier-workers/{$employee->id}/telework-logs/import-attendance?year=2026")->assertOk()->json('data');

    expect($data['summary'])->toMatchArray(['remote_days' => 1.0, 'ch_days' => 2.0])
        ->and(collect($data['logs'])->pluck('source', 'work_date')->all())->toBe(['2026-10-01' => 'manual', '2026-10-02' => 'attendance', '2026-10-05' => 'attendance']);
});

// --- payroll, Art. 165 and documents ---

/**
 * A new frontier worker with a closed month of 2026.
 */
function xbClosedMonth(): void
{
    xbProfile(['continuous_employment_since' => '2024-02-01'])->assertOk();
    payrollClosedRun(test()->tenant, test()->manager, 2026, 10);
}

test('the breakdown of a payslip keeps the theoretical tax next to the withheld one', function (): void {
    xbClosedMonth();
    $payslip = Payslip::query()->withoutGlobalScopes()->where('employee_id', $this->employee->id)->firstOrFail();

    $data = xbApi()->getJson("/api/v1/frontier-workers/{$this->employee->id}/payslips/{$payslip->id}/cross-border-breakdown?exchange_rate=1.05")->assertOk()->json('data');

    expect($data['regime'])->toBe('new')
        ->and($data['period'])->toBe('2026-10')
        ->and($data['gross_chf'])->toBe(number_format((float) $payslip->gross_salary, 2, '.', ''))
        ->and($data['exchange_rate'])->toBe('1.050000')
        ->and($data['gross_eur'])->toBe(number_format(round((float) $payslip->gross_salary * 1.05, 2), 2, '.', ''))
        ->and(bcsub(bcsub($data['gross_chf'], $data['social']['total'], 2), $data['withheld_tax_chf'], 2))->toBe($data['net_chf'])
        ->and($data['theoretical_tax_100_chf'])->toBe($data['withheld_tax_chf']);

    xbApi()->getJson("/api/v1/frontier-workers/{$this->employee->id}/payslips/".fake()->uuid().'/cross-border-breakdown')->assertNotFound();
});

test('the statement of a new frontier worker is built from the closed runs with the rate of the parameters', function (): void {
    xbClosedMonth();

    $data = xbApi()->getJson('/api/v1/frontier-workers/'.$this->employee->id.'/tax-statement-art165?year=2026')->assertOk()->json('data');

    $afterFranchigia = bcsub(bcsub($data['income']['gross_eur'], $data['income']['social_eur'], 2), '10000', 2);
    $expectedBase = bccomp($afterFranchigia, '0', 2) > 0 ? $afterFranchigia : '0.00';

    expect($data['regime'])->toBe('new')
        ->and($data['applicable'])->toBeTrue()
        ->and($data['exchange_rate_source'])->toBe('parameters')
        ->and($data['exchange_rate'])->toBe('1.0498')
        ->and($data['franchigia_eur'])->toBe('10000.00')
        ->and($data['taxable_base_eur'])->toBe($expectedBase)
        ->and($data['frozen'])->toBeNull()
        ->and($data['warnings'])->toBe([])
        ->and(bccomp($data['credit_art165_eur'], $data['swiss_tax']['paid_eur'], 2))->toBeLessThanOrEqual(0)
        ->and(bccomp($data['credit_art165_eur'], $data['irpef']['gross_due_eur'], 2))->toBeLessThanOrEqual(0)
        ->and(bcadd($data['credit_art165_eur'], $data['residual_irpef_eur'], 2))->toBe($data['irpef']['gross_due_eur']);
});

test('the request can set the exchange rate and other Italian income', function (): void {
    xbClosedMonth();
    $url = '/api/v1/frontier-workers/'.$this->employee->id.'/tax-statement-art165?year=2026';

    $base = xbApi()->getJson($url.'&exchange_rate=1')->assertOk()->json('data');
    $other = xbApi()->getJson($url.'&exchange_rate=1&other_income_eur=20000')->assertOk()->json('data');

    expect($base['exchange_rate_source'])->toBe('request')
        ->and($base['income']['gross_eur'])->toBe($base['income']['gross_chf'])
        ->and(bccomp($other['irpef']['gross_due_eur'], $base['irpef']['gross_due_eur'], 2))->toBe(1);

    xbApi()->getJson($url.'&exchange_rate=0')->assertUnprocessable()->assertJsonValidationErrors('exchange_rate');
    xbApi()->getJson($url.'&other_income_eur=-5')->assertUnprocessable()->assertJsonValidationErrors('other_income_eur');
});

test('an old frontier worker has no IRPEF and no credit', function (): void {
    xbProfile(['continuous_employment_since' => '2019-03-01'])->assertOk();
    payrollClosedRun($this->tenant, $this->manager, 2026, 10);

    $data = xbApi()->getJson('/api/v1/frontier-workers/'.$this->employee->id.'/tax-statement-art165?year=2026')->assertOk()->json('data');

    expect($data['regime'])->toBe('old')
        ->and($data['applicable'])->toBeFalse()
        ->and($data['credit_art165_eur'])->toBe('0.00')
        ->and($data['residual_irpef_eur'])->toBe('0.00')
        ->and($data['warnings'])->toContain('regime_not_applicable');
});

test('a year without closed payslips is reported and a missing exchange rate stops the statement', function (): void {
    xbProfile()->assertOk();
    $url = '/api/v1/frontier-workers/'.$this->employee->id.'/tax-statement-art165?year=2026';

    expect(xbApi()->getJson($url)->assertOk()->json('data.warnings'))->toContain('no_closed_payslips');

    xbApi()->putJson('/api/v1/payroll/legal-parameters/frontier_tax_it/2024', ['source' => 'Prova azienda', 'parameters' => ['franchigia_eur' => '10000']])->assertOk();

    xbApi()->getJson($url)->assertUnprocessable();
    xbApi()->getJson($url.'&exchange_rate=1.02')->assertOk();
});

test('the franchigia of a company row replaces the statutory one', function (): void {
    xbClosedMonth();
    $url = '/api/v1/frontier-workers/'.$this->employee->id.'/tax-statement-art165?year=2026&exchange_rate=1';
    $before = xbApi()->getJson($url)->json('data');

    xbApi()->putJson('/api/v1/payroll/legal-parameters/frontier_tax_it/2024', ['source' => 'Prova azienda', 'parameters' => ['franchigia_eur' => '2000']])->assertOk();
    $after = xbApi()->getJson($url)->json('data');

    expect($after['franchigia_eur'])->toBe('2000.00')
        ->and(bccomp($after['taxable_base_eur'], $before['taxable_base_eur'], 2))->toBeGreaterThanOrEqual(0);
});

test('the statement is frozen once per year and downloaded as a PDF', function (): void {
    xbClosedMonth();
    $url = '/api/v1/frontier-workers/'.$this->employee->id.'/tax-statement-art165';

    $frozen = xbApi()->postJson($url, ['year' => 2026])->assertCreated()->json('data');
    xbApi()->postJson($url, ['year' => 2026, 'exchange_rate' => 1.1])->assertCreated();

    expect($frozen['frozen']['id'])->not->toBeEmpty()
        ->and(PayrollFrontierTaxStatement::query()->where('employee_id', $this->employee->id)->count())->toBe(1)
        ->and((float) PayrollFrontierTaxStatement::query()->where('employee_id', $this->employee->id)->value('exchange_rate'))->toBe(1.1);

    $pdf = xbApi()->get($url.'/pdf?year=2026')->assertOk();
    expect($pdf->headers->get('Content-Type'))->toContain('application/pdf')
        ->and(substr($pdf->getContent(), 0, 4))->toBe('%PDF');
});

test('the Art. 165 simulation reads and saves nothing', function (): void {
    $body = ['year' => 2026, 'gross_income_chf' => 80000, 'social_contributions_chf' => 6000, 'swiss_tax_paid_chf' => 8000, 'exchange_rate' => 1];

    $data = xbApi()->postJson('/api/v1/frontier-workers/tax-simulations/art165', $body)->assertOk()->json('data');

    expect($data['employee_id'])->toBeNull()
        ->and($data['taxable_base_eur'])->toBe('64000.00')
        ->and($data['irpef']['gross_due_eur'])->toBe('20160.00')
        ->and($data['credit_art165_eur'])->toBe('8000.00')
        ->and($data['residual_irpef_eur'])->toBe('12160.00')
        ->and($data['swiss_tax']['theoretical_100_chf'])->toBe('10000.00')
        ->and(PayrollFrontierTaxStatement::query()->count())->toBe(0);

    xbApi()->postJson('/api/v1/frontier-workers/tax-simulations/art165', [...$body, 'gross_income_chf' => -1])->assertUnprocessable()->assertJsonValidationErrors('gross_income_chf');
    xbApi()->postJson('/api/v1/frontier-workers/tax-simulations/art165', [...$body, 'exchange_rate' => null])->assertUnprocessable()->assertJsonValidationErrors('exchange_rate');
});

test('the salary certificate carries the annotations of box 15', function (): void {
    xbClosedMonth();
    xbApi()->putJson("/api/v1/frontier-workers/{$this->employee->id}/telework-logs", ['year' => 2026, 'logs' => xbDays(2)])->assertOk();

    $data = xbApi()->getJson("/api/v1/frontier-workers/{$this->employee->id}/salary-certificate?year=2026")->assertOk()->json('data');

    expect($data['employee'])->toMatchArray(['name' => 'Mario Rossi', 'permit_type' => 'G', 'residence_municipality' => 'Como'])
        ->and($data['box_15']['regime'])->toBe('new')
        ->and($data['box_15']['codes'])->toBe(['frontier_new_regime', 'teleworking_ratio', 'residence_municipality'])
        ->and($data['box_15']['residence_municipality'])->toBe(['name' => 'Como', 'istat_code' => '013075'])
        ->and($data['box_15']['telework_ratio_percent'])->toBeGreaterThan(0.0)
        ->and($data['period'])->toBe(['from' => '2026-01-01', 'to' => '2026-12-31'])
        ->and(bccomp($data['boxes']['gross_chf'], '0', 2))->toBe(1)
        ->and(bcsub(bcsub($data['boxes']['gross_chf'], $data['boxes']['social_chf'], 2), $data['boxes']['withholding_tax_chf'], 2))->toBe($data['boxes']['net_chf']);

    $pdf = xbApi()->get("/api/v1/frontier-workers/{$this->employee->id}/salary-certificate/pdf?year=2026")->assertOk();
    expect(substr($pdf->getContent(), 0, 4))->toBe('%PDF');
});

test('the attendance attestation counts the days by location and the daily return', function (): void {
    xbProfile()->assertOk();
    $logs = [...xbDays(2, 'swiss_office'), ...xbDays(1, 'italy_remote', '2026-10-05'), ...xbDays(1, 'business_travel_other', '2026-10-06'), ...xbDays(1, 'leave_holiday', '2026-10-07')];
    xbApi()->putJson("/api/v1/frontier-workers/{$this->employee->id}/telework-logs", ['year' => 2026, 'logs' => $logs])->assertOk();

    $data = xbApi()->getJson("/api/v1/frontier-workers/{$this->employee->id}/attendance-attestation?year=2026")->assertOk()->json('data');

    expect($data)->toMatchArray([
        'year' => 2026, 'days_in_switzerland' => 2.0, 'remote_days_italy' => 1.0, 'business_travel_days' => 1.0, 'leave_days' => 1.0,
        'daily_return_days' => 2.0, 'nights_away' => 0, 'daily_return_compliant' => true, 'weekly_return' => false,
    ]);

    xbApi()->putJson("/api/v1/payroll/frontier-workers/{$this->employee->id}/nights", ['year' => 2026, 'nights_away' => 46])->assertOk();
    expect(xbApi()->getJson("/api/v1/frontier-workers/{$this->employee->id}/attendance-attestation?year=2026")->json('data.daily_return_compliant'))->toBeFalse();

    xbProfile(['returns_daily' => false])->assertOk();
    expect(xbApi()->getJson("/api/v1/frontier-workers/{$this->employee->id}/attendance-attestation?year=2026")->json('data'))->toMatchArray(['weekly_return' => true, 'daily_return_days' => 0.0]);

    $pdf = xbApi()->get("/api/v1/frontier-workers/{$this->employee->id}/attendance-attestation/pdf?year=2026")->assertOk();
    expect(substr($pdf->getContent(), 0, 4))->toBe('%PDF');
});

test('the municipal compensation groups the old frontier workers by municipality of residence', function (): void {
    xbProfile(['continuous_employment_since' => '2019-03-01'])->assertOk();
    payrollClosedRun($this->tenant, $this->manager, 2026, 10);
    xbApi()->putJson("/api/v1/frontier-workers/{$this->employee->id}/telework-logs", ['year' => 2026, 'logs' => [...xbDays(3, 'swiss_office'), ...xbDays(1, 'business_travel_ch', '2026-10-06')]])->assertOk();
    $payslip = Payslip::query()->withoutGlobalScopes()->where('employee_id', $this->employee->id)->firstOrFail();

    $data = xbApi()->getJson('/api/v1/frontier-workers/municipal-compensation?year=2026')->assertOk()->json('data');

    expect($data['rows'])->toHaveCount(1)
        ->and($data['rows'][0])->toMatchArray(['istat_code' => '013075', 'name' => 'Como', 'province' => 'CO', 'workers_count' => 1, 'days_worked_ch' => 4.0])
        ->and($data['rows'][0]['gross_chf'])->toBe(number_format((float) $payslip->gross_salary, 2, '.', ''))
        ->and($data['totals'])->toMatchArray(['workers_count' => 1, 'days_worked_ch' => 4.0, 'unassigned_workers' => 0])
        ->and(xbApi()->getJson('/api/v1/frontier-workers/municipal-compensation?year=2026&regime=new')->json('data.rows'))->toBeEmpty()
        ->and(xbApi()->getJson('/api/v1/frontier-workers/municipal-compensation?year=2026&regime=all')->json('data.rows'))->toHaveCount(1);

    $csv = xbApi()->get('/api/v1/frontier-workers/municipal-compensation-export?year=2026')->assertOk();
    expect($csv->headers->get('Content-Type'))->toContain('text/csv')
        ->and($csv->getContent())->toContain('013075')->toContain('Como');

    xbApi()->getJson('/api/v1/frontier-workers/municipal-compensation?year=2026&regime=weekly')->assertUnprocessable();
});

test('a worker without a municipality is counted as unassigned', function (): void {
    PayrollEmployeeProfile::query()->where('employee_id', $this->employee->id)->update(['frontier_continuous_since' => '2019-03-01']);

    $data = xbApi()->getJson('/api/v1/frontier-workers/municipal-compensation?year=2026')->assertOk()->json('data');

    expect($data['rows'])->toBeEmpty()
        ->and($data['totals']['unassigned_workers'])->toBe(1);
});

// --- access ---

test('the frontier endpoints need payroll rights and writes need write rights', function (): void {
    $reader = payrollMember($this->tenant, 'member', ['payroll.read']);
    $stranger = payrollMember($this->tenant, 'member', ['sales.read']);
    $employeeId = $this->employee->id;

    payrollApi($stranger, $this->tenant)->getJson('/api/v1/frontier-workers/telework-dashboard?year=2026')->assertForbidden();
    payrollApi($stranger, $this->tenant)->getJson("/api/v1/employees/{$employeeId}/frontier-profile")->assertForbidden();

    payrollApi($reader, $this->tenant)->getJson('/api/v1/frontier-workers/telework-dashboard?year=2026')->assertOk();
    payrollApi($reader, $this->tenant)->getJson("/api/v1/employees/{$employeeId}/frontier-profile")->assertOk();
    payrollApi($reader, $this->tenant)->putJson("/api/v1/employees/{$employeeId}/frontier-profile", ['returns_daily' => true])->assertForbidden();
    payrollApi($reader, $this->tenant)->putJson("/api/v1/frontier-workers/{$employeeId}/telework-logs", ['year' => 2026, 'logs' => xbDays(1)])->assertForbidden();
    payrollApi($reader, $this->tenant)->postJson("/api/v1/frontier-workers/{$employeeId}/telework-notices", ['year' => 2026])->assertForbidden();
    payrollApi($reader, $this->tenant)->postJson('/api/v1/frontier-workers/border-municipalities', ['istat_code' => '103073', 'name' => 'Verbania'])->assertForbidden();
});

test('the frontier data stay inside the company', function (): void {
    $employee = xbHiredInOctober();
    xbApi()->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => xbDays(2)])->assertOk();
    $other = payrollApi($this->otherManager, $this->otherTenant);

    $other->getJson("/api/v1/frontier-workers/{$employee->id}/telework-logs?year=2026")->assertNotFound();
    $other->putJson("/api/v1/frontier-workers/{$employee->id}/telework-logs", ['year' => 2026, 'logs' => xbDays(1)])->assertNotFound();
    $other->getJson("/api/v1/frontier-workers/{$employee->id}/salary-certificate?year=2026")->assertNotFound();
    expect($other->getJson('/api/v1/frontier-workers/telework-dashboard?year=2026')->json('data.kpis.total_frontier_workers'))->toBe(0);
});
