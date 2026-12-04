<?php

declare(strict_types=1);

use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\MortgageRank;
use Modules\DebtAndLeasing\Domain\Services\Art96RolDeductibilityCalculator;
use Modules\DebtAndLeasing\Domain\Services\FiscalYearCalendar;
use Modules\DebtAndLeasing\Domain\Services\LeaseFinancialMethodCalculator;
use Modules\DebtAndLeasing\Domain\Strategies\DebtStrategyResolver;
use Modules\DebtAndLeasing\Domain\Strategies\ItOic12LeasingNotaIntegrativaStrategy;
use Modules\DebtAndLeasing\Domain\ValueObjects\LeaseTerms;
use Modules\DebtAndLeasing\Domain\ValueObjects\LoanTerms;

function dlOicLease(string $start = '2026-07-01', string $end = '2030-06-30'): LeaseTerms
{
    return new LeaseTerms('100000', '10000', '2000', 48, '5000', new DateTimeImmutable($start), new DateTimeImmutable($end));
}

function dlItalianTerms(LoanType $type = LoanType::MORTGAGE_IT, InterestType $interest = InterestType::FIXED, AmortizationMethod $method = AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT): LoanTerms
{
    return new LoanTerms($type, MortgageRank::FIRST_RANK, $method, AmortizationMode::DIRECT, $interest, '200000', 120);
}

test('the strategy is Italian and the resolver picks it for IT loans and for the OIC 12 lease', function (): void {
    $resolver = new DebtStrategyResolver;

    expect((new ItOic12LeasingNotaIntegrativaStrategy)->jurisdiction())->toBe(Jurisdiction::IT)
        ->and($resolver->forJurisdiction(Jurisdiction::IT))->toBeInstanceOf(ItOic12LeasingNotaIntegrativaStrategy::class)
        ->and($resolver->forLeasing(LeasingAccountingMethod::FINANCIAL_COMMITMENT_OIC12))->toBeInstanceOf(ItOic12LeasingNotaIntegrativaStrategy::class);
});

test('Italian loans reject the Swiss amortization, Swiss loan types and a SARON index', function (): void {
    $strategy = new ItOic12LeasingNotaIntegrativaStrategy;

    expect($strategy->validateLoan(dlItalianTerms()))->toBe([])
        ->and($strategy->validateLoan(dlItalianTerms(method: AmortizationMethod::SWISS_DIRECT_INDIRECT)))->toBe(['swiss_amortization_not_allowed'])
        ->and($strategy->validateLoan(dlItalianTerms(LoanType::SWISS_FIXED_RATE_MORTGAGE)))->toContain('loan_type_not_italian')
        ->and($strategy->validateLoan(dlItalianTerms(interest: InterestType::FLOATING_SARON_COMPOUND)))->toContain('saron_index_requires_saron_mortgage');
});

test('the maxicanone is deferred pro rata temporis on the exact contract days across fiscal years', function (): void {
    $calculator = new LeaseFinancialMethodCalculator;
    $terms = dlOicLease();
    $rows = $calculator->maxicanoneDeferral($terms, new FiscalYearCalendar);

    expect($calculator->totalContractDays($terms->startDate, $terms->endDate))->toBe(1461)
        ->and(array_column($rows, 'fiscal_year'))->toBe([2026, 2027, 2028, 2029, 2030])
        ->and(array_column($rows, 'days'))->toBe([184, 365, 366, 365, 181])
        ->and(array_column($rows, 'competence_amount'))->toBe(['1259.41', '2498.29', '2505.13', '2498.29', '1238.88'])
        ->and(array_column($rows, 'deferred_asset_end_of_year'))->toBe(['8740.59', '6242.30', '3737.17', '1238.88', '0.00'])
        ->and($rows[4]['cumulative_competence'])->toBe('10000.00');
});

test('a leap year gets one more day of the maxicanone than a normal year', function (): void {
    $rows = (new LeaseFinancialMethodCalculator)->maxicanoneDeferral(dlOicLease(), new FiscalYearCalendar);

    expect(bccomp($rows[2]['competence_amount'], $rows[1]['competence_amount'], 2))->toBe(1);
});

