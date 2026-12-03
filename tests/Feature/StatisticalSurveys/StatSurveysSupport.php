<?php

declare(strict_types=1);

use App\Models\Tenant;
use Carbon\Carbon;
use Database\Seeders\StatisticalSurveysReferenceSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\StatisticalSurveys\Models\Obligation;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const SS_API = '/api/v1/statistical-surveys';

/**
 * Builders of the statistical survey tests (Mod 360): an Italian company, a member signed in with a role, the global reference data (mapping rules and
 * texts) and operational data inserted directly into the source tables. The clock stands on Monday 18 January 2027.
 */
function ssSetUp(object $test, string $role = 'accountant', string $country = 'IT'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Azienda '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Azienda Srl',
        'country' => $country,
        'default_currency' => $country === 'CH' ? 'CHF' : 'EUR',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Azienda', 'legal_name' => 'Altra Azienda Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new StatisticalSurveysReferenceSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ssObligationPayload(array $overrides = []): array
{
    return array_merge([
        'authority' => 'ISTAT_IT', 'survey_code' => 'ISTAT_SCI_PMI', 'periodicity' => 'ANNUAL', 'reference_year' => 2026, 'reference_period' => '2026',
        'mandatory_deadline' => '2027-06-30', 'is_sanctionable' => true,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ssObligation(object $test, array $overrides = []): string
{
    return (string) $test->postJson(SS_API.'/obligations', ssObligationPayload($overrides))->assertCreated()->json('data.id');
}

/**
 * Compiles an obligation and returns the run payload.
 *
 * @return array<string, mixed>
 */
function ssCompile(object $test, string $obligationId): array
{
    return (array) $test->postJson(SS_API.'/obligations/'.$obligationId.'/compile')->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $run
 * @return array<string, mixed>
 */
function ssField(array $run, string $fieldCode): array
{
    foreach ($run['sections'] as $section) {
        foreach ($section['fields'] as $field) {
            if ($field['field_code'] === $fieldCode) {
                // JSON turns whole numbers into integers: compare every figure as a float.
                foreach (['computed_raw_value', 'rounded_official_value', 'manual_override_value', 'effective_value'] as $key) {
                    if (isset($field[$key]) && is_int($field[$key])) {
                        $field[$key] = (float) $field[$key];
                    }
                }

                return $field;
            }
        }
    }

    throw new RuntimeException("Field {$fieldCode} not found in the run.");
}

/**
 * An account of the Italian chart of accounts.
 */
function ssAccount(Tenant $tenant, string $code, string $name, string $standard = 'it_general_ledger'): string
{
    $id = (string) Str::uuid7();
    DB::table('chart_of_accounts')->insert(['id' => $id, 'tenant_id' => $tenant->id, 'code' => $code, 'name' => $name, 'type' => 'revenue', 'standard' => $standard, 'is_active' => true, 'created_at' => now(), 'updated_at' => now()]);

    return $id;
}

/**
 * A posted journal entry with its lines: each line is [account id, debit, credit].
 *
 * @param  list<array{0: string, 1: float|int, 2: float|int}>  $lines
 */
function ssEntry(Tenant $tenant, string $date, array $lines): string
{
    $year = (int) substr($date, 0, 4);
    $fiscalYear = DB::table('fiscal_years')->where('tenant_id', $tenant->id)->where('year_code', (string) $year)->value('id');

    if ($fiscalYear === null) {
        $fiscalYear = (string) Str::uuid7();
        DB::table('fiscal_years')->insert(['id' => $fiscalYear, 'tenant_id' => $tenant->id, 'year_code' => (string) $year, 'start_date' => "{$year}-01-01", 'end_date' => "{$year}-12-31", 'status' => 'open', 'created_at' => now(), 'updated_at' => now()]);
    }

    $period = DB::table('fiscal_periods')->where('tenant_id', $tenant->id)->where('fiscal_year_id', $fiscalYear)->where('start_date', '<=', $date)->where('end_date', '>=', $date)->value('id');

    if ($period === null) {
        $period = (string) Str::uuid7();
        DB::table('fiscal_periods')->insert(['id' => $period, 'tenant_id' => $tenant->id, 'fiscal_year_id' => $fiscalYear, 'period_number' => DB::table('fiscal_periods')->where('fiscal_year_id', $fiscalYear)->count() + 1, 'period_name' => 'P'.substr($date, 0, 7), 'start_date' => substr($date, 0, 7).'-01', 'end_date' => Carbon::parse($date)->endOfMonth()->toDateString(), 'status' => 'open', 'created_at' => now(), 'updated_at' => now()]);
    }

    $entry = (string) Str::uuid7();
    DB::table('journal_entries')->insert([
        'id' => $entry, 'tenant_id' => $tenant->id, 'fiscal_period_id' => $period, 'entry_number' => 'T-'.Str::upper(Str::random(8)), 'posting_date' => $date, 'document_date' => $date,
        'description' => 'Test entry', 'ledger_type' => 'statutory', 'status' => 'posted', 'total_amount' => array_sum(array_column($lines, 1)), 'created_at' => now(), 'updated_at' => now(),
    ]);

    foreach ($lines as $index => [$account, $debit, $credit]) {
        DB::table('journal_lines')->insert([
            'id' => (string) Str::uuid7(), 'tenant_id' => $tenant->id, 'journal_entry_id' => $entry, 'posting_date' => $date, 'line_number' => $index + 1, 'account_id' => $account,
            'description' => 'Line', 'debit_amount' => $debit, 'credit_amount' => $credit, 'functional_debit' => $debit, 'functional_credit' => $credit, 'created_at' => now(), 'updated_at' => now(),
        ]);
    }

    return $entry;
}

/**
 * An employee of the HR master data.
 *
 * @param  array<string, mixed>  $overrides
 */
function ssEmployee(Tenant $tenant, string $number, array $overrides = []): string
{
    $id = (string) Str::uuid7();
    DB::table('hr_employees')->insert(array_merge([
        'id' => $id, 'tenant_id' => $tenant->id, 'employee_number' => $number, 'first_name' => 'Anna', 'last_name' => $number, 'full_name' => 'Anna '.$number, 'work_email' => strtolower($number).'@example.test',
        'gender' => 'F', 'nationality' => 'IT', 'birth_date' => '1990-04-01', 'hire_date' => '2020-01-01', 'fte_ratio' => 1, 'employment_status' => 'active', 'employment_type' => 'full_time',
        'created_at' => now(), 'updated_at' => now(),
    ], $overrides));

    return $id;
}

/**
 * An approved payslip of an employee for a month, with one base salary line.
 */
function ssPayslip(Tenant $tenant, string $employeeId, int $year, int $month, float $gross, float $employer = 0.0): string
{
    $run = DB::table('payroll_runs')->where('tenant_id', $tenant->id)->where('year', $year)->where('month', $month)->value('id');

    if ($run === null) {
        $run = (string) Str::uuid7();
        DB::table('payroll_runs')->insert(['id' => $run, 'tenant_id' => $tenant->id, 'year' => $year, 'month' => $month, 'country' => (string) $tenant->country, 'currency' => (string) $tenant->default_currency, 'status' => 'Approved', 'created_at' => now(), 'updated_at' => now()]);
    }

    $slip = (string) Str::uuid7();
    DB::table('payroll_payslips')->insert([
        'id' => $slip, 'tenant_id' => $tenant->id, 'payroll_run_id' => $run, 'employee_id' => $employeeId, 'year' => $year, 'month' => $month, 'employee_name' => 'Employee', 'paid_days' => 30,
        'gross_salary' => $gross, 'employer_contributions' => $employer, 'created_at' => now(), 'updated_at' => now(),
    ]);
    DB::table('payroll_payslip_lines')->insert(['id' => (string) Str::uuid7(), 'tenant_id' => $tenant->id, 'payslip_id' => $slip, 'wage_type_code' => '1000', 'description' => 'Base salary', 'kind' => 'Earning', 'amount' => $gross, 'created_at' => now(), 'updated_at' => now()]);

    return $slip;
}

/**
 * A customer and a sales invoice of it.
 */
function ssInvoice(Tenant $tenant, string $country, string $date, float $net, string $type = 'standard'): string
{
    $contact = (string) Str::uuid7();
    DB::table('contacts')->insert(['id' => $contact, 'tenant_id' => $tenant->id, 'type' => 'customer', 'country' => $country, 'company_name' => 'Cliente '.$country, 'created_at' => now(), 'updated_at' => now()]);
    $invoice = (string) Str::uuid7();
    DB::table('invoices')->insert([
        'id' => $invoice, 'tenant_id' => $tenant->id, 'contact_id' => $contact, 'invoice_type' => $type, 'invoice_number' => 'F-'.Str::upper(Str::random(6)), 'date' => $date, 'status' => 'issued',
        'total_net' => $net, 'exchange_rate' => 1, 'created_at' => now(), 'updated_at' => now(),
    ]);

    return $invoice;
}

function ssObligationRow(string $id): Obligation
{
    return Obligation::withoutGlobalScopes()->findOrFail($id);
}
