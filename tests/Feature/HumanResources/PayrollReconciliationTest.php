<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\LeaveRequest;
use Modules\HumanResources\Models\LeaveType;
use Modules\HumanResources\Models\PayrollReconciliation;
use Modules\HumanResources\Models\TimeAuditEntry;
use Modules\HumanResources\Models\TimeClockEvent;
use Modules\HumanResources\Models\TimePeriodClosing;
use Modules\HumanResources\Models\TimeRecordingProfile;

uses(RefreshDatabase::class);

const HCMR_MONTH = '/api/v1/hr/payroll-reconciliation/2026/10';

function hcmrMember(Tenant $tenant, string $role = 'admin'): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.ch', 'password' => bcrypt(Str::random(24)), 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function hcmrApi(User $user, Tenant $tenant): mixed
{
    Sanctum::actingAs($user);

    return test()->withHeader('X-Tenant-Id', $tenant->id);
}

/**
 * An employee linked to a user, with a time recording profile (42 h in 5 days).
 *
 * @param  array<string, mixed>  $employee
 * @param  array<string, mixed>  $profile
 * @return array{0: User, 1: Employee}
 */
function hcmrWorker(Tenant $tenant, string $jurisdiction = 'CH', array $employee = [], array $profile = []): array
{
    $user = hcmrMember($tenant, 'member');
    $record = Employee::factory()->create([
        'tenant_id' => $tenant->id,
        'user_id' => $user->id,
        'position_id' => null,
        'job_grade_id' => null,
        'equipment_assigned' => [],
        'hire_date' => '2020-01-01',
        ...$employee,
    ]);
    TimeRecordingProfile::factory()->create(['tenant_id' => $tenant->id, 'user_id' => $user->id, 'jurisdiction' => $jurisdiction, 'weekly_hours' => 42, 'work_days_per_week' => 5, 'canton' => 'TI', ...$profile]);

    return [$user, $record];
}

/**
 * @param  list<array{0: string, 1: string}>  $punches  [local time HH:MM, event type]
 */
function hcmrPunches(Tenant $tenant, User $user, string $day, array $punches): void
{
    foreach ($punches as [$time, $type]) {
        TimeClockEvent::factory()->create(['tenant_id' => $tenant->id, 'user_id' => $user->id, 'occurred_at' => "{$day} {$time}:00", 'event_type' => $type]);
    }
}

/** A complete 8 h 15 min day with a 45 min break. */
function hcmrFullDay(Tenant $tenant, User $user, string $day): void
{
    hcmrPunches($tenant, $user, $day, [['08:00', 'In'], ['12:00', 'BreakStart'], ['12:45', 'BreakEnd'], ['17:00', 'Out']]);
}

/**
 * @param  array<string, mixed>  $values
 */
function hcmrLeave(Tenant $tenant, Employee $employee, string $category, string $from, string $to, string $status = 'approved', array $values = []): LeaveRequest
{
    $type = LeaveType::factory()->create(['tenant_id' => $tenant->id, 'category' => $category, 'is_paid' => $category !== 'unpaid', ...($values['type'] ?? [])]);

    return LeaveRequest::factory()->create(['tenant_id' => $tenant->id, 'employee_id' => $employee->id, 'leave_type_id' => $type->id, 'start_date' => $from, 'end_date' => $to, 'status' => $status]);
}

/**
 * @param  array<string, mixed>  $data
 */
function hcmrAnomalyCodes(array $data): array
{
    return array_values(array_unique(array_column($data['anomalies'], 'code')));
}

