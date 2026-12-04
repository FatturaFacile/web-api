<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeEmergencyContact;
use Modules\HumanResources\Models\EmployeeLifecycleEvent;
use Modules\HumanResources\Models\EmploymentContract;
use Modules\HumanResources\Models\HrDeadlineAlert;
use Modules\Payroll\Models\PayrollEmployeeProfile;
use Modules\Payroll\Services\EmployeeDataFactory;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake(config('filesystems.private_disk', config('filesystems.default', 'local')));
    $this->travelTo('2026-11-06 10:00:00');

    $this->tenant = Tenant::create(['name' => 'Master SA', 'legal_name' => 'Master SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->other = Tenant::create(['name' => 'Altra SA', 'legal_name' => 'Altra SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->hr = mdUser($this->tenant, 'hr');
    $this->member = mdUser($this->tenant, 'member');
    $this->strangerHr = mdUser($this->other, 'hr');
    $this->employee = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id]);
});

function mdUser(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.ch', 'password' => bcrypt('secret123'), 'locale' => 'it']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function mdApi(User $user, ?Tenant $tenant = null)
{
    Sanctum::actingAs($user);

    return test()->withHeader('X-Tenant-Id', (string) ($tenant ?? test()->tenant)->id);
}

function mdContract(array $overrides = []): array
{
    return mdApi(test()->hr)->postJson('/api/v1/hr/employees/'.test()->employee->id.'/contracts', [
        'contract_type' => 'permanent', 'job_title' => 'Developer', 'start_date' => '2026-01-01', 'weekly_hours' => '42', 'base_annual_salary' => '90000.00', ...$overrides,
    ])->assertCreated()->json('data');
}

test('emergency contacts are a tenant scoped list ordered by priority', function (): void {
    $base = "/api/v1/hr/employees/{$this->employee->id}/emergency-contacts";
    $first = mdApi($this->hr)->postJson($base, ['name' => 'Anna Rossi', 'relationship' => 'spouse', 'phone' => '+41 79 111 22 33'])->assertCreated()->assertJsonPath('data.priority', 1)->json('data.id');
    mdApi($this->hr)->postJson($base, ['name' => 'Luca Rossi', 'relationship' => 'brother', 'phone' => '+39 333 1234567', 'priority' => 2])->assertCreated();
    mdApi($this->hr)->putJson("{$base}/{$first}", ['phone' => '+41 79 999 00 11'])->assertOk()->assertJsonPath('data.phone', '+41 79 999 00 11');

    mdApi($this->hr)->getJson($base)->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.name', 'Anna Rossi')->assertJsonPath('data.1.name', 'Luca Rossi');
    expect(DB::table('hr_employee_emergency_contacts')->where('id', $first)->value('phone'))->not->toBe('+41 79 999 00 11');

    mdApi($this->hr)->postJson($base, ['name' => 'No phone'])->assertUnprocessable()->assertJsonValidationErrors('phone');
    mdApi($this->hr)->deleteJson("{$base}/{$first}")->assertOk();
    mdApi($this->hr)->getJson($base)->assertJsonCount(1, 'data');
});

test('emergency contacts and permits are refused to plain members and other tenants', function (): void {
    $contact = EmployeeEmergencyContact::create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->employee->id, 'name' => 'Anna', 'phone' => '1']);

    mdApi($this->member)->getJson("/api/v1/hr/employees/{$this->employee->id}/emergency-contacts")->assertForbidden();
    mdApi($this->member)->postJson("/api/v1/hr/employees/{$this->employee->id}/suspend", ['reason' => 'x y z'])->assertForbidden();
    mdApi($this->strangerHr, $this->other)->getJson("/api/v1/hr/employees/{$this->employee->id}/emergency-contacts")->assertNotFound();
    mdApi($this->strangerHr, $this->other)->deleteJson("/api/v1/hr/employees/{$this->employee->id}/emergency-contacts/{$contact->id}")->assertNotFound();
    mdApi($this->strangerHr, $this->other)->postJson("/api/v1/hr/employees/{$this->employee->id}/residence-permits", ['permit_type' => 'employment', 'issued_on' => '2026-01-01', 'expires_on' => '2027-01-01'])->assertNotFound();
});

