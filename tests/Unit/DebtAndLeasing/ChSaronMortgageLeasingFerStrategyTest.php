<?php

declare(strict_types=1);

use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\MortgageRank;
use Modules\DebtAndLeasing\Domain\Strategies\ChSaronMortgageLeasingFerStrategy;
use Modules\DebtAndLeasing\Domain\Strategies\DebtStrategyResolver;
use Modules\DebtAndLeasing\Domain\ValueObjects\LeaseTerms;
use Modules\DebtAndLeasing\Domain\ValueObjects\LoanTerms;

function dlSwissTerms(MortgageRank $rank, ?int $amortizationMonths, AmortizationMethod $method = AmortizationMethod::SWISS_DIRECT_INDIRECT, ?string $amortizing = '60000', array $overrides = []): LoanTerms
{
    return new LoanTerms(
        loanType: $overrides['loanType'] ?? LoanType::SWISS_SARON_MORTGAGE,
        mortgageRank: $rank,
        method: $method,
        amortizationMode: AmortizationMode::DIRECT,
        interestType: $overrides['interestType'] ?? InterestType::FLOATING_SARON_COMPOUND,
        principal: '300000',
        durationMonths: 240,
        amortizationMonths: $amortizationMonths,
        amortizingAmount: $amortizing,
        disbursementDate: new DateTimeImmutable('2026-01-01'),
        borrowerRetirementDate: $overrides['retirement'] ?? null,
    );
}

test('the strategy is Swiss and the resolver picks it for CH loans and for the IFRS 16 / FER 13 lease', function (): void {
    $strategy = new ChSaronMortgageLeasingFerStrategy;
    $resolver = new DebtStrategyResolver;

    expect($strategy->jurisdiction())->toBe(Jurisdiction::CH)
        ->and($resolver->forJurisdiction(Jurisdiction::CH))->toBeInstanceOf(ChSaronMortgageLeasingFerStrategy::class)
        ->and($resolver->forLeasing(LeasingAccountingMethod::PATRIMONIAL_IFRS16_SWISS_GAAP))->toBeInstanceOf(ChSaronMortgageLeasingFerStrategy::class);
});

test('a first rank mortgage is a valid bullet and a second rank amortizing within 15 years is valid', function (): void {
    $strategy = new ChSaronMortgageLeasingFerStrategy;

    expect($strategy->validateLoan(dlSwissTerms(MortgageRank::FIRST_RANK, null, AmortizationMethod::SWISS_DIRECT_INDIRECT, null)))->toBe([])
        ->and($strategy->validateLoan(dlSwissTerms(MortgageRank::SECOND_RANK, 180)))->toBe([])
        ->and($strategy->validateLoan(dlSwissTerms(MortgageRank::SECOND_RANK, 120)))->toBe([]);
});

test('a second rank amortization longer than 15 years is refused', function (): void {
    $violations = (new ChSaronMortgageLeasingFerStrategy)->validateLoan(dlSwissTerms(MortgageRank::SECOND_RANK, 181));

    expect($violations)->toBe(['second_rank_amortization_exceeds_15_years']);
});

test('a second rank without an amortization plan is refused', function (): void {
    $strategy = new ChSaronMortgageLeasingFerStrategy;

    expect($strategy->validateLoan(dlSwissTerms(MortgageRank::SECOND_RANK, null)))->toContain('second_rank_requires_amortization')
        ->and($strategy->validateLoan(dlSwissTerms(MortgageRank::SECOND_RANK, 120, AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT)))->toContain('second_rank_requires_amortization')
        ->and($strategy->validateLoan(dlSwissTerms(MortgageRank::SECOND_RANK, 120, AmortizationMethod::SWISS_DIRECT_INDIRECT, '0')))->toContain('second_rank_requires_amortization');
});

test('the second rank amortization must end before the retirement of the borrower', function (): void {
    $strategy = new ChSaronMortgageLeasingFerStrategy;

    expect($strategy->validateLoan(dlSwissTerms(MortgageRank::SECOND_RANK, 120, overrides: ['retirement' => new DateTimeImmutable('2030-01-01')])))->toBe(['second_rank_amortization_after_retirement'])
        ->and($strategy->validateLoan(dlSwissTerms(MortgageRank::SECOND_RANK, 120, overrides: ['retirement' => new DateTimeImmutable('2036-01-01')])))->toBe([]);
});

test('a Swiss mortgage needs a rank and the index must match the loan type', function (): void {
    $strategy = new ChSaronMortgageLeasingFerStrategy;

    expect($strategy->validateLoan(dlSwissTerms(MortgageRank::NONE, null)))->toContain('swiss_mortgage_requires_rank')
        ->and($strategy->validateLoan(dlSwissTerms(MortgageRank::FIRST_RANK, null, overrides: ['interestType' => InterestType::FIXED])))->toContain('saron_mortgage_requires_saron_index')
        ->and($strategy->validateLoan(dlSwissTerms(MortgageRank::FIRST_RANK, null, overrides: ['loanType' => LoanType::SWISS_FIXED_RATE_MORTGAGE])))->toContain('fixed_mortgage_requires_fixed_rate')
        ->and($strategy->validateLoan(dlSwissTerms(MortgageRank::FIRST_RANK, null, overrides: ['loanType' => LoanType::MORTGAGE_IT])))->toContain('loan_type_not_swiss');
});

