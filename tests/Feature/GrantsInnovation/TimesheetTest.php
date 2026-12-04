<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;

require_once __DIR__.'/GrantsSupport.php';

uses(RefreshDatabase::class);

/**
 * @param  array<string, mixed>  $overrides
 */
function grBook(object $test, string $projectId, string $employeeId, array $overrides = []): TestResponse
{
    return $test->postJson(GR_API.'/timesheets', grTimesheetPayload($projectId, $employeeId, $overrides));
}

test('the hourly cost is the payroll cost over the worked hours and the eligible cost follows the hours', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'granting_authority' => 'MIMIT']);

    $sheet = grBook($this, $project['id'], (string) Str::uuid(), ['hours_logged' => 80])->assertCreated()->json('data');

    // (3000 + 900 + TFR 222.22 + 13th month 250) / 160 h
    expect($sheet['actual_hourly_employer_cost'])->toEqual(27.3264)
        ->and($sheet['applied_hourly_rate'])->toEqual(27.3264)
        ->and($sheet['total_eligible_cost'])->toEqual(2186.11)
        ->and($sheet['innosuisse_max_hourly_cap'])->toBeNull()
        ->and($sheet['double_dipping_verified'])->toBeTrue()
        ->and($sheet['status'])->toBe('draft')
        ->and($sheet['cost_breakdown'])->toMatchArray(['gross_salary' => 3000, 'social_contributions' => 900, 'tfr_accrual' => 222.22, 'extra_month_accruals' => 250, 'total_cost' => 4372.22, 'worked_hours' => 160]);
});

test('the accruals of the payroll can replace the default TFR and 13th month figures', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);

    $sheet = grBook($this, $project['id'], (string) Str::uuid(), ['hours_logged' => 10, 'tfr_accrual' => 200, 'extra_month_accruals' => 500])->assertCreated()->json('data');

    expect($sheet['actual_hourly_employer_cost'])->toEqual(28.75)->and($sheet['cost_breakdown']['total_cost'])->toEqual(4600);
});

test('without a payslip or figures of the payroll the hours cannot be costed', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);

    grBook($this, $project['id'], (string) Str::uuid(), ['gross_salary' => null, 'social_contributions' => null])->assertUnprocessable()->assertJsonPath('code', 'payroll_cost_missing');
    grBook($this, $project['id'], (string) Str::uuid(), ['worked_hours' => null])->assertUnprocessable()->assertJsonPath('code', 'worked_hours_missing');
});

test('the Innosuisse in-kind hours are capped by the role category and need one', function (): void {
    grSetUp($this);
    $project = grSwissProject($this);
    $employee = (string) Str::uuid();
    $payload = ['contribution_type' => 'Innosuisse_InKind_CH', 'gross_salary' => 14000, 'social_contributions' => 3500, 'hours_logged' => 80];

    grBook($this, $project['id'], $employee, $payload)->assertUnprocessable()->assertJsonPath('code', 'role_category_required');

    $sheet = grBook($this, $project['id'], $employee, $payload + ['role_category' => 'researcher'])->assertCreated()->json('data');

    expect($sheet['actual_hourly_employer_cost'])->toBeGreaterThan(110)
        ->and($sheet['innosuisse_max_hourly_cap'])->toEqual(110)
        ->and($sheet['applied_hourly_rate'])->toEqual(110)
        ->and($sheet['total_eligible_cost'])->toEqual(8800);

    // Below the cap the real cost applies.
    $cheap = grBook($this, $project['id'], (string) Str::uuid(), ['contribution_type' => 'Innosuisse_InKind_CH', 'role_category' => 'technician', 'gross_salary' => 4000, 'social_contributions' => 1000, 'hours_logged' => 10])
        ->assertCreated()->json('data');
    expect($cheap['applied_hourly_rate'])->toEqual($cheap['actual_hourly_employer_cost'])->and($cheap['innosuisse_max_hourly_cap'])->toEqual(80);
});

