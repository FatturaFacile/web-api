<?php

declare(strict_types=1);

use App\Models\Tenant;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\MultiBranch\Application\Handlers\GetBranchProfitAndLossHandler;
use Modules\MultiBranch\Application\Queries\GetBranchProfitAndLossQuery;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\UserBranchAssignment;

require_once __DIR__.'/MultiBranchSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mbSetUp($this);
    $this->milan = mbBranch($this->tenant, 'MI', ['rea_office_province' => 'MI', 'rea_local_unit_number' => '1', 'is_headquarters' => true]);
    $this->rome = mbBranch($this->tenant, 'RM', ['rea_office_province' => 'RM', 'rea_local_unit_number' => '2']);

    $yearId = (string) Str::uuid7();
    DB::table('fiscal_years')->insert(['id' => $yearId, 'tenant_id' => $this->tenant->id, 'year_code' => '2026', 'start_date' => '2026-01-01', 'end_date' => '2026-12-31', 'created_at' => now(), 'updated_at' => now()]);
    $this->periodId = (string) Str::uuid7();
    DB::table('fiscal_periods')->insert(['id' => $this->periodId, 'tenant_id' => $this->tenant->id, 'fiscal_year_id' => $yearId, 'period_number' => 3, 'period_name' => '2026-03', 'start_date' => '2026-03-01', 'end_date' => '2026-03-31', 'created_at' => now(), 'updated_at' => now()]);
    $this->cogsAccount = mbAccount($this->tenant, '5000', 'cogs');
    $this->expenseAccount = mbAccount($this->tenant, '6000', 'expense');
    $this->revenueAccount = mbAccount($this->tenant, '4000', 'revenue');

    // Milan: 300 invoiced less a credit note of 50, 20 of transport surcharges, cost of goods 120 net of a return, direct expenses 50.
    mbInvoice($this->tenant, $this->milan, '100', '2026-03-05', 'standard', '20');
    mbInvoice($this->tenant, $this->milan, '200', '2026-03-20');
    mbInvoice($this->tenant, $this->milan, '50', '2026-03-25', 'credit_note');
    mbJournalLine($this, $this->milan, $this->cogsAccount, '2026-03-12', debit: '150');
    mbJournalLine($this, $this->milan, $this->cogsAccount, '2026-03-13', credit: '30');
    mbJournalLine($this, $this->milan, $this->expenseAccount, '2026-03-14', debit: '50');
    // The revenue accounts are not costs.
    mbJournalLine($this, $this->milan, $this->revenueAccount, '2026-03-14', credit: '999');

    // Rome: 300 invoiced and 90 of direct expenses.
    mbInvoice($this->tenant, $this->rome, '300', '2026-03-08');
    mbJournalLine($this, $this->rome, $this->expenseAccount, '2026-03-09', debit: '90');

    // Not assigned to any branch.
    mbInvoice($this->tenant, null, '400', '2026-03-18');

    // Outside the period, still a draft, and a draft journal entry: none of them counts.
    mbInvoice($this->tenant, $this->milan, '7000', '2026-04-02');
    DB::table('invoices')->where('id', mbInvoice($this->tenant, $this->milan, '8000', '2026-03-22'))->update(['status' => 'draft']);
    mbJournalLine($this, $this->milan, $this->expenseAccount, '2026-03-15', debit: '5555', status: 'draft');
});

function mbAccount(Tenant $tenant, string $code, string $type): string
{
    $id = (string) Str::uuid7();
    DB::table('chart_of_accounts')->insert(['id' => $id, 'tenant_id' => $tenant->id, 'code' => $code, 'name' => 'Conto '.$code, 'type' => $type, 'account_type' => $type, 'created_at' => now(), 'updated_at' => now()]);

    return $id;
}

function mbJournalLine(object $test, ?CompanyBranchLocation $branch, string $accountId, string $date, string $debit = '0', string $credit = '0', string $status = 'posted'): void
{
    $entryId = (string) Str::uuid7();

    DB::table('journal_entries')->insert([
        'id' => $entryId,
        'tenant_id' => $test->tenant->id,
        'fiscal_period_id' => $test->periodId,
        'entry_number' => 'JE-'.Str::random(8),
        'posting_date' => $date,
        'document_date' => $date,
        'description' => 'Registrazione di prova',
        'status' => $status,
        'branch_id' => $branch?->id,
        'created_at' => now(),
        'updated_at' => now(),
    ]);

    DB::table('journal_lines')->insert([
        'id' => (string) Str::uuid7(),
        'tenant_id' => $test->tenant->id,
        'journal_entry_id' => $entryId,
        'line_number' => 1,
        'account_id' => $accountId,
        'description' => 'Riga di prova',
        'debit_amount' => $debit,
        'credit_amount' => $credit,
        'created_at' => now(),
        'updated_at' => now(),
    ]);
}