test('the legacy emergency contact json is copied into the table by the migration without losing anything', function (): void {
    $withObject = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id, 'emergency_contact' => ['name' => 'Maria Verdi', 'relationship' => 'mother', 'phone' => '+39 02 1234', 'email' => 'maria@example.it', 'blood_group' => '0+']]);
    $withList = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id, 'emergency_contact' => [['name' => 'A', 'phone' => '1'], ['name' => 'B', 'phone' => '2']]]);
    $already = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id, 'emergency_contact' => ['name' => 'Old', 'phone' => '9']]);
    EmployeeEmergencyContact::create(['tenant_id' => $this->tenant->id, 'employee_id' => $already->id, 'name' => 'Kept', 'phone' => '8']);
    DB::table('hr_employee_emergency_contacts')->whereIn('employee_id', [$withObject->id, $withList->id])->delete();

    $migration = require base_path('database/migrations/2028_02_02_000501_add_hcm_master_data_to_employees_contracts_and_documents.php');
    (fn () => $this->copyEmergencyContacts())->call($migration);
    (fn () => $this->copyEmergencyContacts())->call($migration);

    $copied = EmployeeEmergencyContact::withoutGlobalScopes()->where('employee_id', $withObject->id)->get();

    expect($copied)->toHaveCount(1)
        ->and($copied[0]->name)->toBe('Maria Verdi')->and($copied[0]->phone)->toBe('+39 02 1234')->and($copied[0]->email)->toBe('maria@example.it')
        ->and($copied[0]->notes)->toContain('blood_group')
        ->and(EmployeeEmergencyContact::withoutGlobalScopes()->where('employee_id', $withList->id)->orderBy('priority')->pluck('name')->all())->toBe(['A', 'B'])
        ->and(EmployeeEmergencyContact::withoutGlobalScopes()->where('employee_id', $already->id)->pluck('name')->all())->toBe(['Kept'])
        ->and($withObject->refresh()->emergency_contact['name'])->toBe('Maria Verdi');
});

test('residence permits of non-EU employees are recorded with dates, renewal and an encrypted number', function (): void {
    $base = "/api/v1/hr/employees/{$this->employee->id}/residence-permits";

    mdApi($this->hr)->postJson($base, ['permit_type' => 'employment'])->assertUnprocessable()->assertJsonValidationErrors(['issued_on', 'expires_on']);
    mdApi($this->hr)->postJson($base, ['permit_type' => 'employment', 'issued_on' => '2026-05-01', 'expires_on' => '2026-04-01'])->assertUnprocessable()->assertJsonValidationErrors('expires_on');
    mdApi($this->hr)->postJson($base, ['permit_type' => 'visa'])->assertUnprocessable()->assertJsonValidationErrors('permit_type');

    $id = mdApi($this->hr)->postJson($base, ['permit_type' => 'eu_blue_card', 'permit_number' => 'IT-123456', 'issued_on' => '2025-01-10', 'expires_on' => '2027-01-09'])
        ->assertCreated()->assertJsonPath('data.permit_number', 'IT-123456')->assertJsonPath('data.is_expired', false)->json('data.id');
    mdApi($this->hr)->postJson($base, ['permit_type' => 'eu_long_term'])->assertCreated();

    mdApi($this->hr)->putJson("{$base}/{$id}", ['renewal_requested' => true])->assertUnprocessable()->assertJsonValidationErrors('renewal_requested_on');
    mdApi($this->hr)->putJson("{$base}/{$id}", ['renewal_requested' => true, 'renewal_requested_on' => '2026-10-01'])->assertOk()->assertJsonPath('data.renewal_requested', true);
    expect(DB::table('hr_employee_residence_permits')->where('id', $id)->value('permit_number'))->not->toBe('IT-123456');
});