test('the contribution type must fit the project type', function (): void {
    grSetUp($this);
    $swiss = grSwissProject($this);
    $rd = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);

    grBook($this, $swiss['id'], (string) Str::uuid(), ['contribution_type' => 'RD_IT'])->assertUnprocessable()->assertJsonPath('code', 'contribution_type_mismatch');
    grBook($this, $rd['id'], (string) Str::uuid(), ['contribution_type' => 'Innosuisse_InKind_CH', 'role_category' => 'researcher'])->assertUnprocessable()->assertJsonPath('code', 'contribution_type_mismatch');
});

test('the hours of an employee over all the projects of a month can never exceed the worked hours', function (): void {
    grSetUp($this);
    $first = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-1']);
    $second = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-2']);
    $employee = (string) Str::uuid();

    grBook($this, $first['id'], $employee, ['hours_logged' => 100])->assertCreated();

    $refused = grBook($this, $second['id'], $employee, ['hours_logged' => 70])->assertUnprocessable()
        ->assertJsonPath('code', 'double_dipping_exceeded')
        ->assertJsonPath('context.remaining', 60)
        ->assertJsonPath('detail', 'Double funding: 100 h already booked + 70 h exceed the 160 h worked (60 h left).');
    expect($refused->json('context.logged'))->toEqual(100);

    // The full 100 percent is allowed, another employee or another month is a different budget of hours.
    grBook($this, $second['id'], $employee, ['hours_logged' => 60])->assertCreated();
    grBook($this, $second['id'], (string) Str::uuid(), ['hours_logged' => 160])->assertCreated();
    grBook($this, $second['id'], $employee, ['hours_logged' => 150, 'period_month' => 2])->assertCreated();
    expect(DB::table('grants_rd_innosuisse_timesheets')->count())->toBe(4);
});

test('changing the hours of a sheet counts the other sheets only', function (): void {
    grSetUp($this);
    $first = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-1']);
    $second = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-2']);
    $employee = grEmployeeFor($this, $this->actor);

    $a = grBook($this, $first['id'], $employee, ['hours_logged' => 100])->json('data');
    grBook($this, $second['id'], $employee, ['hours_logged' => 60])->assertCreated();

    // 100 -> 100 again is fine (the sheet itself is not counted twice), 100 -> 101 would exceed 160 with the 60 of the other project.
    $this->putJson(GR_API.'/timesheets/'.$a['id'], grTimesheetPayload($first['id'], $employee, ['hours_logged' => 100]))->assertOk();
    $this->putJson(GR_API.'/timesheets/'.$a['id'], grTimesheetPayload($first['id'], $employee, ['hours_logged' => 101]))->assertUnprocessable()->assertJsonPath('code', 'double_dipping_exceeded');
    $this->putJson(GR_API.'/timesheets/'.$a['id'], grTimesheetPayload($first['id'], $employee, ['hours_logged' => 40]))->assertOk()->assertJsonPath('data.hours_logged', 40);

    // Booking the same month of the same employee on the same project and type again updates the sheet.
    grBook($this, $first['id'], $employee, ['hours_logged' => 50])->assertCreated();
    expect(DB::table('grants_rd_innosuisse_timesheets')->where('project_id', $first['id'])->count())->toBe(1);
});

test('without the strict lock an over-booked sheet is stored as not verified and cannot be submitted', function (): void {
    grSetUp($this);
    $first = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-1']);
    $second = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-2', 'double_dipping_strict_lock' => false]);
    $employee = (string) Str::uuid();

    grBook($this, $first['id'], $employee, ['hours_logged' => 100])->assertCreated();
    $sheet = grBook($this, $second['id'], $employee, ['hours_logged' => 70])->assertCreated()->assertJsonPath('data.double_dipping_verified', false)->json('data');

    $this->postJson(GR_API.'/timesheets/'.$sheet['id'].'/submit')->assertUnprocessable()->assertJsonPath('code', 'double_dipping_exceeded');
});