beforeEach(function (): void {
    $this->travelTo('2026-11-06 10:00:00');
    $this->tenant = Tenant::create(['name' => 'Orari SA', 'legal_name' => 'Orari SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->other = Tenant::create(['name' => 'Altra SA', 'legal_name' => 'Altra SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->admin = hcmrMember($this->tenant, 'admin');
    $this->otherAdmin = hcmrMember($this->other, 'admin');
});

test('a clean month shows the payable hours and can be locked without an override', function (): void {
    [$user, $employee] = hcmrWorker($this->tenant);
    hcmrFullDay($this->tenant, $user, '2026-10-05');

    $response = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH)->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonStructure(['success', 'message', 'data' => ['year', 'month', 'from', 'to', 'closing_status', 'closing_id', 'summary', 'totals', 'employees', 'anomalies'], 'meta' => ['anomalies' => ['current_page', 'per_page', 'total', 'last_page']]]);
    $data = $response->json('data');
    $row = collect($data['employees'])->firstWhere('employee_id', $employee->id);

    expect($data['year'])->toBe(2026)
        ->and($data['month'])->toBe(10)
        ->and($data['from'])->toBe('2026-10-01')
        ->and($data['to'])->toBe('2026-10-31')
        ->and($data['closing_status'])->toBe('open')
        ->and($data['summary'])->toBe(['employees' => 1, 'blocking_anomalies' => 0, 'warning_anomalies' => 0, 'can_lock' => true, 'locked' => false])
        ->and($data['anomalies'])->toBe([])
        ->and($row['jurisdiction'])->toBe('CH')
        ->and($row['breakdown']['worked_minutes'])->toBe(495)
        ->and($row['breakdown']['worked_hours'])->toBe('8.25')
        ->and($row['breakdown']['ordinary_minutes'])->toBe(495)
        ->and($row['breakdown']['overtime_minutes'])->toBe(0)
        ->and($row['breakdown']['fte_target_minutes'])->toBe(22 * 504)
        ->and($data['totals']['worked_minutes'])->toBe(495)
        ->and($data['totals']['payable_minutes'])->toBe(495);

    $lock = hcmrApi($this->admin, $this->tenant)->postJson(HCMR_MONTH.'/lock')->assertCreated()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.status', 'active')
        ->assertJsonPath('data.overridden', false)
        ->assertJsonPath('data.blocking_anomalies', 0)
        ->assertJsonPath('data.override_reason', null);

    expect(TimePeriodClosing::query()->withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->where('year', 2026)->where('month', 10)->sole()->status)->toBe('closed')
        ->and(PayrollReconciliation::query()->withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->sole()->id)->toBe($lock->json('data.id'))
        ->and(TimeAuditEntry::query()->withoutGlobalScopes()->where('entity_type', 'PayrollReconciliation')->sole()->action)->toBe('Locked');

    hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH)->assertOk()
        ->assertJsonPath('data.closing_status', 'closed')
        ->assertJsonPath('data.summary.locked', true)
        ->assertJsonPath('data.summary.can_lock', false);
    hcmrApi($this->admin, $this->tenant)->postJson(HCMR_MONTH.'/lock')->assertConflict();
});

test('approved leave is split by kind and paid leave is credited to the payable hours', function (): void {
    [$user, $employee] = hcmrWorker($this->tenant);
    hcmrFullDay($this->tenant, $user, '2026-10-05');
    hcmrLeave($this->tenant, $employee, 'vacation', '2026-10-12', '2026-10-13');
    hcmrLeave($this->tenant, $employee, 'sick', '2026-10-14', '2026-10-15');
    hcmrLeave($this->tenant, $employee, 'unpaid', '2026-10-16', '2026-10-16');
    hcmrLeave($this->tenant, $employee, 'accident', '2026-10-19', '2026-10-19');

    $breakdown = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH)->assertOk()->json('data.employees.0.breakdown');

    expect($breakdown['paid_leave_minutes'])->toBe(2 * 504)
        ->and($breakdown['sick_minutes'])->toBe(2 * 504)
        ->and($breakdown['unpaid_leave_minutes'])->toBe(504)
        ->and($breakdown['accident_minutes'])->toBe(504)
        ->and($breakdown['paid_leave_hours'])->toBe('16.80')
        ->and($breakdown['credited_minutes'])->toBe(5 * 504)
        ->and($breakdown['payable_minutes'])->toBe(495 + 5 * 504)
        ->and($breakdown['balance_minutes'])->toBe($breakdown['payable_minutes'] - $breakdown['target_minutes']);
});