test('an EU, EEA or Swiss citizen gets no residence permit and the flag is exposed on the employee', function (): void {
    mdApi($this->hr)->putJson("/api/v1/hr/employees/{$this->employee->id}", ['is_eu_eea_ch_citizen' => true])->assertOk()->assertJsonPath('data.is_eu_eea_ch_citizen', true);

    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/residence-permits", ['permit_type' => 'employment', 'issued_on' => '2026-01-01', 'expires_on' => '2027-01-01'])->assertUnprocessable();
});

test('the employee view reads contacts, permits and the Swiss permit of the payroll profile through', function (): void {
    EmployeeEmergencyContact::create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->employee->id, 'name' => 'Anna', 'phone' => '1']);
    PayrollEmployeeProfile::factory()->create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->employee->id, 'swiss_permit_type' => 'B', 'swiss_permit_valid_until' => '2027-03-31']);

    $data = mdApi($this->hr)->getJson("/api/v1/hr/employees/{$this->employee->id}")->assertOk()->json('data');

    expect($data['swiss_permit'])->toMatchArray(['type' => 'B', 'valid_until' => '2027-03-31'])
        ->and($data['emergency_contacts'])->toHaveCount(1)
        ->and($data)->toHaveKey('residence_permits')
        ->and(DB::getSchemaBuilder()->hasColumn('hr_employees', 'swiss_permit_type'))->toBeFalse();
});

test('a QR-IBAN is stored next to the IBAN and checked hard, while an odd IBAN is only a warning', function (): void {
    $url = "/api/v1/payroll/employee-profiles/{$this->employee->id}";
    $admin = mdUser($this->tenant, 'admin');

    mdApi($admin)->putJson($url, ['qr_iban' => 'CH93 0076 2011 6238 5295 7'])->assertUnprocessable()->assertJsonValidationErrors('qr_iban');
    mdApi($admin)->putJson($url, ['qr_iban' => 'CH44 3199 9123 0008 8901 3'])->assertUnprocessable()->assertJsonValidationErrors('qr_iban');
    mdApi($admin)->putJson($url, ['iban' => 'CH9300762011623852957', 'qr_iban' => 'CH44 3199 9123 0008 8901 2'])->assertOk()
        ->assertJsonPath('data.qr_iban', 'CH44 3199 9123 0008 8901 2')->assertJsonPath('data.iban_warnings', []);
    mdApi($admin)->putJson($url, ['iban' => 'CH0000000000000000000'])->assertOk()->assertJsonPath('data.iban_warnings.0', 'iban_checksum_invalid');
    mdApi($admin)->putJson($url, ['qr_iban' => null])->assertOk()->assertJsonPath('data.qr_iban', null);
});

test('an employee is suspended, reinstated and put on parental leave with the transitions validated and recorded', function (): void {
    $base = "/api/v1/hr/employees/{$this->employee->id}";

    mdApi($this->hr)->postJson("{$base}/suspend", [])->assertUnprocessable()->assertJsonValidationErrors('reason');
    mdApi($this->hr)->postJson("{$base}/reinstate", [])->assertUnprocessable();
    mdApi($this->hr)->postJson("{$base}/suspend", ['effective_date' => '2026-11-01', 'ends_on' => '2026-10-01', 'reason' => 'Investigation'])->assertUnprocessable();

    mdApi($this->hr)->postJson("{$base}/suspend", ['effective_date' => '2026-11-02', 'ends_on' => '2026-11-30', 'reason' => 'Disciplinary investigation'])->assertOk()
        ->assertJsonPath('data.employment_status', 'suspended')->assertJsonPath('data.status_period.started_on', '2026-11-02')->assertJsonPath('data.status_period.ends_on', '2026-11-30')->assertJsonPath('data.status_period.previous_status', 'active');
    mdApi($this->hr)->postJson("{$base}/suspend", ['reason' => 'Twice'])->assertUnprocessable();
    mdApi($this->hr)->postJson("{$base}/parental-leave/start", ['effective_date' => '2026-11-03'])->assertUnprocessable();
    mdApi($this->hr)->postJson("{$base}/reinstate", ['effective_date' => '2026-11-10'])->assertOk()->assertJsonPath('data.employment_status', 'active')->assertJsonPath('data.status_period.started_on', null);

    mdApi($this->hr)->postJson("{$base}/parental-leave/start", ['effective_date' => '2026-12-01', 'ends_on' => '2027-03-01', 'reason' => 'Maternity'])->assertOk()->assertJsonPath('data.employment_status', 'parental_leave');
    mdApi($this->hr)->postJson("{$base}/suspend", ['reason' => 'Not while on leave'])->assertUnprocessable();
    mdApi($this->hr)->postJson("{$base}/parental-leave/end", ['effective_date' => '2026-11-15'])->assertUnprocessable();
    mdApi($this->hr)->postJson("{$base}/parental-leave/end", ['effective_date' => '2027-03-01'])->assertOk()->assertJsonPath('data.employment_status', 'active');

    expect(EmployeeLifecycleEvent::query()->where('employee_id', $this->employee->id)->orderBy('created_at')->pluck('event_type')->all())
        ->toBe(['suspension', 'reinstatement', 'parental_leave_start', 'parental_leave_end']);
});

