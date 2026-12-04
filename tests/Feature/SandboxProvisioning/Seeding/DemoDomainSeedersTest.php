<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Seeding\Domains\Support\Identifiers;
use Tests\Support\SandboxProvisioning\DemoSeedScenario;

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * Seeds one demo company per country once for the whole file: building the history takes a while.
 *
 * @return array{tenant: App\Models\Tenant, context: Modules\SandboxProvisioning\Seeding\DemoSeedContext, rows: array<string, int>}
 */
function sandboxDemoTenant(string $country): array
{
    static $cache = [];

    return $cache[$country] ??= DemoSeedScenario::seed($country);
}

it('seeds the Swiss company with balanced journals and invoices that tie out', function (): void {
    $demo = sandboxDemoTenant('CH');
    $tenantId = $demo['tenant']->getKey();

    expect($demo['rows'])->toHaveKeys(['foundation', 'contacts', 'catalog', 'sales', 'purchasing', 'payroll', 'swiss_qr_bills', 'manufacturing', 'projects', 'bank_statements', 'ledger_close'])
        ->and(DB::table('chart_of_accounts')->where('tenant_id', $tenantId)->where('standard', 'ch_kmu_pme')->count())->toBeGreaterThan(80)
        ->and(DB::table('invoices')->where('tenant_id', $tenantId)->count())->toBeGreaterThan(150)
        ->and(DB::table('products')->where('tenant_id', $tenantId)->count())->toBe(40);

    $unbalanced = DB::table('journal_lines')->where('tenant_id', $tenantId)->groupBy('journal_entry_id')
        ->havingRaw('abs(sum(debit_amount) - sum(credit_amount)) > 0.005')->pluck('journal_entry_id');
    expect($unbalanced)->toBeEmpty();

    $broken = DB::table('invoices')->where('tenant_id', $tenantId)->whereRaw('abs(total_net + total_tax + rounding_amount - total_gross) > 0.005')->count();
    $lineMismatch = DB::table('invoices as i')->where('i.tenant_id', $tenantId)->whereRaw('abs(i.total_net - (select sum(x.line_total) from invoice_items x where x.invoice_id = i.id)) > 0.005')->count();
    expect($broken)->toBe(0)->and($lineMismatch)->toBe(0);
});

it('keeps the receivables ledger equal to the open items and the bank equal to the camt.053 statements', function (): void {
    $demo = sandboxDemoTenant('CH');
    $tenantId = $demo['tenant']->getKey();

    $ledger = (float) DB::table('journal_lines as l')->join('chart_of_accounts as a', 'a.id', '=', 'l.account_id')
        ->where('a.tenant_id', $tenantId)->where('a.account_code', '1100')->selectRaw('sum(l.debit_amount - l.credit_amount) as b')->value('b');
    $open = (float) DB::table('receivable_items as r')->join('invoices as i', 'i.id', '=', 'r.invoice_id')
        ->where('r.tenant_id', $tenantId)->selectRaw('sum(r.open_amount * i.exchange_rate) as b')->value('b');
    expect(round($ledger, 2))->toBe(round($open, 2));

    $bankLedger = (float) DB::table('journal_lines as l')->join('chart_of_accounts as a', 'a.id', '=', 'l.account_id')
        ->where('a.tenant_id', $tenantId)->where('a.account_code', '1020')->selectRaw('sum(l.debit_amount - l.credit_amount) as b')->value('b');
    $lastStatement = DB::table('bank_statements')->where('tenant_id', $tenantId)->orderByDesc('statement_number')->first();
    expect(round((float) $lastStatement->closing_balance, 2))->toBe(round($bankLedger, 2))
        ->and(DB::table('bank_statement_lines')->where('tenant_id', $tenantId)->where('reconciled', true)->count())->toBeGreaterThan(100);
});