test('overtime follows the overtime rules in tiers and the ordinary hours are what remains', function (): void {
    [$user] = hcmrWorker($this->tenant);
    hcmrPunches($this->tenant, $user, '2026-10-05', [['07:00', 'In'], ['12:00', 'BreakStart'], ['12:30', 'BreakEnd'], ['18:30', 'Out']]);
    hcmrApi($this->admin, $this->tenant)->postJson('/api/v1/hr/overtime-rules', ['code' => 'D1', 'name' => 'Overtime', 'basis' => 'daily', 'threshold_minutes' => 480, 'premium_percent' => '25', 'wage_type_code' => '1500'])->assertCreated();

    $breakdown = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH)->assertOk()->json('data.employees.0.breakdown');

    expect($breakdown['worked_minutes'])->toBe(660)
        ->and($breakdown['overtime_minutes'])->toBe(180)
        ->and($breakdown['ordinary_minutes'])->toBe(480)
        ->and($breakdown['overtime_tiers'])->toHaveCount(1)
        ->and($breakdown['overtime_tiers'][0]['rule_code'])->toBe('D1')
        ->and($breakdown['overtime_tiers'][0]['hours'])->toBe('3.00');
});

test('anomalies are paginated and filtered by severity, code and employee', function (): void {
    [$user, $employee] = hcmrWorker($this->tenant);
    hcmrPunches($this->tenant, $user, '2026-10-06', [['08:00', 'In']]);
    hcmrPunches($this->tenant, $user, '2026-10-07', [['08:00', 'In']]);
    hcmrPunches($this->tenant, $user, '2026-10-08', [['08:00', 'In']]);
    Employee::factory()->create(['tenant_id' => $this->tenant->id, 'user_id' => null, 'position_id' => null, 'job_grade_id' => null, 'equipment_assigned' => [], 'hire_date' => '2020-01-01']);

    $first = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH.'?per_page=2')->assertOk();

    expect($first->json('meta.anomalies'))->toBe(['current_page' => 1, 'per_page' => 2, 'total' => 4, 'last_page' => 2])
        ->and(array_column($first->json('data.anomalies'), 'date'))->toBe(['2026-10-06', '2026-10-07'])
        ->and($first->json('data.summary.blocking_anomalies'))->toBe(3)
        ->and($first->json('data.summary.warning_anomalies'))->toBe(1);

    $second = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH.'?per_page=2&page=2')->assertOk()->json('data.anomalies');
    expect(array_column($second, 'code'))->toBe(['missing_clock_out', 'no_time_account']);

    $warnings = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH.'?severity=warning')->assertOk();
    expect($warnings->json('meta.anomalies.total'))->toBe(1)->and($warnings->json('data.anomalies.0.code'))->toBe('no_time_account');

    $byCode = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH.'?code=missing_clock_out')->assertOk();
    expect($byCode->json('meta.anomalies.total'))->toBe(3)
        ->and($byCode->json('data.anomalies.0'))->toMatchArray(['code' => 'missing_clock_out', 'severity' => 'blocking', 'employee_id' => $employee->id, 'date' => '2026-10-06']);

    $byEmployee = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH.'?employee_id='.$employee->id)->assertOk();
    expect($byEmployee->json('meta.anomalies.total'))->toBe(3);
});

test('leave still pending approval and overlapping leave are blocking anomalies', function (): void {
    [, $employee] = hcmrWorker($this->tenant);
    $pending = hcmrLeave($this->tenant, $employee, 'vacation', '2026-10-12', '2026-10-14', 'pending_approval');
    hcmrLeave($this->tenant, $employee, 'vacation', '2026-10-14', '2026-10-16', 'approved');

    $data = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH)->assertOk()->json('data');
    $byCode = collect($data['anomalies'])->groupBy('code');

    expect($byCode->keys()->all())->toEqualCanonicalizing(['pending_leave_approval', 'leave_overlap'])
        ->and($byCode['pending_leave_approval'][0]['severity'])->toBe('blocking')
        ->and($byCode['pending_leave_approval'][0]['date'])->toBe('2026-10-12')
        ->and($byCode['pending_leave_approval'][0]['details']['request_id'])->toBe($pending->id)
        ->and($byCode['pending_leave_approval'][0]['details']['source'])->toBe('human_resources')
        ->and($byCode['leave_overlap'][0]['date'])->toBe('2026-10-14')
        ->and($data['summary']['can_lock'])->toBeFalse();
});