test('the dual signature goes from draft to signed to certified and locks the sheet', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);
    $employee = grEmployeeFor($this, $this->actor);
    $sheet = grBook($this, $project['id'], $employee, ['hours_logged' => 80])->json('data');
    $path = GR_API.'/timesheets/'.$sheet['id'];

    $this->postJson($path.'/sign', ['role' => 'researcher'])->assertUnprocessable()->assertJsonPath('code', 'timesheet_not_submitted');
    $this->postJson($path.'/certify')->assertUnprocessable()->assertJsonPath('code', 'timesheet_not_signed');
    $this->postJson($path.'/submit')->assertOk()->assertJsonPath('data.status', 'submitted');
    $this->postJson($path.'/submit')->assertUnprocessable()->assertJsonPath('code', 'timesheet_not_draft');
    $this->postJson($path.'/sign', ['role' => 'pm'])->assertUnprocessable()->assertJsonPath('code', 'researcher_signature_required');
    $this->postJson($path.'/sign', ['role' => 'other'])->assertUnprocessable()->assertJsonValidationErrors(['role']);

    $researcher = $this->postJson($path.'/sign', ['role' => 'researcher'])->assertOk()->json('data');
    expect($researcher['status'])->toBe('submitted')->and($researcher['researcher_signed_at'])->not->toBeNull()->and($researcher['researcher_signature_hash'])->toHaveLength(64)
        ->and($researcher['pm_signed_at'])->toBeNull();

    $this->postJson($path.'/sign', ['role' => 'researcher'])->assertUnprocessable()->assertJsonPath('code', 'already_signed');

    // The researcher cannot countersign as manager (four eyes), and the manager must be a different user.
    $this->postJson($path.'/sign', ['role' => 'pm'])->assertForbidden()->assertJsonPath('code', 'four_eyes_violation');
    grActAsManager($this);

    $signed = $this->postJson($path.'/sign', ['role' => 'pm'])->assertOk()->json('data');
    expect($signed['status'])->toBe('signed')->and($signed['pm_signature_hash'])->toHaveLength(64)->and($signed['pm_signature_hash'])->not->toBe($signed['researcher_signature_hash']);

    $this->postJson($path.'/sign', ['role' => 'pm'])->assertUnprocessable()->assertJsonPath('code', 'already_signed');
    $this->putJson($path, grTimesheetPayload($project['id'], $sheet['employee_id'], ['hours_logged' => 10]))->assertUnprocessable()->assertJsonPath('code', 'timesheet_locked');
    $this->deleteJson($path)->assertUnprocessable()->assertJsonPath('code', 'timesheet_locked');
    $this->postJson($path.'/certify')->assertOk()->assertJsonPath('data.status', 'certified');
});

test('a signed sheet altered behind the application cannot be certified', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);
    $sheet = grBook($this, $project['id'], grEmployeeFor($this, $this->actor), ['hours_logged' => 80])->json('data');
    $path = GR_API.'/timesheets/'.$sheet['id'];

    $this->postJson($path.'/submit')->assertOk();
    $this->postJson($path.'/sign', ['role' => 'researcher'])->assertOk();
    grActAsManager($this);
    $this->postJson($path.'/sign', ['role' => 'pm'])->assertOk();

    DB::table('grants_rd_innosuisse_timesheets')->where('id', $sheet['id'])->update(['hours_logged' => 150]);

    $this->postJson($path.'/certify')->assertUnprocessable()->assertJsonPath('code', 'signature_integrity_failed');
});

test('signing is blocked when the other projects of the employee over-book the month', function (): void {
    grSetUp($this);
    $first = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-1']);
    $second = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-2']);
    $employee = grEmployeeFor($this, $this->actor);

    $a = grBook($this, $first['id'], $employee, ['hours_logged' => 100])->json('data');
    $this->postJson(GR_API.'/timesheets/'.$a['id'].'/submit')->assertOk();
    grBook($this, $second['id'], $employee, ['hours_logged' => 60])->assertCreated();

    // A booking made behind the application takes the month over 100 percent.
    DB::table('grants_rd_innosuisse_timesheets')->where('project_id', $second['id'])->update(['hours_logged' => 90]);

    $this->postJson(GR_API.'/timesheets/'.$a['id'].'/sign', ['role' => 'researcher'])->assertUnprocessable()->assertJsonPath('code', 'double_dipping_exceeded');
});