test('the SARON index of a period is the compounded rate and EURIBOR is set in advance', function (): void {
    $strategy = new ChSaronMortgageLeasingFerStrategy;
    $saron = [];
    for ($day = new DateTimeImmutable('2026-01-01'); $day < new DateTimeImmutable('2026-04-30'); $day = $day->modify('+1 day')) {
        if ((int) $day->format('N') < 6) {
            $saron[$day->format('Y-m-d')] = '1.00';
        }
    }

    expect($strategy->indexRate(InterestType::FLOATING_SARON_COMPOUND, $saron, new DateTimeImmutable('2026-02-01'), new DateTimeImmutable('2026-03-01'), 5, false))->toBe('1.000365')
        ->and($strategy->indexRate(InterestType::FLOATING_EURIBOR_3M, ['2026-01-01' => '2.10', '2026-02-01' => '2.20', '2026-03-01' => '2.30'], new DateTimeImmutable('2026-02-15'), new DateTimeImmutable('2026-03-15')))->toBe('2.200000')
        ->and($strategy->indexRate(InterestType::FIXED, [], new DateTimeImmutable('2026-02-01'), new DateTimeImmutable('2026-03-01')))->toBe('0.000000')
        ->and(fn () => $strategy->indexRate(InterestType::FLOATING_EURIBOR_3M, ['2026-03-01' => '2.30'], new DateTimeImmutable('2026-02-15'), new DateTimeImmutable('2026-03-15')))->toThrow(DomainException::class, 'missing_fixing');
});

test('the lease is capitalized: right-of-use asset and liability split every installment into interest and reduction', function (): void {
    $terms = new LeaseTerms('100000', '10000', '2000', 48, '5000', new DateTimeImmutable('2026-01-01'), new DateTimeImmutable('2029-12-31'));
    $treatment = (new ChSaronMortgageLeasingFerStrategy)->leaseTreatment($terms);

    expect($treatment['treatment'])->toBe('on_balance_sheet')
        ->and($treatment['standard'])->toBe('swiss_gaap_fer_13')
        ->and($treatment['implicit_rate_percent'])->toBe('5.647721')
        ->and($treatment['initial_recognition'])->toBe(['right_of_use_asset' => '100000.00', 'lease_liability' => '90000.00', 'initial_payment' => '10000.00'])
        ->and($treatment['periods'])->toHaveCount(48);

    $reduction = '0.00';
    $depreciation = '0.00';
    foreach ($treatment['periods'] as $period) {
        $reduction = bcadd($reduction, $period['principal_reduction'], 2);
        $depreciation = bcadd($depreciation, $period['depreciation'], 2);
        expect(bcadd($period['principal_reduction'], $period['interest'], 2))->toBe($period['payment']);
    }

    expect($reduction)->toBe('90000.00')
        ->and($depreciation)->toBe('100000.00')
        ->and($treatment['periods'][47]['closing_liability'])->toBe('0.00')
        ->and($treatment['periods'][47]['right_of_use_net_book_value'])->toBe('0.00')
        ->and($treatment['periods'][47]['payment'])->toBe('7000.00');
});

test('the interest of the first period is the liability at the implicit rate', function (): void {
    $terms = new LeaseTerms('100000', '10000', '2000', 48, '5000', new DateTimeImmutable('2026-01-01'), new DateTimeImmutable('2029-12-31'));
    $first = (new ChSaronMortgageLeasingFerStrategy)->leaseTreatment($terms)['periods'][0];

    expect($first['opening_liability'])->toBe('90000.00')
        ->and($first['interest'])->toBe('412.99')
        ->and($first['due_date'])->toBe('2026-02-01');
});

test('a quarterly lease uses quarterly dates and the quarterly periods per year for the annual rate', function (): void {
    $terms = new LeaseTerms('50000', '0', '4000', 14, '0', new DateTimeImmutable('2026-01-15'), new DateTimeImmutable('2029-07-14'), InstallmentFrequency::QUARTERLY);
    $treatment = (new ChSaronMortgageLeasingFerStrategy)->leaseTreatment($terms);

    expect($treatment['periods'][0]['due_date'])->toBe('2026-04-15')
        ->and($treatment['periods'][1]['due_date'])->toBe('2026-07-15')
        ->and($treatment['periods'])->toHaveCount(14)
        ->and(bccomp($treatment['implicit_rate_percent'], '0', 6))->toBe(1);
});

test('the findings explain the second rank deadline and the indirect amortization', function (): void {
    $strategy = new ChSaronMortgageLeasingFerStrategy;
    $findings = $strategy->complianceFindings(dlSwissTerms(MortgageRank::SECOND_RANK, 120), '1.20');

    expect(array_column($findings, 'code'))->toBe(['second_rank_amortization_deadline'])
        ->and($findings[0]['params'])->toBe(['months' => 120, 'max_months' => 180]);
});