test('an Italian employee with less than 11 hours of rest between two days gets a blocking rest anomaly', function (): void {
    [$user, $employee] = hcmrWorker($this->tenant, 'IT');
    hcmrPunches($this->tenant, $user, '2026-10-05', [['14:00', 'In'], ['23:00', 'Out']]);
    hcmrPunches($this->tenant, $user, '2026-10-06', [['07:00', 'In'], ['15:00', 'Out']]);

    $data = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH.'?code=daily_rest_violation')->assertOk()->json('data');

    expect($data['employees'][0]['jurisdiction'])->toBe('IT')
        ->and($data['anomalies'])->toHaveCount(1)
        ->and($data['anomalies'][0])->toMatchArray(['code' => 'daily_rest_violation', 'severity' => 'blocking', 'employee_id' => $employee->id, 'date' => '2026-10-06'])
        ->and($data['anomalies'][0]['details']['rest_minutes'])->toBe(480)
        ->and($data['anomalies'][0]['details']['rule'])->toBe('D.Lgs. 66/2003 art. 7');
});

test('a Swiss employee with less than 8 hours of rest gets a blocking rest anomaly', function (): void {
    [$user] = hcmrWorker($this->tenant, 'CH');
    hcmrPunches($this->tenant, $user, '2026-10-05', [['14:00', 'In'], ['23:30', 'Out']]);
    hcmrPunches($this->tenant, $user, '2026-10-06', [['06:00', 'In'], ['10:00', 'Out']]);

    $anomalies = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH.'?code=daily_rest_violation')->assertOk()->json('data.anomalies');

    expect($anomalies)->toHaveCount(1)
        ->and($anomalies[0]['date'])->toBe('2026-10-06')
        ->and($anomalies[0]['details']['rest_minutes'])->toBe(390)
        ->and($anomalies[0]['details']['rule'])->toBe('ArG art. 15a');
});

test('blocking anomalies refuse the lock until they are overridden with an acknowledged reason that reaches the audit', function (): void {
    [$user] = hcmrWorker($this->tenant);
    hcmrPunches($this->tenant, $user, '2026-10-06', [['08:00', 'In']]);
    $lock = fn (array $body = []) => hcmrApi($this->admin, $this->tenant)->postJson(HCMR_MONTH.'/lock', $body);

    $lock()->assertUnprocessable()->assertJsonPath('title', 'Human Resources Rule Violation');
    $lock(['override_reason' => 'The clock-out was forgotten, fixed on paper'])->assertUnprocessable();
    $lock(['acknowledge_blocking_anomalies' => true, 'override_reason' => 'short'])->assertUnprocessable();
    $lock(['acknowledge_blocking_anomalies' => true])->assertUnprocessable();
    expect(TimePeriodClosing::query()->withoutGlobalScopes()->count())->toBe(0);

    $response = $lock(['acknowledge_blocking_anomalies' => true, 'override_reason' => 'The clock-out was forgotten, fixed on paper'])->assertCreated()
        ->assertJsonPath('data.overridden', true)
        ->assertJsonPath('data.blocking_anomalies', 1)
        ->assertJsonPath('data.override_reason', 'The clock-out was forgotten, fixed on paper');

    $audit = TimeAuditEntry::query()->withoutGlobalScopes()->where('entity_type', 'PayrollReconciliation')->sole();
    $closing = TimePeriodClosing::query()->withoutGlobalScopes()->sole();
    $snapshot = PayrollReconciliation::query()->withoutGlobalScopes()->sole();

    expect($audit->action)->toBe('LockedWithOverride')
        ->and($audit->reason)->toBe('The clock-out was forgotten, fixed on paper')
        ->and($audit->entity_id)->toBe($response->json('data.id'))
        ->and($closing->isClosed())->toBeTrue()
        ->and($closing->summary['reconciliation']['overridden'])->toBeTrue()
        ->and($snapshot->anomalies[0]['code'])->toBe('missing_clock_out')
        ->and($snapshot->blocking_count)->toBe(1);
});