test('the matrix of a month shows the attendance used on all the projects, the cap and the hours left', function (): void {
    grSetUp($this);
    $first = grSwissProject($this, ['code' => 'INN-1']);
    $second = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'RD-2']);
    $employee = (string) Str::uuid();

    grBook($this, $first['id'], $employee, ['contribution_type' => 'Innosuisse_InKind_CH', 'role_category' => 'researcher', 'gross_salary' => 14000, 'social_contributions' => 3500, 'hours_logged' => 80]);
    grBook($this, $second['id'], $employee, ['hours_logged' => 40]);

    $rows = $this->getJson(GR_API.'/timesheets/matrix?project_id='.$first['id'].'&year=2027&month=1')->assertOk()->json('data');

    expect($rows)->toHaveCount(1)
        ->and($rows[0]['employee_id'])->toBe($employee)
        ->and($rows[0]['hours_logged'])->toEqual(80)
        ->and($rows[0]['hours_all_projects'])->toEqual(120)
        ->and($rows[0]['worked_hours'])->toEqual(160)
        ->and($rows[0]['remaining_hours'])->toEqual(40)
        ->and($rows[0]['attendance_pct'])->toEqual(75)
        ->and($rows[0]['cap_applied'])->toBeTrue()
        ->and($rows[0]['innosuisse_max_hourly_cap'])->toEqual(110)
        ->and($rows[0]['applied_hourly_rate'])->toEqual(110);

    $this->getJson(GR_API.'/timesheets/matrix?project_id='.$first['id'].'&year=2027')->assertUnprocessable()->assertJsonValidationErrors(['month']);

    $balance = $this->getJson(GR_API.'/projects/'.$first['id'].'/balance')->json('data');
    expect($balance['in_kind_booked'])->toEqual(8800)->and($balance['in_kind_balance'])->toEqual(91200);
});

test('the timesheets are listed with filters and an unsigned one is deleted', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);
    $employee = (string) Str::uuid();
    $a = grBook($this, $project['id'], $employee, ['hours_logged' => 10, 'period_month' => 1])->json('data');
    grBook($this, $project['id'], $employee, ['hours_logged' => 10, 'period_month' => 2]);

    expect($this->getJson(GR_API.'/timesheets')->json('data'))->toHaveCount(2)
        ->and($this->getJson(GR_API.'/timesheets?period_month=2')->json('data'))->toHaveCount(1)
        ->and($this->getJson(GR_API.'/timesheets?employee_id='.$employee.'&status=draft')->json('data'))->toHaveCount(2);

    $this->getJson(GR_API.'/timesheets/'.$a['id'])->assertOk()->assertJsonPath('data.hours_logged', 10);
    $this->deleteJson(GR_API.'/timesheets/'.$a['id'])->assertOk();
    $this->getJson(GR_API.'/timesheets/'.$a['id'])->assertNotFound()->assertJsonPath('code', 'timesheet_not_found');
});

test('the timesheets of another company are not visible and not counted against the attendance', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);
    $employee = (string) Str::uuid();
    $sheet = grBook($this, $project['id'], $employee, ['hours_logged' => 150])->json('data');

    treasuryActor($this, 'accountant', $this->otherTenant);
    $foreign = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'code' => 'FOREIGN']);

    $this->getJson(GR_API.'/timesheets/'.$sheet['id'])->assertNotFound();
    // The same employee id in another company is another budget of hours.
    grBook($this, $foreign['id'], $employee, ['hours_logged' => 150])->assertCreated();
});

test('the researcher signature is bound to the user linked to the employee', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);
    $unlinked = grBook($this, $project['id'], (string) Str::uuid(), ['hours_logged' => 10])->json('data');
    $linked = grBook($this, $project['id'], grEmployeeFor($this, $this->actor), ['hours_logged' => 10, 'period_month' => 2])->json('data');

    foreach ([$unlinked, $linked] as $sheet) {
        $this->postJson(GR_API.'/timesheets/'.$sheet['id'].'/submit')->assertOk();
    }

    $this->postJson(GR_API.'/timesheets/'.$unlinked['id'].'/sign', ['role' => 'researcher'])->assertForbidden()->assertJsonPath('code', 'signer_not_employee');

    grActAsManager($this);
    $this->postJson(GR_API.'/timesheets/'.$linked['id'].'/sign', ['role' => 'researcher'])->assertForbidden()->assertJsonPath('code', 'signer_not_employee');
});

