<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DebtAndLeasing\Integration\DebtAndLeasingFlowSource;
use Modules\LiquidityPlanning\Models\LiquiditySettings;
use Modules\LiquidityPlanning\Sources\SourceContext;

require_once __DIR__.'/DebtSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dlSetUp($this);
});

test('the PFN adds the loan and the IFRS 16 / FER 13 lease debt and subtracts the cash, the OIC 12 lease is only a commitment', function (): void {
    dlCreateLoan($this);
    dlCreateLease($this, ['contract_number' => 'LSG-FER', 'accounting_method' => 'patrimonial_ifrs16_swiss_gaap', 'start_date' => '2026-02-01']);
    dlCreateLease($this, ['contract_number' => 'LSG-OIC', 'start_date' => '2026-02-01']);
    dlCreateGuarantee($this);

    $data = $this->getJson(DL_API.'/pfn?as_of=2026-01-15')->assertOk()->json('data');
    $totals = $data['totals'];

    expect($totals['short_term_debt'])->toBe('120000.00')
        ->and($totals['long_term_debt'])->toBe('0.00')
        ->and($totals['lease_liabilities'])->toBe('90000.00')
        ->and($totals['gross_debt'])->toBe('210000.00')
        ->and($totals['cash'])->toBe('10000.00')
        ->and($totals['net_financial_position'])->toBe('200000.00')
        ->and($totals['off_balance_sheet_lease_commitments'])->toBe('101000.00')
        ->and($totals['off_balance_sheet_guarantees'])->toBe('100000.00')
        ->and($data['composition']['loans'])->toBe('120000.00')
        ->and($data['composition']['leasing'])->toBe('90000.00')
        ->and($data['by_rate_type']['fixed'])->toBe('210000.00')
        ->and($data['unconverted_currencies'])->toBe([]);

    $ladder = collect($data['maturity_ladder'])->pluck('amount', 'bucket');
    $sum = '0.00';
    foreach ($ladder as $amount) {
        $sum = bcadd($sum, $amount, 2);
    }
    expect($sum)->toBe('210000.00');
});

test('liquid financial assets reduce the PFN and a currency without an exchange rate is reported, not converted', function (): void {
    dlCreateLoan($this);
    dlCreateGuarantee($this, ['guarantee_number' => 'FID-CHF', 'currency' => 'CHF', 'guaranteed_amount' => '5000.00']);

    $data = $this->getJson(DL_API.'/pfn?as_of=2026-01-15&liquid_financial_assets[EUR]=20000')->assertOk()->json('data');

    expect($data['totals']['liquid_financial_assets'])->toBe('20000.00')
        ->and($data['totals']['net_financial_position'])->toBe('90000.00')
        ->and($data['unconverted_currencies'])->toBe(['CHF'])
        ->and($data['totals']['off_balance_sheet_guarantees'])->toBe('0.00');
});

test('the PFN of an empty company is zero and another company does not see the debt', function (): void {
    dlCreateLoan($this);

    treasuryActor($this, 'accountant', $this->otherTenant);
    $totals = $this->getJson(DL_API.'/pfn?as_of=2026-01-15')->assertOk()->json('data.totals');

    expect($totals['gross_debt'])->toBe('0.00')->and($totals['weighted_average_cost_of_debt_percent'])->toBe('0.0000');
});

test('the liquidity forecast source lists the open installments as principal and interest and the commissions', function (): void {
    $loan = dlCreateLoan($this);
    dlCreateLease($this, ['start_date' => '2026-07-01']);
    dlCreateGuarantee($this);

    // The first installment is posted: it leaves the forecast.
    $this->postJson(DL_API.'/loans/'.$loan.'/installments/post')->assertOk();

    $context = new SourceContext(
        (string) $this->tenant->id,
        'EUR',
        CarbonImmutable::parse('2026-06-15'),
        CarbonImmutable::parse('2026-12-31'),
        LiquiditySettings::current('IT'),
    );
    $flows = (new DebtAndLeasingFlowSource)->flows($context);
    $byCategory = [];
    foreach ($flows as $flow) {
        $byCategory[$flow->category] = ($byCategory[$flow->category] ?? 0) + 1;
    }

    // Loan: installments 2..12 are open (11 principal + 11 interest), the lease pays from July (7 rows of 2026),
    // the guarantee has the commissions due on 2026-07-10 and 2026-10-10 (plus the overdue ones, not paid yet).
    expect($byCategory['debt_principal'])->toBe(11)
        ->and($byCategory['debt_interest'])->toBe(11)
        ->and($byCategory['lease'])->toBe(6)
        ->and($byCategory['other'])->toBeGreaterThanOrEqual(2);

    foreach ($flows as $flow) {
        expect($flow->direction)->toBe('outflow')->and($flow->date->greaterThanOrEqualTo($context->start))->toBeTrue();
    }
});