test('the export needs a locked month and every format is built from the snapshot', function (): void {
    [$chUser] = hcmrWorker($this->tenant, 'CH');
    [$itUser] = hcmrWorker($this->tenant, 'IT');
    hcmrFullDay($this->tenant, $chUser, '2026-10-05');
    hcmrPunches($this->tenant, $itUser, '2026-10-05', [['08:00', 'In'], ['16:00', 'Out']]);
    $export = fn (string $query) => hcmrApi($this->admin, $this->tenant)->get(HCMR_MONTH.'/export?'.$query, ['Accept' => '*/*']);

    $export('format=lul_json')->assertConflict();
    hcmrApi($this->admin, $this->tenant)->postJson(HCMR_MONTH.'/lock')->assertCreated();

    $json = $export('format=lul_json')->assertOk();
    $document = json_decode($json->getContent(), true, flags: JSON_THROW_ON_ERROR);
    expect($json->headers->get('Content-Type'))->toContain('application/json')
        ->and($json->headers->get('Content-Disposition'))->toContain('lul_attendance_2026-10.json')
        ->and($document['schema'])->toBe('fatturafacile.hr.lul-attendance')
        ->and($document['period'])->toBe(['year' => 2026, 'month' => 10, 'from' => '2026-10-01', 'to' => '2026-10-31'])
        ->and($document['employees'])->toHaveCount(1)
        ->and($document['employees'][0]['jurisdiction'])->toBe('IT')
        ->and($document['employees'][0]['payable_hours']['worked_minutes'])->toBe(480)
        ->and($document['totals']['worked_minutes'])->toBe(480)
        ->and($document['reconciliation']['overridden'])->toBeFalse();

    $all = json_decode($export('format=lul_json&jurisdiction=all')->getContent(), true, flags: JSON_THROW_ON_ERROR);
    expect($all['employees'])->toHaveCount(2)->and($all['totals']['worked_minutes'])->toBe(480 + 495);

    $csv = $export('format=lul_csv')->assertOk();
    expect($csv->headers->get('Content-Type'))->toContain('text/csv')
        ->and($csv->getContent())->toStartWith('matricola;cognome;nome;data;')
        ->and($csv->getContent())->toContain('05/10/2026');

    libxml_use_internal_errors(true);
    $xml = $export('format=lul_xml')->assertOk();
    $dom = new DOMDocument;
    expect($dom->loadXML($xml->getContent()))->toBeTrue()
        ->and($dom->schemaValidate(base_path('modules/18_HumanResources/resources/schemas/LulAttendance.xsd')))->toBeTrue()
        ->and($dom->getElementsByTagNameNS('urn:fatturafacile:hr:lul-attendance:1.0', 'Employee'))->toHaveCount(1);

    $elm = $export('format=swissdec_elm')->assertOk();
    $elmDom = new DOMDocument;
    expect($elm->headers->get('X-Swissdec-Certified'))->toBe('false')
        ->and($elmDom->loadXML($elm->getContent()))->toBeTrue()
        ->and($elmDom->documentElement->localName)->toBe('SalaryDeclaration')
        ->and($elmDom->getElementsByTagNameNS('*', 'Person'))->toHaveCount(1)
        ->and($elmDom->getElementsByTagNameNS('*', 'x-AttendanceSummary')->item(0)->getElementsByTagNameNS('*', 'WorkedMinutes')->item(0)->textContent)->toBe('495')
        ->and($elmDom->getElementsByTagNameNS('*', 'AccountingPeriod')->item(0)->textContent)->toBe('2026');
});

test('relocking a reopened month supersedes the earlier snapshot', function (): void {
    [$user] = hcmrWorker($this->tenant);
    hcmrFullDay($this->tenant, $user, '2026-10-05');

    hcmrApi($this->admin, $this->tenant)->postJson(HCMR_MONTH.'/lock')->assertCreated();
    $closing = TimePeriodClosing::query()->withoutGlobalScopes()->sole();
    hcmrApi($this->admin, $this->tenant)->postJson("/api/v1/hr/time-closings/{$closing->id}/reopen", ['reason' => 'Late correction'])->assertOk();
    hcmrApi($this->admin, $this->tenant)->get(HCMR_MONTH.'/export?format=lul_json', ['Accept' => '*/*'])->assertConflict();
    hcmrApi($this->admin, $this->tenant)->postJson(HCMR_MONTH.'/lock')->assertCreated();

    $statuses = PayrollReconciliation::query()->withoutGlobalScopes()->orderBy('locked_at')->orderBy('created_at')->pluck('status')->all();
    expect($statuses)->toHaveCount(2)->and(array_count_values($statuses))->toEqual(['superseded' => 1, 'active' => 1]);
    hcmrApi($this->admin, $this->tenant)->get(HCMR_MONTH.'/export?format=lul_json&jurisdiction=all', ['Accept' => '*/*'])->assertOk();
});