test('a probation employee returns to probation after a suspension', function (): void {
    $this->employee->update(['employment_status' => 'probation']);
    $base = "/api/v1/hr/employees/{$this->employee->id}";

    mdApi($this->hr)->postJson("{$base}/suspend", ['reason' => 'Under review'])->assertOk();
    mdApi($this->hr)->postJson("{$base}/reinstate")->assertOk()->assertJsonPath('data.employment_status', 'probation');
});

test('a terminated employee cannot be suspended', function (): void {
    $this->employee->update(['employment_status' => 'terminated']);

    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/suspend", ['reason' => 'Too late'])->assertUnprocessable();
});

test('a contract carries the notice period, the basis and the installments per year', function (): void {
    $contract = mdContract(['notice_period_value' => 2, 'notice_period_unit' => 'months', 'notice_period_employee_value' => 1, 'notice_period_employee_unit' => 'months', 'notice_period_basis' => 'co_335c', 'installments_per_year' => 13]);

    expect($contract['notice_period_value'])->toBe(2)->and($contract['notice_period_basis'])->toBe('co_335c')->and($contract['installments_per_year'])->toBe(13);

    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/contracts", ['contract_type' => 'permanent', 'job_title' => 'X', 'start_date' => '2026-06-01', 'weekly_hours' => '40', 'base_annual_salary' => '1', 'notice_period_value' => 2])
        ->assertUnprocessable()->assertJsonValidationErrors('notice_period_unit');
    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/contracts", ['contract_type' => 'permanent', 'job_title' => 'X', 'start_date' => '2026-06-01', 'weekly_hours' => '40', 'base_annual_salary' => '1', 'installments_per_year' => 16])
        ->assertUnprocessable()->assertJsonValidationErrors('installments_per_year');
});

test('the termination computes the end of the notice: end of month under CO 335c, plain addition otherwise', function (): void {
    mdContract(['notice_period_value' => 2, 'notice_period_unit' => 'months', 'notice_period_employee_value' => 1, 'notice_period_employee_unit' => 'months', 'notice_period_basis' => 'co_335c']);
    $contract = EmploymentContract::query()->where('employee_id', $this->employee->id)->firstOrFail();

    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/terminate", ['termination_date' => '2027-01-31', 'reason' => 'Restructuring', 'notice_given_on' => '2026-11-15', 'start_offboarding' => false])->assertOk();

    expect($contract->refresh()->notice_end_date->format('Y-m-d'))->toBe('2027-01-31');

    $other = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id]);
    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$other->id}/contracts", ['contract_type' => 'permanent', 'job_title' => 'CCNL', 'start_date' => '2026-01-01', 'weekly_hours' => '40', 'base_annual_salary' => '30000', 'notice_period_value' => 30, 'notice_period_unit' => 'days', 'notice_period_basis' => 'ccnl'])->assertCreated();
    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$other->id}/terminate", ['termination_date' => '2026-12-31', 'reason' => 'Resigned', 'terminated_by' => 'employee', 'notice_given_on' => '2026-11-10', 'start_offboarding' => false])->assertOk();

    expect(EmploymentContract::query()->where('employee_id', $other->id)->firstOrFail()->notice_end_date->format('Y-m-d'))->toBe('2026-12-10');
});