test('a fiscal year ending in June moves the year boundaries', function (): void {
    $calendar = new FiscalYearCalendar(6);

    expect($calendar->yearOf(new DateTimeImmutable('2026-06-30')))->toBe(2026)
        ->and($calendar->yearOf(new DateTimeImmutable('2026-07-01')))->toBe(2027)
        ->and($calendar->start(2027)->format('Y-m-d'))->toBe('2026-07-01')
        ->and($calendar->end(2027)->format('Y-m-d'))->toBe('2027-06-30');

    $rows = (new LeaseFinancialMethodCalculator)->maxicanoneDeferral(dlOicLease('2026-07-01', '2028-06-30'), $calendar);
    expect(array_column($rows, 'fiscal_year'))->toBe([2027, 2028])->and($rows[1]['cumulative_competence'])->toBe('10000.00');
});

test('the OIC 12 treatment is off balance sheet with the multi-year deferral and the total commitments', function (): void {
    $treatment = (new ItOic12LeasingNotaIntegrativaStrategy)->leaseTreatment(dlOicLease());

    expect($treatment['treatment'])->toBe('off_balance_sheet_commitment')
        ->and($treatment['standard'])->toBe('oic_12')
        ->and($treatment['total_contract_days'])->toBe(1461)
        ->and($treatment['maxicanone_deferral'])->toHaveCount(5)
        ->and($treatment['total_commitments'])->toBe('101000.00');
});

test('the Nota Integrativa table reconciles the patrimonial and the financial method year by year', function (): void {
    $table = (new ItOic12LeasingNotaIntegrativaStrategy)->notaIntegrativa(dlOicLease(), '24');

    expect(array_column($table, 'fiscal_year'))->toBe([2026, 2027, 2028, 2029, 2030])
        ->and($table[0])->toMatchArray([
            'implicit_asset_value' => '100000.00',
            'depreciation_of_year' => '12594.11',
            'net_book_value' => '87405.89',
            'implicit_liability' => '82368.06',
            'financial_charges' => '2368.06',
            'installments_paid' => '10000.00',
            'maxicanone_competence' => '1259.41',
            'deferred_maxicanone' => '8740.59',
            'patrimonial_cost' => '11259.41',
            'financial_method_cost' => '14962.17',
            'pre_tax_result_delta' => '-3702.76',
            'equity_effect_gross' => '-3702.76',
            'tax_effect' => '-888.66',
            'equity_effect_net' => '-2814.10',
        ])
        ->and($table[4]['net_book_value'])->toBe('0.00')
        ->and($table[4]['implicit_liability'])->toBe('0.00')
        ->and($table[4]['cumulative_depreciation'])->toBe('100000.00');
});

test('the equity effect equals the cumulated result delta until the redemption price is paid', function (): void {
    $table = (new ItOic12LeasingNotaIntegrativaStrategy)->notaIntegrativa(dlOicLease(), '0');

    foreach (array_slice($table, 0, 4) as $row) {
        expect($row['equity_effect_gross'])->toBe($row['cumulative_result_delta'])->and($row['tax_effect'])->toBe('0.00');
    }

    // At the end the asset is fully depreciated and the liability repaid: only the redemption price remains as a difference.
    expect($table[4]['equity_effect_gross'])->toBe('0.00')->and($table[4]['cumulative_result_delta'])->toBe('-5000.00');
});

test('the financial charges of all years add up to the total interest of the lease', function (): void {
    $calculator = new LeaseFinancialMethodCalculator;
    $terms = dlOicLease();
    $schedule = $calculator->liabilitySchedule($terms);
    $interest = '0.00';
    foreach ($schedule['rows'] as $row) {
        $interest = bcadd($interest, $row['interest'], 2);
    }
    $table = $calculator->notaIntegrativaTable($terms, new FiscalYearCalendar);
    $charges = '0.00';
    foreach ($table as $row) {
        $charges = bcadd($charges, (string) $row['financial_charges'], 2);
    }

    // 48 x 2000 + 5000 - 90000 of financed amount
    expect($interest)->toBe('11000.00')
        ->and(abs((float) bcsub($charges, $interest, 2)))->toBeLessThan(0.1);
});

test('the usury threshold is TEGM x 1.25 + 4 points capped at TEGM + 8 points', function (): void {
    $strategy = new ItOic12LeasingNotaIntegrativaStrategy;

    expect($strategy->usuryThreshold('2.00'))->toBe('6.500000')
        ->and($strategy->usuryThreshold('8.00'))->toBe('14.000000')
        ->and($strategy->usuryThreshold('20.00'))->toBe('28.000000')
        ->and($strategy->usuryThreshold('9.42'))->toBe('15.775000');
});