it('books MWST at 8.1 percent, exempts the EUR exports and settles the quarters', function (): void {
    $tenantId = sandboxDemoTenant('CH')['tenant']->getKey();

    $rates = DB::table('invoices as i')->join('invoice_items as x', 'x.invoice_id', '=', 'i.id')->where('i.tenant_id', $tenantId)->where('i.invoice_type', '!=', 'credit_note')
        ->select('i.currency', 'x.tax_rate')->distinct()->get()->map(fn ($r): string => $r->currency.':'.(float) $r->tax_rate)->sort()->values()->all();
    expect($rates)->toBe(['CHF:8.1', 'EUR:0']);

    $returns = DB::table('swiss_vat_returns')->where('tenant_id', $tenantId)->orderBy('period_from')->get();
    expect($returns->count())->toBeGreaterThanOrEqual(4)
        ->and($returns->first()->status)->toBe('submitted')
        ->and($returns->last()->status)->toBe('draft');
    foreach ($returns as $return) {
        expect(round((float) $return->box_399_total_output_tax - (float) $return->box_479_total_input_tax, 2))
            ->toBe(round((float) $return->box_500_payable_amount - (float) $return->box_510_credit_amount, 2));
    }

    $rateCount = DB::table('exchange_rates')->where('tenant_id', $tenantId)->where('source', 'EUR')->where('target', 'CHF')->where('rate_type', 'mid')->count();
    expect($rateCount)->toBeGreaterThan(250);
});

it('gives every domestic Swiss invoice a QR bill with a valid QRR or SCOR reference', function (): void {
    $tenantId = sandboxDemoTenant('CH')['tenant']->getKey();
    $bills = DB::table('invoice_qr_bill_data')->where('tenant_id', $tenantId)->get();

    expect($bills->count())->toBeGreaterThan(100);
    $qrr = 0;
    foreach ($bills as $bill) {
        if (str_starts_with($bill->scor_reference, 'RF')) {
            expect(Identifiers::isValidScor($bill->scor_reference))->toBeTrue()->and($bill->qr_iban)->toBe('CH9300762011623852957');
        } else {
            $qrr++;
            expect(Identifiers::isValidQrr($bill->scor_reference))->toBeTrue()->and($bill->qr_iban)->toBe('CH4431999123000889012');
        }
    }
    expect($qrr)->toBeGreaterThan(50);
});

it('employs 15 people with permits B, C and G and runs the Swissdec payroll every month', function (): void {
    $tenantId = sandboxDemoTenant('CH')['tenant']->getKey();

    expect(DB::table('hr_employees')->where('tenant_id', $tenantId)->count())->toBe(15);
    $permits = DB::table('swiss_work_permit_profiles')->where('tenant_id', $tenantId)->select('permit_type', DB::raw('count(*) as n'))->groupBy('permit_type')->pluck('n', 'permit_type')->all();
    expect(array_keys($permits))->toEqualCanonicalizing(['B', 'C', 'G'])->and(array_sum($permits))->toBe(15);

    $frontier = DB::table('payroll_employee_profiles')->where('tenant_id', $tenantId)->where('swiss_permit_type', 'G')->get();
    expect($frontier)->not->toBeEmpty();
    foreach ($frontier as $profile) {
        expect($profile->residence_country)->toBe('IT')->and((int) $profile->is_withholding_tax_subject)->toBe(1)->and(['old', 'new'])->toContain($profile->frontier_regime);
    }

    expect(DB::table('payroll_runs')->where('tenant_id', $tenantId)->where('status', 'Final')->count())->toBe(12)
        ->and(DB::table('payroll_payslips')->where('tenant_id', $tenantId)->count())->toBeGreaterThanOrEqual(180)
        ->and(DB::table('payroll_payslip_lines')->where('tenant_id', $tenantId)->where('wage_type_code', '9050')->count())->toBeGreaterThan(0)
        ->and(DB::table('payroll_ledger_postings')->where('tenant_id', $tenantId)->where('status', 'posted')->count())->toBe(12);
});

it('plans production with an active BOM per finished item and a real MRP run', function (): void {
    $tenantId = sandboxDemoTenant('CH')['tenant']->getKey();

    $finished = DB::table('mfg_items')->where('tenant_id', $tenantId)->where('item_type', 'finished_good')->count();
    expect($finished)->toBe(18)
        ->and(DB::table('mfg_boms')->where('tenant_id', $tenantId)->where('status', 'active')->count())->toBe($finished)
        ->and(DB::table('mfg_production_orders')->where('tenant_id', $tenantId)->where('status', 'completed')->count())->toBeGreaterThan(20)
        ->and(DB::table('mfg_mrp_runs')->where('tenant_id', $tenantId)->where('status', 'completed')->count())->toBe(1)
        ->and(DB::table('mfg_mrp_planned_orders')->where('tenant_id', $tenantId)->count())->toBeGreaterThan(0);

    expect(DB::table('projects')->where('tenant_id', $tenantId)->count())->toBe(4)
        ->and(DB::table('project_timesheets')->where('tenant_id', $tenantId)->count())->toBeGreaterThan(50)
        ->and(DB::table('project_milestones')->where('tenant_id', $tenantId)->where('is_billed', true)->count())->toBeGreaterThan(0)
        ->and(DB::table('company_branch_locations')->where('tenant_id', $tenantId)->where('canton_code', 'ZH')->count())->toBe(1);
});