test('the notice of the party that terminates wins over the general one', function (): void {
    mdContract(['notice_period_value' => 3, 'notice_period_unit' => 'months', 'notice_period_employee_value' => 2, 'notice_period_employee_unit' => 'weeks', 'notice_period_basis' => 'contract']);

    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/terminate", ['termination_date' => '2026-12-31', 'reason' => 'Resigned', 'terminated_by' => 'employee', 'notice_given_on' => '2026-11-02', 'start_offboarding' => false])->assertOk();

    expect(EmploymentContract::query()->where('employee_id', $this->employee->id)->firstOrFail()->notice_end_date->format('Y-m-d'))->toBe('2026-11-16');
});

test('the payroll bridge reads the installments of the active contract', function (): void {
    expect(app(EmployeeDataFactory::class)->make($this->employee, null)->salaryInstallmentsPerYear)->toBe(12);

    mdContract(['installments_per_year' => 13]);

    expect(app(EmployeeDataFactory::class)->make($this->employee->refresh(), null)->salaryInstallmentsPerYear)->toBe(13);

    $profile = PayrollEmployeeProfile::factory()->create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->employee->id, 'salary_installments_per_year' => 14]);
    EmploymentContract::query()->where('employee_id', $this->employee->id)->update(['installments_per_year' => 12]);

    expect(app(EmployeeDataFactory::class)->make($this->employee->refresh(), $profile)->salaryInstallmentsPerYear)->toBe(14);
});

test('the daily scan alerts the end of a fixed-term contract, of a probation and of a permit once per threshold', function (): void {
    $manager = mdUser($this->tenant, 'member');
    $boss = Employee::factory()->active()->create(['tenant_id' => $this->tenant->id, 'user_id' => $manager->id]);
    $this->employee->update(['manager_id' => $boss->id, 'employment_status' => 'probation']);
    $today = CarbonImmutable::parse('2027-03-01');

    mdContract(['contract_type' => 'fixed_term', 'start_date' => '2026-09-01', 'end_date' => $today->addDays(30)->toDateString(), 'probation_end_date' => $today->addDays(7)->toDateString()]);
    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/residence-permits", ['permit_type' => 'employment', 'issued_on' => '2025-01-01', 'expires_on' => $today->addDays(60)->toDateString()])->assertCreated();

    Artisan::call('hr:check-contract-deadlines', ['--date' => $today->toDateString()]);
    Artisan::call('hr:check-contract-deadlines', ['--date' => $today->toDateString()]);

    $count = fn (string $activity): int => DB::table('notifications')->where('data', 'like', '%"activity":"'.$activity.'"%')->count();

    expect(HrDeadlineAlert::query()->count())->toBe(3)
        ->and($count('hr_contract_expiring'))->toBe(2)
        ->and($count('hr_probation_ending'))->toBe(2)
        ->and($count('hr_residence_permit_expiring'))->toBe(2)
        ->and(HrDeadlineAlert::query()->where('subject_type', 'contract_end')->value('threshold_days'))->toBe(30);
});

test('the daily scan sends nothing between the thresholds, for open-ended contracts or after a renewed permit', function (): void {
    $today = CarbonImmutable::parse('2027-03-01');
    mdContract(['contract_type' => 'permanent']);
    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/residence-permits", ['permit_type' => 'employment', 'issued_on' => '2025-01-01', 'expires_on' => $today->addDays(30)->toDateString()])->assertCreated();
    mdApi($this->hr)->postJson("/api/v1/hr/employees/{$this->employee->id}/residence-permits", ['permit_type' => 'employment', 'issued_on' => '2027-02-01', 'expires_on' => $today->addYears(2)->toDateString()])->assertCreated();

    Artisan::call('hr:check-contract-deadlines', ['--date' => $today->toDateString()]);
    Artisan::call('hr:check-contract-deadlines', ['--date' => $today->addDay()->toDateString()]);

    expect(HrDeadlineAlert::query()->count())->toBe(0);
});