test('a loan above the threshold is flagged as usurious, near it as a warning, below it as respected', function (): void {
    $strategy = new ItOic12LeasingNotaIntegrativaStrategy;
    $terms = dlItalianTerms();

    $exceeded = $strategy->complianceFindings($terms, '6.60', '2.00');
    $close = $strategy->complianceFindings($terms, '6.00', '2.00');
    $respected = $strategy->complianceFindings($terms, '3.00', '2.00');
    $missing = $strategy->complianceFindings($terms, '3.00', null);

    expect($exceeded[0]['code'])->toBe('usury_threshold_exceeded')
        ->and($exceeded[0]['severity'])->toBe('critical')
        ->and($exceeded[0]['params'])->toBe(['effective_rate' => '6.60', 'threshold' => '6.500000', 'tegm' => '2.00'])
        ->and($close[0]['code'])->toBe('usury_threshold_close')
        ->and($respected[0]['code'])->toBe('usury_threshold_respected')
        ->and($missing[0]['code'])->toBe('tegm_reference_missing');
});

test('Art. 96 TUIR deducts interest up to 30 percent of the ROL and carries the excess forward', function (): void {
    $rows = (new ItOic12LeasingNotaIntegrativaStrategy)->rolDeductibility([
        ['fiscal_year' => 2026, 'interest_expense' => '50000', 'interest_income' => '1000', 'rol' => '100000'],
        ['fiscal_year' => 2027, 'interest_expense' => '10000', 'interest_income' => '0', 'rol' => '100000'],
    ]);

    expect($rows[0])->toMatchArray([
        'rol_capacity' => '30000.00',
        'deductible_interest' => '31000.00',
        'non_deductible_interest' => '19000.00',
        'closing_excess_interest' => '19000.00',
        'surplus_generated' => '0.00',
    ])
        ->and($rows[1])->toMatchArray([
            'opening_excess_interest' => '19000.00',
            'deductible_interest' => '29000.00',
            'closing_excess_interest' => '0.00',
            'surplus_generated' => '1000.00',
            'closing_surplus' => '1000.00',
        ]);
});

test('the unused ROL capacity is carried forward and consumed by a later year, oldest first, and expires after five years', function (): void {
    $calculator = new Art96RolDeductibilityCalculator;

    $rows = $calculator->simulate([
        ['fiscal_year' => 2026, 'interest_expense' => '10000', 'interest_income' => '0', 'rol' => '100000'],
        ['fiscal_year' => 2027, 'interest_expense' => '50000', 'interest_income' => '0', 'rol' => '100000'],
    ]);

    expect($rows[0]['surplus_generated'])->toBe('20000.00')
        ->and($rows[1]['surplus_used'])->toBe('20000.00')
        ->and($rows[1]['deductible_interest'])->toBe('50000.00')
        ->and($rows[1]['closing_excess_interest'])->toBe('0.00')
        ->and($rows[1]['closing_surplus'])->toBe('0.00');

    $expired = $calculator->simulate([
        ['fiscal_year' => 2033, 'interest_expense' => '45000', 'interest_income' => '0', 'rol' => '100000'],
    ], '0.00', [2026 => '20000']);

    expect($expired[0]['surplus_used'])->toBe('0.00')->and($expired[0]['closing_excess_interest'])->toBe('15000.00');

    $valid = $calculator->simulate([
        ['fiscal_year' => 2031, 'interest_expense' => '45000', 'interest_income' => '0', 'rol' => '100000'],
    ], '0.00', [2026 => '20000']);

    expect($valid[0]['surplus_used'])->toBe('15000.00')->and($valid[0]['closing_excess_interest'])->toBe('0.00')->and($valid[0]['closing_surplus'])->toBe('5000.00');
});

test('interest income offsets the expense first and a negative ROL gives no capacity', function (): void {
    $calculator = new Art96RolDeductibilityCalculator;
    $rows = $calculator->simulate([
        ['fiscal_year' => 2026, 'interest_expense' => '5000', 'interest_income' => '8000', 'rol' => '-1000'],
        ['fiscal_year' => 2027, 'interest_expense' => '4000', 'interest_income' => '0', 'rol' => '-50'],
    ]);

    expect($rows[0]['deductible_interest'])->toBe('5000.00')
        ->and($rows[0]['rol_capacity'])->toBe('0.00')
        ->and($rows[1]['deductible_interest'])->toBe('0.00')
        ->and($rows[1]['closing_excess_interest'])->toBe('4000.00');
});