it('seeds the Italian company with FatturaPA e-invoices, split payment and withholding tax', function (): void {
    $demo = sandboxDemoTenant('IT');
    $tenantId = $demo['tenant']->getKey();

    expect(DB::table('chart_of_accounts')->where('tenant_id', $tenantId)->where('standard', 'it_general_ledger')->count())->toBeGreaterThan(100);

    $unbalanced = DB::table('journal_lines')->where('tenant_id', $tenantId)->groupBy('journal_entry_id')
        ->havingRaw('abs(sum(debit_amount) - sum(credit_amount)) > 0.005')->pluck('journal_entry_id');
    expect($unbalanced)->toBeEmpty();

    $metadata = DB::table('invoice_sdi_metadata')->where('tenant_id', $tenantId)->get();
    expect($metadata->count())->toBe(DB::table('invoices')->where('tenant_id', $tenantId)->count())
        ->and($metadata->pluck('sdi_status')->unique()->values()->all())->toContain('delivered', 'accepted')
        ->and($metadata->pluck('transmission_format')->unique()->sort()->values()->all())->toBe(['FPA12', 'FPR12']);
    foreach ($metadata->take(5) as $row) {
        expect($row->xml_content)->toContain('FatturaElettronica');
    }

    expect(DB::table('invoices')->where('tenant_id', $tenantId)->where('invoice_type', 'credit_note')->where('document_type', 'TD04')->count())->toBeGreaterThan(0)
        ->and(DB::table('invoices')->where('tenant_id', $tenantId)->where('split_payment', true)->where('vat_payability', 'S')->count())->toBeGreaterThan(0)
        ->and(DB::table('passive_invoices')->where('tenant_id', $tenantId)->where('withholding_tax_amount', '>', 0)->count())->toBeGreaterThan(0)
        ->and(DB::table('it_vat_register_entries')->where('tenant_id', $tenantId)->count())->toBeGreaterThan(200)
        ->and(DB::table('it_lipe_communications')->where('tenant_id', $tenantId)->count())->toBeGreaterThanOrEqual(3);
});

it('carries CIG and CUP on the public body invoices and bills the commesse by SAL', function (): void {
    $tenantId = sandboxDemoTenant('IT')['tenant']->getKey();

    $pa = DB::table('invoices')->where('tenant_id', $tenantId)->whereNotNull('pa_cig')->get();
    expect($pa)->not->toBeEmpty();
    foreach ($pa as $invoice) {
        expect($invoice->pa_cig)->toMatch('/^[A-Z0-9]{10}$/')->and($invoice->pa_cup)->toMatch('/^[A-Z0-9]{15}$/');
    }
    expect(DB::table('projects')->where('tenant_id', $tenantId)->whereNotNull('cig_code')->whereNotNull('cup_code')->count())->toBeGreaterThanOrEqual(3)
        ->and(DB::table('project_sal_certificates')->where('tenant_id', $tenantId)->count())->toBeGreaterThan(10)
        ->and(DB::table('project_billing_contracts')->where('tenant_id', $tenantId)->where('billing_model', 'sal_progress')->count())->toBeGreaterThanOrEqual(3);
});

it('runs the Italian payroll with INPS, IRPEF and TFR for 14 employees', function (): void {
    $tenantId = sandboxDemoTenant('IT')['tenant']->getKey();

    expect(DB::table('hr_employees')->where('tenant_id', $tenantId)->count())->toBe(14)
        ->and(DB::table('payroll_runs')->where('tenant_id', $tenantId)->where('status', 'Final')->count())->toBe(12);
    $codes = DB::table('payroll_payslip_lines')->where('tenant_id', $tenantId)->distinct()->pluck('wage_type_code')->all();
    expect($codes)->toContain('IT5000', 'IT6000', 'IT8000', 'IT8100');
});

it('produces the same data for two fresh tenants of the same blueprint', function (): void {
    $first = sandboxDemoTenant('CH');
    $second = DemoSeedScenario::seed('CH');

    expect(DemoSeedScenario::footprint((string) $second['tenant']->getKey()))->toBe(DemoSeedScenario::footprint((string) $first['tenant']->getKey()))
        ->and($second['rows'])->toBe($first['rows']);
});