test('the reconciliation, the lock and the export never cross tenants', function (): void {
    [$user] = hcmrWorker($this->tenant);
    hcmrPunches($this->tenant, $user, '2026-10-06', [['08:00', 'In']]);

    $mine = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH)->assertOk();
    $theirs = hcmrApi($this->otherAdmin, $this->other)->getJson(HCMR_MONTH)->assertOk();

    expect($mine->json('data.summary.blocking_anomalies'))->toBe(1)
        ->and($theirs->json('data.summary.employees'))->toBe(0)
        ->and($theirs->json('data.anomalies'))->toBe([])
        ->and($theirs->json('data.totals.worked_minutes'))->toBe(0);

    hcmrApi($this->otherAdmin, $this->other)->postJson(HCMR_MONTH.'/lock')->assertCreated();
    expect(hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH)->json('data.closing_status'))->toBe('open');
    hcmrApi($this->admin, $this->tenant)->get(HCMR_MONTH.'/export?format=lul_json', ['Accept' => '*/*'])->assertConflict();
    hcmrApi($this->admin, $this->tenant)->postJson(HCMR_MONTH.'/lock')->assertUnprocessable();

    $foreign = hcmrApi($this->admin, $this->tenant)->getJson(HCMR_MONTH.'?employee_id='.Str::uuid())->assertOk();
    expect($foreign->json('meta.anomalies.total'))->toBe(0);
});

test('the month, the filters and the export format are validated', function (): void {
    $api = fn () => hcmrApi($this->admin, $this->tenant);

    $api()->getJson('/api/v1/hr/payroll-reconciliation/2026/13')->assertUnprocessable()->assertJsonValidationErrors('month');
    $api()->getJson('/api/v1/hr/payroll-reconciliation/1999/10')->assertUnprocessable()->assertJsonValidationErrors('year');
    $api()->getJson(HCMR_MONTH.'?severity=fatal&code=nope&employee_id=1&per_page=0')->assertUnprocessable()->assertJsonValidationErrors(['severity', 'code', 'employee_id', 'per_page']);
    $api()->postJson('/api/v1/hr/payroll-reconciliation/2026/0/lock')->assertUnprocessable()->assertJsonValidationErrors('month');
    $api()->postJson(HCMR_MONTH.'/lock', ['override_reason' => ['x'], 'acknowledge_blocking_anomalies' => 'maybe'])->assertUnprocessable()->assertJsonValidationErrors(['override_reason', 'acknowledge_blocking_anomalies']);
    $api()->getJson(HCMR_MONTH.'/export')->assertUnprocessable()->assertJsonValidationErrors('format');
    $api()->getJson(HCMR_MONTH.'/export?format=pdf&jurisdiction=FR')->assertUnprocessable()->assertJsonValidationErrors(['format', 'jurisdiction']);
});

test('only the HR roles reach the reconciliation', function (): void {
    $member = hcmrMember($this->tenant, 'member');
    $hr = hcmrMember($this->tenant, 'hr');

    hcmrApi($member, $this->tenant)->getJson(HCMR_MONTH)->assertForbidden();
    hcmrApi($member, $this->tenant)->postJson(HCMR_MONTH.'/lock')->assertForbidden();
    hcmrApi($member, $this->tenant)->getJson(HCMR_MONTH.'/export?format=lul_json')->assertForbidden();
    hcmrApi($hr, $this->tenant)->getJson(HCMR_MONTH)->assertOk();
});

test('an anonymous caller is refused', function (): void {
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->getJson(HCMR_MONTH)->assertUnauthorized();
    $this->withHeader('X-Tenant-Id', $this->tenant->id)->postJson(HCMR_MONTH.'/lock')->assertUnauthorized();
});
