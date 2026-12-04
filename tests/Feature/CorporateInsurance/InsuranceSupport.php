<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Database\Seeders\Translations\CorporateInsuranceFrontendTranslations;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\CorporateInsurance\Models\CorporateClaim;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\FiscalPeriod;
use Modules\HumanResources\Models\Employee;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;
use Modules\Payroll\Models\PayrollRun;
use Modules\Payroll\Models\Payslip;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const CI_API = '/api/v1/corporate-insurance';

/**
 * Builders of the corporate insurance tests (Mod 225): two companies with open fiscal calendars for 2026, 2027 and 2028, an accountant signed in on the
 * first one and the global texts of the module. The clock stands on Monday 18 January 2027.
 */
function ciSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create(['name' => 'Alfa Industrie', 'legal_name' => 'Alfa Industrie SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Beta Industrie', 'legal_name' => 'Beta Industrie SA', 'country' => 'CH', 'default_currency' => 'CHF']);

    foreach ([$test->tenant, $test->otherTenant] as $tenant) {
        foreach ([2026, 2027, 2028] as $year) {
            fiscalCalendar($tenant, $year);
        }
    }

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        foreach (CorporateInsuranceFrontendTranslations::all($locale) as $key => $value) {
            DB::table('translations')->insert([
                'tenant_id' => null, 'locale' => $locale, 'group' => explode('.', $key, 2)[0], 'key' => $key, 'value' => $value, 'is_locked' => false,
                'created_at' => now(), 'updated_at' => now(),
            ]);
        }
    }

    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ciPolicyPayload(array $overrides = []): array
{
    return array_merge([
        'policy_number' => 'POL-RCT-001', 'category' => 'RCT_RCO', 'status' => 'ACTIVE', 'insurer_name' => 'Generali Italia', 'broker_name' => 'Marsh Broker',
        'effective_date' => '2027-01-01', 'expiration_date' => '2028-01-01', 'tacit_renewal' => true, 'cancellation_notice_days' => 60,
        'provisional_premium' => 10000, 'payment_frequency' => 'ANNUAL', 'currency' => 'EUR', 'fiscal_jurisdiction' => 'IT',
        'ceiling_amount' => 5000000, 'deductible_fixed' => 1000, 'uncovered_percentage' => 10, 'uncovered_min' => 2000, 'uncovered_max' => 10000,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ciPolicy(object $test, array $overrides = []): CorporatePolicy
{
    $id = (string) $test->postJson(CI_API.'/policies', ciPolicyPayload($overrides))->assertCreated()->json('data.id');

    return CorporatePolicy::query()->findOrFail($id);
}

/**
 * An active Swiss policy adjustable on the revenue by geographic zone: 2.5 per mille, 6 per mille for the USA and Canada, a minimum of 2,000 and a
 * provisional premium of 3,000.
 *
 * @param  array<string, mixed>  $overrides
 */
function ciAdjustablePolicy(object $test, array $overrides = []): CorporatePolicy
{
    return ciPolicy($test, array_merge([
        'policy_number' => 'POL-PL-ADJ', 'currency' => 'CHF', 'fiscal_jurisdiction' => 'CH', 'provisional_premium' => 3000, 'is_adjustable' => true,
        'adjustment_basis' => 'REVENUE_BY_GEO', 'adjustment_rate_per_mille' => 2.5, 'adjustment_rate_overrides' => ['USA_CANADA' => 6], 'minimum_guaranteed_premium' => 2000,
        'effective_date' => '2026-01-01', 'expiration_date' => '2027-01-01',
    ], $overrides));
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ciClaimPayload(CorporatePolicy $policy, array $overrides = []): array
{
    return array_merge([
        'policy_id' => (string) $policy->id, 'direction' => 'ACTIVE_DAMAGE_SUFFERED', 'event_date' => '2027-01-10', 'notified_at' => '2027-01-12',
        'description' => 'Fire in the packaging hall', 'location' => 'Lugano', 'initial_damage_estimate' => 60000,
        'authority_report' => ['authority' => 'Polizia cantonale', 'number' => 'PV-2027-18', 'date' => '2027-01-10'],
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ciClaim(object $test, CorporatePolicy $policy, array $overrides = []): CorporateClaim
{
    $id = (string) $test->postJson(CI_API.'/claims', ciClaimPayload($policy, $overrides))->assertCreated()->json('data.id');

    return CorporateClaim::query()->findOrFail($id);
}

/**
 * A ledger account of the company with the type (asset, revenue...).
 */
function ciAccount(Tenant $tenant, string $code, string $name, string $type): ChartOfAccount
{
    return treasuryInTenant($tenant, fn (): ChartOfAccount => ChartOfAccount::withoutGlobalScopes()->create([
        'id' => (string) Str::uuid7(), 'tenant_id' => $tenant->id, 'account_code' => $code, 'code' => $code, 'name' => $name, 'type' => $type,
        'account_class' => $type, 'account_type' => $type, 'normal_balance' => $type === 'revenue' ? 'credit' : 'debit', 'currency' => 'CHF', 'is_active' => true,
    ]));
}

/**
 * A customer of a country.
 */
function ciCustomer(Tenant $tenant, string $country, string $name): Contact
{
    return Contact::factory()->create(['tenant_id' => $tenant->id, 'type' => 'customer', 'company_name' => $name, 'country' => $country]);
}

/**
 * A posted sale on a revenue account, written straight into the ledger tables (the invoicing flow is not under test): receivable against revenue,
 * the revenue line carrying the customer.
 */
function ciRevenue(object $test, ChartOfAccount $revenue, ChartOfAccount $receivable, Contact $customer, string $amount, string $date, string $status = 'posted'): void
{
    $period = FiscalPeriod::withoutGlobalScopes()->where('tenant_id', $test->tenant->id)->whereDate('start_date', '<=', $date)->whereDate('end_date', '>=', $date)->firstOrFail();
    $entryId = (string) Str::uuid7();

    DB::table('journal_entries')->insert([
        'id' => $entryId, 'tenant_id' => $test->tenant->id, 'company_id' => $test->tenant->id, 'fiscal_period_id' => $period->id, 'entry_number' => 'T-'.Str::upper(Str::random(8)),
        'posting_date' => $date, 'document_date' => $date, 'journal_type' => 'standard', 'description' => 'Sale', 'status' => $status, 'total_amount' => $amount,
        'created_at' => now(), 'updated_at' => now(),
    ]);

    foreach ([[1, $receivable, $amount, '0', null], [2, $revenue, '0', $amount, $customer]] as [$number, $account, $debit, $credit, $partner]) {
        DB::table('journal_lines')->insert([
            'id' => (string) Str::uuid7(), 'tenant_id' => $test->tenant->id, 'journal_entry_id' => $entryId, 'posting_date' => $date, 'line_number' => $number,
            'account_id' => $account->id, 'description' => 'Sale', 'debit_amount' => $debit, 'credit_amount' => $credit, 'functional_debit' => $debit, 'functional_credit' => $credit,
            'partner_type' => $partner === null ? null : 'customer', 'partner_id' => $partner?->id, 'created_at' => now(), 'updated_at' => now(),
        ]);
    }
}

/**
 * A payslip of the year in a payroll run with the status; the employee carries the risk class in its metadata.
 */
function ciPayslip(object $test, string $riskClass, string $gross, string $uvgBasis, string $runStatus = PayrollRun::StatusFinal, int $month = 6): void
{
    $employee = Employee::factory()->create(['tenant_id' => $test->tenant->id, 'metadata' => ['risk_class' => $riskClass]]);
    $run = PayrollRun::factory()->create(['tenant_id' => $test->tenant->id, 'year' => 2026, 'month' => $month]);
    Payslip::factory()->create(['tenant_id' => $test->tenant->id, 'payroll_run_id' => $run->id, 'employee_id' => $employee->id, 'year' => 2026, 'month' => $month, 'gross_salary' => $gross, 'uvg_basis' => $uvgBasis]);
    DB::table('payroll_runs')->where('id', $run->id)->update(['status' => $runStatus]);
}

/**
 * Stock valued on a date: one snapshot of the warehouse.
 */
function ciStockSnapshot(object $test, string $date, string $total): void
{
    $warehouse = Warehouse::factory()->create(['tenant_id' => $test->tenant->id]);
    $item = StockItem::factory()->create(['tenant_id' => $test->tenant->id]);

    DB::table('stock_valuation_snapshots')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => $test->tenant->id, 'company_id' => $test->tenant->id, 'warehouse_id' => $warehouse->id, 'stock_item_id' => $item->id,
        'snapshot_date' => $date, 'valuation_method' => 'moving_average', 'quantity_on_hand' => 1, 'unit_cost' => $total, 'total_valuation' => $total,
        'created_at' => now(), 'updated_at' => now(),
    ]);
}

/**
 * The sum of the debits of a ledger account of the company, by account code.
 */
function ciDebitsOn(object $test, string $code): string
{
    $accountId = DB::table('chart_of_accounts')->where('tenant_id', $test->tenant->id)->where('account_code', $code)->value('id');

    return $accountId === null ? '0.00' : number_format((float) DB::table('journal_lines')->where('tenant_id', $test->tenant->id)->where('account_id', $accountId)->sum('debit_amount'), 2, '.', '');
}

function ciCreditsOn(object $test, string $code): string
{
    $accountId = DB::table('chart_of_accounts')->where('tenant_id', $test->tenant->id)->where('account_code', $code)->value('id');

    return $accountId === null ? '0.00' : number_format((float) DB::table('journal_lines')->where('tenant_id', $test->tenant->id)->where('account_id', $accountId)->sum('credit_amount'), 2, '.', '');
}