/**
 * @return array<string, mixed>
 */
function mbProfitAndLoss(?array $branchIds = null): array
{
    return app(GetBranchProfitAndLossHandler::class)->handle(new GetBranchProfitAndLossQuery('2026-03-01', '2026-03-31', $branchIds));
}

test('each branch has its own revenues, costs and margins and the consolidated total sums them', function (): void {
    $report = mbProfitAndLoss();
    $rows = collect($report['rows'])->keyBy(fn (array $row): string => (string) ($row['branch_code'] ?? 'none'));

    // Milan: 100 + 200 - 50 = 250 revenue; 120 cost of goods; 50 expenses.
    expect($rows['MI'])->toMatchArray(['revenue' => 250.0, 'transport_surcharges' => 20.0, 'cogs' => 120.0, 'direct_expenses' => 50.0, 'gross_margin' => 130.0, 'net_margin' => 80.0, 'gross_margin_pct' => 52.0, 'net_margin_pct' => 32.0])
        ->and($rows['RM'])->toMatchArray(['revenue' => 300.0, 'cogs' => 0.0, 'direct_expenses' => 90.0, 'gross_margin' => 300.0, 'net_margin' => 210.0, 'net_margin_pct' => 70.0])
        ->and($rows['none'])->toMatchArray(['revenue' => 400.0, 'cogs' => 0.0, 'net_margin' => 400.0])
        ->and($report['consolidated'])->toMatchArray(['revenue' => 950.0, 'transport_surcharges' => 20.0, 'cogs' => 120.0, 'direct_expenses' => 140.0, 'gross_margin' => 830.0, 'net_margin' => 690.0]);

    // The headquarters comes first, then the other branches by code.
    expect(array_column($report['rows'], 'branch_code'))->toBe(['MI', 'RM', null]);
});

test('the comparison can be limited to some branches and then has no row for the unassigned documents', function (): void {
    $report = mbProfitAndLoss([(string) $this->rome->id]);

    expect($report['rows'])->toHaveCount(1)
        ->and($report['rows'][0]['branch_code'])->toBe('RM')
        ->and($report['consolidated']['revenue'])->toBe(300.0)
        ->and($report['consolidated']['net_margin'])->toBe(210.0);
});

test('an operator compares only their own branch and cannot ask for another one', function (): void {
    $operator = mbUser($this->tenant, 'sales');
    UserBranchAssignment::create(['tenant_id' => $this->tenant->id, 'user_id' => $operator->id, 'branch_id' => $this->milan->id]);
    mbActAs($this, $operator);

    $report = mbProfitAndLoss();

    expect(array_column($report['rows'], 'branch_code'))->toBe(['MI'])
        ->and($report['consolidated']['revenue'])->toBe(250.0);

    expect(fn () => mbProfitAndLoss([(string) $this->rome->id]))->toThrow(MultiBranchRuleViolation::class);
});

test('the report endpoint answers with the rows and the consolidated total and validates the period', function (): void {
    $this->getJson(MB_API.'/reports/branch-profit-and-loss?from=2026-03-01&to=2026-03-31')->assertOk()
        ->assertJsonCount(3, 'data.rows')
        ->assertJsonPath('data.consolidated.revenue', 950)
        ->assertJsonPath('data.period.from', '2026-03-01');

    $this->getJson(MB_API.'/reports/branch-profit-and-loss?from=2026-03-01&to=2026-03-31&branch_ids[]='.$this->milan->id)->assertOk()->assertJsonCount(1, 'data.rows');
    $this->getJson(MB_API.'/reports/branch-profit-and-loss?from=2026-04-01&to=2026-03-31')->assertStatus(422)->assertJsonValidationErrors('to');
});

test('a period with no document gives zero rows of figures', function (): void {
    $report = app(GetBranchProfitAndLossHandler::class)->handle(new GetBranchProfitAndLossQuery('2025-01-01', '2025-01-31'));

    expect($report['consolidated']['revenue'])->toBe(0.0)
        ->and($report['consolidated']['gross_margin_pct'])->toBe(0.0)
        ->and(array_column($report['rows'], 'branch_code'))->toBe(['MI', 'RM']);
});