test('the manager signature must come from the project manager named on the project', function (): void {
    grSetUp($this);
    $manager = treasuryActor($this, 'accountant');
    $other = treasuryActor($this, 'accountant');
    treasuryActAs($this, $this->actor);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null, 'project_manager_user_id' => $manager->id]);
    $sheet = grBook($this, $project['id'], grEmployeeFor($this, $this->actor), ['hours_logged' => 10])->json('data');
    $path = GR_API.'/timesheets/'.$sheet['id'];

    $this->postJson($path.'/submit')->assertOk();
    $this->postJson($path.'/sign', ['role' => 'researcher'])->assertOk();

    treasuryActAs($this, $other);
    $this->postJson($path.'/sign', ['role' => 'pm'])->assertForbidden()->assertJsonPath('code', 'signer_not_project_manager');

    treasuryActAs($this, $manager);
    $this->postJson($path.'/sign', ['role' => 'pm'])->assertOk()->assertJsonPath('data.status', 'signed');
});

test('the Innosuisse export counts only the signed and intact timesheets with the milestones and the partner payments', function (): void {
    grSetUp($this);
    $project = grSwissProject($this);
    $path = GR_API.'/projects/'.$project['id'];
    $employee = grEmployeeFor($this, $this->actor);

    $signed = grBook($this, $project['id'], $employee, ['hours_logged' => 80, 'role_category' => 'researcher', 'contribution_type' => 'Innosuisse_InKind_CH'])->assertCreated()->json('data');
    $draft = grBook($this, $project['id'], $employee, ['hours_logged' => 20, 'period_month' => 2, 'role_category' => 'researcher', 'contribution_type' => 'Innosuisse_InKind_CH'])->assertCreated()->json('data');
    $this->postJson(GR_API.'/timesheets/'.$signed['id'].'/submit')->assertOk();
    $this->postJson(GR_API.'/timesheets/'.$signed['id'].'/sign', ['role' => 'researcher'])->assertOk();
    grActAsManager($this);
    $this->postJson(GR_API.'/timesheets/'.$signed['id'].'/sign', ['role' => 'pm'])->assertOk();
    $this->postJson($path.'/milestones', ['code' => 'M1', 'title' => 'Prototype', 'due_date' => '2027-06-30', 'cash_budget' => 20000])->assertCreated();
    $this->postJson($path.'/partner-payments', ['partner_code' => 'ETH', 'invoice_ref' => 'ETH-1', 'amount' => 12000, 'paid_at' => '2027-03-01'])->assertCreated();

    $data = $this->getJson($path.'/innosuisse-export')->assertOk()->json('data');

    expect($data['personnel'])->toHaveCount(1)
        ->and($data['personnel'][0]['timesheet_id'])->toBe($signed['id'])
        ->and($data['personnel'][0]['researcher_signature'])->toHaveLength(64)
        ->and($data['excluded_timesheets'])->toBe(1)
        ->and($data['totals']['hours'])->toEqual(80)
        ->and($data['totals']['cash_paid_to_partners'])->toEqual(12000)
        ->and($data['totals']['total_eligible_cost'])->toEqual($data['totals']['eligible_personnel_cost'] + 12000)
        ->and($data['totals']['by_month'][0]['key'])->toBe('2027-01')
        ->and($data['milestones'])->toHaveCount(1)
        ->and($data['project']['portal_reference'])->toBe('INNOLINK-5521');

    $csv = $this->get($path.'/innosuisse-export?format=csv')->assertOk();
    expect($csv->headers->get('Content-Type'))->toContain('text/csv')
        ->and($csv->getContent())->toStartWith("\u{FEFF}section;reference")
        ->and($csv->getContent())->toContain('total_eligible')->and($csv->getContent())->toContain($signed['id'])->not->toContain($draft['id']);
});

test('the Innosuisse export is refused for another scheme', function (): void {
    grSetUp($this);
    $project = grProject($this, ['project_type' => 'RdTaxCredit_IT', 'cup_code' => null]);

    $this->getJson(GR_API.'/projects/'.$project['id'].'/innosuisse-export')->assertUnprocessable()->assertJsonPath('code', 'export_not_innosuisse');
});
