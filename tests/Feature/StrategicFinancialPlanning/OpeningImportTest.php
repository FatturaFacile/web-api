<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;

require_once __DIR__.'/PlanningFeatureSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    sfpfSetUp($this);
});

/**
 * Posts the opening movements of a small company (capital, loan, sales, wages, overheads and VAT) in the open fiscal year.
 */
function sfpfPostLedger(Tenant $tenant): void
{
    app(TenantContext::class)->setTenant($tenant);

    $account = static fn (string $code, string $name, string $type, ?string $reportingClass = null): ChartOfAccount => ChartOfAccount::create([
        'tenant_id' => $tenant->id, 'account_code' => $code, 'name' => $name, 'account_class' => $type, 'account_type' => $type,
        'normal_balance' => in_array($type, ['asset', 'expense', 'cogs'], true) ? 'debit' : 'credit', 'is_active' => true, 'reporting_class' => $reportingClass,
    ]);
    $cash = $account('1800', 'Banca c/c principale', 'asset', 'cash');
    $receivables = $account('1810', 'Crediti verso clienti', 'asset', 'receivable');
    $capital = $account('2800', 'Capitale sociale', 'equity', 'equity');
    $loan = $account('2810', 'Mutuo bancario', 'liability', 'non_current_liability');
    $vat = $account('2820', 'IVA a debito', 'liability', 'current_liability');
    $revenue = $account('4800', 'Ricavi vendite', 'revenue');
    $wages = $account('6800', 'Salari e stipendi', 'expense');
    $overheads = $account('6810', 'Spese generali', 'expense');
    $date = now()->year.'-01-15';
    $post = static fn (string $description, array $lines) => app(DoubleEntryPostingServiceInterface::class)->createAndPost([
        'tenant_id' => (string) $tenant->id,
        'fiscal_period_id' => app(FiscalPeriodResolver::class)->forDate((string) $tenant->id, $date)->id,
        'posting_date' => $date, 'entry_number' => 'SFP-'.strtoupper(substr(md5($description), 0, 6)), 'description' => $description, 'status' => 'posted',
        'lines' => array_map(static fn (array $l): array => ['account_id' => $l[0]->id, 'debit_amount' => $l[1], 'credit_amount' => $l[2]], $lines),
    ]);

    $post('Capital', [[$cash, 100000.0, 0.0], [$capital, 0.0, 100000.0]]);
    $post('Loan', [[$cash, 50000.0, 0.0], [$loan, 0.0, 50000.0]]);
    $post('Sales', [[$receivables, 30000.0, 0.0], [$revenue, 0.0, 30000.0]]);
    $post('Wages', [[$wages, 12000.0, 0.0], [$cash, 0.0, 12000.0]]);
    $post('Overheads', [[$overheads, 6000.0, 0.0], [$cash, 0.0, 6000.0]]);
    $post('VAT', [[$cash, 2000.0, 0.0], [$vat, 0.0, 2000.0]]);
}

test('a plan can start from the posted ledger: the balance sheet and the last twelve months run rate are imported', function (): void {
    sfpfPostLedger($this->tenant);

    $plan = $this->postJson(SFPF_API, ['name' => 'From ledger', 'opening_source' => 'ledger', 'opening_as_of' => now()->toDateString(), 'start_month' => now()->addMonth()->startOfMonth()->toDateString()])
        ->assertCreated()->json('data');
    $opening = $plan['opening'];

    expect($plan['opening_source'])->toBe('ledger')->and($opening['cash'])->toEqual(134000)->and($opening['receivables'])->toEqual(30000)->and($opening['term_debt'])->toEqual(50000)
        ->and($opening['vat_payable'])->toEqual(2000)->and($opening['share_capital'])->toEqual(100000)->and($opening['ltm_revenue'])->toEqual(30000)
        ->and($opening['ltm_personnel'])->toEqual(12000)->and($opening['ltm_opex'])->toEqual(6000)->and($opening['current_result'])->toEqual(12000);
});

test('the opening balance of an existing plan can be imported again from the ledger', function (): void {
    $plan = sfpfCreatePlan($this);

    sfpfPostLedger($this->tenant);

    $updated = $this->putJson(SFPF_API.'/'.$plan['id'].'/opening', ['opening_source' => 'ledger', 'opening_as_of' => now()->toDateString()])->assertOk()->json('data');

    expect($updated['opening_source'])->toBe('ledger')->and($updated['opening']['cash'])->toEqual(134000);
});

test('a company without posted entries cannot import from the ledger', function (): void {
    $this->postJson(SFPF_API, ['name' => 'Empty ledger', 'opening_source' => 'ledger', 'opening_as_of' => now()->toDateString(), 'start_month' => now()->addMonth()->startOfMonth()->toDateString()])
        ->assertUnprocessable()->assertJsonValidationErrors('opening_source');

    expect(DB::table('financial_plans')->count())->toBe(0);
});