test('a contract file gets versions: the old files stay, the history is immutable, a version downloads by id', function (): void {
    $api = mdApi($this->hr);
    $first = $api->post("/api/v1/hr/employees/{$this->employee->id}/documents", ['file' => UploadedFile::fake()->createWithContent('contract.pdf', 'version one'), 'document_type' => 'contract', 'title' => 'Employment contract'])->assertCreated()->json('data');
    $second = mdApi($this->hr)->post("/api/v1/hr/employee-documents/{$first['id']}/versions", ['file' => UploadedFile::fake()->createWithContent('contract-v2.pdf', 'version two'), 'issue_date' => '2026-11-01'])->assertCreated()->json('data');

    expect($first['version'])->toBe(1)->and($first['checksum_sha256'])->toBe(hash('sha256', 'version one'))
        ->and($second['version'])->toBe(2)->and($second['supersedes_id'])->toBe($first['id'])->and($second['version_group_id'])->toBe($first['id'])
        ->and($second['checksum_sha256'])->toBe(hash('sha256', 'version two'))->and($second['title'])->toBe('Employment contract');

    $versions = mdApi($this->hr)->getJson("/api/v1/hr/employee-documents/{$second['id']}/versions")->assertOk();
    expect($versions->json('data.*.version'))->toBe([1, 2])->and($versions->json('data.0.is_current'))->toBeFalse()->and($versions->json('data.1.is_current'))->toBeTrue();

    expect(mdApi($this->hr)->get("/api/v1/hr/employee-documents/{$first['id']}/download")->assertOk()->getContent())->toBe('version one');
    mdApi($this->hr)->get("/api/v1/hr/employee-documents/{$second['id']}/download")->assertOk();

    mdApi($this->hr)->getJson("/api/v1/hr/employees/{$this->employee->id}/documents")->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $second['id']);
    mdApi($this->hr)->deleteJson("/api/v1/hr/employee-documents/{$first['id']}")->assertStatus(422);
    mdApi($this->hr)->deleteJson("/api/v1/hr/employee-documents/{$second['id']}")->assertStatus(422);
    mdApi($this->hr)->post("/api/v1/hr/employee-documents/{$first['id']}/versions", ['file' => UploadedFile::fake()->create('late.pdf', 5, 'application/pdf')])->assertStatus(422);
});

test('only contracts, amendments and payslips are versioned and the file is validated', function (): void {
    $id = mdApi($this->hr)->post("/api/v1/hr/employees/{$this->employee->id}/documents", ['file' => UploadedFile::fake()->create('id.pdf', 5, 'application/pdf'), 'document_type' => 'id_card', 'title' => 'ID'])->assertCreated()->json('data.id');
    $contract = mdApi($this->hr)->post("/api/v1/hr/employees/{$this->employee->id}/documents", ['file' => UploadedFile::fake()->create('c.pdf', 5, 'application/pdf'), 'document_type' => 'amendment', 'title' => 'Amendment'])->assertCreated()->json('data.id');

    mdApi($this->hr)->post("/api/v1/hr/employee-documents/{$id}/versions", ['file' => UploadedFile::fake()->create('id2.pdf', 5, 'application/pdf')])->assertStatus(422);
    mdApi($this->hr)->post("/api/v1/hr/employee-documents/{$contract}/versions", ['file' => UploadedFile::fake()->create('virus.exe', 1)])->assertStatus(422);
    mdApi($this->member)->post("/api/v1/hr/employee-documents/{$contract}/versions", ['file' => UploadedFile::fake()->create('c2.pdf', 5, 'application/pdf')])->assertForbidden();
    mdApi($this->strangerHr, $this->other)->getJson("/api/v1/hr/employee-documents/{$contract}/versions")->assertNotFound();
});
