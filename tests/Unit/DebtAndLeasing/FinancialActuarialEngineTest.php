<?php

declare(strict_types=1);

use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\DayCountConvention;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\ValueObjects\ScheduleSpec;

function dlSpec(AmortizationMethod $method, DayCountConvention $dayCount = DayCountConvention::THIRTY_E_360, string $rate = '6.00', int $installments = 12, string $principal = '100000', array $extra = []): ScheduleSpec
{
    return new ScheduleSpec(
        principal: $principal,
        disbursementDate: new DateTimeImmutable('2026-01-01'),
        firstInstallmentDate: new DateTimeImmutable('2026-02-01'),
        installments: $installments,
        frequency: InstallmentFrequency::MONTHLY,
        method: $method,
        dayCount: $dayCount,
        fixedAnnualRatePercent: $rate,
        amortizationMode: $extra['mode'] ?? AmortizationMode::DIRECT,
        amortizingAmount: $extra['amortizing'] ?? null,
        amortizationInstallments: $extra['amortizationInstallments'] ?? null,
    );
}

/**
 * @param  list<array<string, mixed>>  $rows
 */
function dlSum(array $rows, string $field): string
{
    $sum = '0.00';
    foreach ($rows as $row) {
        $sum = bcadd($sum, (string) $row[$field], 2);
    }

    return $sum;
}

test('half-up rounding works on both signs and never returns a negative zero', function (): void {
    $engine = new FinancialActuarialEngine;

    expect($engine->round('1.005'))->toBe('1.01')
        ->and($engine->round('-1.005'))->toBe('-1.01')
        ->and($engine->round('2.994'))->toBe('2.99')
        ->and($engine->round('-0.001'))->toBe('0.00')
        ->and($engine->round('0.1234565', 6))->toBe('0.123457');
});

test('the day count conventions give the actual days, the 30E/360 days and their year basis', function (): void {
    $engine = new FinancialActuarialEngine;
    $from = new DateTimeImmutable('2026-01-31');
    $to = new DateTimeImmutable('2026-03-31');

    expect($engine->accrualDays($from, $to, DayCountConvention::ACT_360))->toBe(59)
        ->and($engine->accrualDays($from, $to, DayCountConvention::ACT_365))->toBe(59)
        ->and($engine->accrualDays($from, $to, DayCountConvention::THIRTY_E_360))->toBe(60)
        ->and($engine->yearBasis(DayCountConvention::ACT_360))->toBe(360)
        ->and($engine->yearBasis(DayCountConvention::ACT_365))->toBe(365)
        ->and($engine->yearBasis(DayCountConvention::THIRTY_E_360))->toBe(360)
        ->and($engine->accruedInterest('100000', '6', $from, $to, DayCountConvention::ACT_360))->toBe('983.33')
        ->and($engine->accruedInterest('100000', '6', $from, $to, DayCountConvention::ACT_365))->toBe('969.86')
        ->and($engine->accruedInterest('100000', '6', $from, $to, DayCountConvention::THIRTY_E_360))->toBe('1000.00');
});

test('month arithmetic keeps the day anchor and clamps to the end of the month', function (): void {
    $engine = new FinancialActuarialEngine;
    $anchor = new DateTimeImmutable('2026-01-31');

    expect($engine->addMonthsClamped($anchor, 1)->format('Y-m-d'))->toBe('2026-02-28')
        ->and($engine->addMonthsClamped($anchor, 2)->format('Y-m-d'))->toBe('2026-03-31')
        ->and($engine->addMonthsClamped($anchor, 13)->format('Y-m-d'))->toBe('2027-02-28')
        ->and($engine->addMonthsClamped(new DateTimeImmutable('2028-01-31'), 1)->format('Y-m-d'))->toBe('2028-02-29');
});

test('the French plan has a constant installment, declining interest and closes on zero', function (): void {
    $rows = (new FinancialActuarialEngine)->buildSchedule(dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT));

    expect($rows)->toHaveCount(12)
        ->and($rows[0]['total_installment_amount'])->toBe('8606.64')
        ->and($rows[1]['total_installment_amount'])->toBe('8606.64')
        ->and($rows[0]['interest_share'])->toBe('500.00')
        ->and(bccomp($rows[1]['interest_share'], $rows[0]['interest_share'], 2))->toBe(-1)
        ->and(bccomp($rows[1]['principal_share'], $rows[0]['principal_share'], 2))->toBe(1)
        ->and(dlSum($rows, 'principal_share'))->toBe('100000.00')
        ->and(dlSum($rows, 'interest_share'))->toBe('3279.73')
        ->and($rows[11]['closing_principal'])->toBe('0.00')
        ->and($rows[11]['total_installment_amount'])->toBe('8606.69');
});

test('the Italian plan has a constant principal and a declining installment', function (): void {
    $rows = (new FinancialActuarialEngine)->buildSchedule(dlSpec(AmortizationMethod::ITALIAN_CONSTANT_PRINCIPAL));

    expect($rows[0]['principal_share'])->toBe('8333.33')
        ->and($rows[0]['total_installment_amount'])->toBe('8833.33')
        ->and($rows[11]['total_installment_amount'])->toBe('8375.00')
        ->and(dlSum($rows, 'principal_share'))->toBe('100000.00')
        ->and(dlSum($rows, 'interest_share'))->toBe('3250.00')
        ->and($rows[11]['closing_principal'])->toBe('0.00');
});

test('for the same loan the French plan costs more interest than the Italian one', function (): void {
    $engine = new FinancialActuarialEngine;
    $french = dlSum($engine->buildSchedule(dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT)), 'interest_share');
    $italian = dlSum($engine->buildSchedule(dlSpec(AmortizationMethod::ITALIAN_CONSTANT_PRINCIPAL)), 'interest_share');

    expect(bccomp($french, $italian, 2))->toBe(1);
});

test('ACT/360, ACT/365 and 30E/360 produce different interest on the same plan', function (): void {
    $engine = new FinancialActuarialEngine;
    $act360 = dlSum($engine->buildSchedule(dlSpec(AmortizationMethod::ITALIAN_CONSTANT_PRINCIPAL, DayCountConvention::ACT_360)), 'interest_share');
    $act365 = dlSum($engine->buildSchedule(dlSpec(AmortizationMethod::ITALIAN_CONSTANT_PRINCIPAL, DayCountConvention::ACT_365)), 'interest_share');
    $thirty = dlSum($engine->buildSchedule(dlSpec(AmortizationMethod::ITALIAN_CONSTANT_PRINCIPAL, DayCountConvention::THIRTY_E_360)), 'interest_share');

    expect($thirty)->toBe('3250.00')
        ->and(bccomp($act360, $thirty, 2))->toBe(1)
        ->and(bccomp($act360, $act365, 2))->toBe(1)
        ->and($act365)->not->toBe($thirty);
});

test('a floating plan takes the rate of every period from the provider and recalculates the installment on a rate change', function (): void {
    $engine = new FinancialActuarialEngine;
    $rates = ['2026-02-01' => '3.00', '2026-03-01' => '3.00', '2026-04-01' => '6.00'];
    $rows = $engine->buildSchedule(
        dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT, installments: 6),
        static fn (DateTimeImmutable $from, DateTimeImmutable $to): string => $rates[$to->format('Y-m-d')] ?? '6.00',
    );

    expect($rows[0]['applied_annual_rate_percent'])->toBe('3.000000')
        ->and($rows[1]['total_installment_amount'])->toBe($rows[0]['total_installment_amount'])
        ->and($rows[2]['applied_annual_rate_percent'])->toBe('6.000000')
        ->and(bccomp($rows[2]['total_installment_amount'], $rows[1]['total_installment_amount'], 2))->toBe(1)
        ->and($rows[5]['closing_principal'])->toBe('0.00');
});

test('a recalculation keeps the numbering and the date anchor of the installments already behind', function (): void {
    $engine = new FinancialActuarialEngine;
    $spec = new ScheduleSpec(
        principal: '50000',
        disbursementDate: new DateTimeImmutable('2026-03-31'),
        firstInstallmentDate: new DateTimeImmutable('2026-01-31'),
        installments: 3,
        frequency: InstallmentFrequency::MONTHLY,
        method: AmortizationMethod::ITALIAN_CONSTANT_PRINCIPAL,
        dayCount: DayCountConvention::THIRTY_E_360,
        fixedAnnualRatePercent: '4',
        installmentOffset: 3,
        anchorDate: new DateTimeImmutable('2026-01-31'),
    );
    $rows = $engine->buildSchedule($spec);

    expect(array_column($rows, 'installment_number'))->toBe([4, 5, 6])
        ->and(array_column($rows, 'due_date'))->toBe(['2026-04-30', '2026-05-31', '2026-06-30']);
});

test('the Swiss second rank amortizes directly in the horizon and the first rank is a bullet', function (): void {
    $engine = new FinancialActuarialEngine;
    $bullet = $engine->buildSchedule(dlSpec(AmortizationMethod::SWISS_DIRECT_INDIRECT, DayCountConvention::ACT_360, '1.5', 12));
    $second = $engine->buildSchedule(dlSpec(AmortizationMethod::SWISS_DIRECT_INDIRECT, DayCountConvention::ACT_360, '1.5', 12, '120000', ['amortizing' => '60000', 'amortizationInstallments' => 6]));

    expect($bullet[0]['principal_share'])->toBe('0.00')
        ->and($bullet[10]['closing_principal'])->toBe('100000.00')
        ->and($bullet[11]['principal_share'])->toBe('100000.00')
        ->and($second[0]['principal_share'])->toBe('10000.00')
        ->and($second[5]['closing_principal'])->toBe('60000.00')
        ->and($second[6]['principal_share'])->toBe('0.00')
        ->and($second[11]['closing_principal'])->toBe('0.00')
        ->and(dlSum($second, 'principal_share'))->toBe('120000.00');
});

test('the Swiss indirect amortization keeps the debt flat and tracks the pillar contributions', function (): void {
    $engine = new FinancialActuarialEngine;
    $rows = $engine->buildSchedule(dlSpec(AmortizationMethod::SWISS_DIRECT_INDIRECT, DayCountConvention::ACT_360, '1.5', 12, '120000', ['amortizing' => '60000', 'amortizationInstallments' => 6, 'mode' => AmortizationMode::INDIRECT]));

    expect($rows[0]['principal_share'])->toBe('0.00')
        ->and($rows[0]['indirect_amortization_contribution'])->toBe('10000.00')
        ->and($rows[5]['closing_principal'])->toBe('120000.00')
        ->and(dlSum($rows, 'indirect_amortization_contribution'))->toBe('60000.00')
        ->and($rows[11]['closing_principal'])->toBe('0.00');
});

test('SARON compounded in arrears matches the closed form on a flat curve and the observation shift differs by a hair', function (): void {
    $engine = new FinancialActuarialEngine;
    $fixings = [];
    for ($day = new DateTimeImmutable('2026-01-01'); $day < new DateTimeImmutable('2026-04-30'); $day = $day->modify('+1 day')) {
        if ((int) $day->format('N') < 6) {
            $fixings[$day->format('Y-m-d')] = '1.00';
        }
    }
    $from = new DateTimeImmutable('2026-02-01');
    $to = new DateTimeImmutable('2026-03-01');

    $lookback = $engine->compoundedSaron($fixings, $from, $to, 5, false);
    $shift = $engine->compoundedSaron($fixings, $from, $to, 5, true);

    expect($lookback['days'])->toBe(28)
        ->and($lookback['compounded_rate_percent'])->toBe('1.000365')
        ->and($shift['compounded_rate_percent'])->toBe('1.000363')
        ->and($shift['compounded_rate_percent'])->not->toBe($lookback['compounded_rate_percent']);
});

test('SARON lookback takes the fixing five business days earlier', function (): void {
    $engine = new FinancialActuarialEngine;
    $fixings = [];
    for ($day = new DateTimeImmutable('2026-01-01'); $day < new DateTimeImmutable('2026-03-31'); $day = $day->modify('+1 day')) {
        if ((int) $day->format('N') < 6) {
            // The rate steps up on 2026-02-10.
            $fixings[$day->format('Y-m-d')] = $day >= new DateTimeImmutable('2026-02-10') ? '2.00' : '1.00';
        }
    }
    $window = static fn (bool $shift, int $lookback): string => $engine->compoundedSaron($fixings, new DateTimeImmutable('2026-02-10'), new DateTimeImmutable('2026-02-17'), $lookback, $shift)['compounded_rate_percent'];

    // With a 5 business day lookback the whole week still sees the 1 % fixings; without lookback it sees 2 %.
    expect($window(false, 5))->toBe('1.000071')
        ->and($window(false, 0))->toBe('2.000286');
});

test('a missing fixing is reported and a flat projection is used after the last one', function (): void {
    $engine = new FinancialActuarialEngine;

    expect(fn () => $engine->compoundedSaron([], new DateTimeImmutable('2026-02-01'), new DateTimeImmutable('2026-03-01')))->toThrow(DomainException::class, 'missing_fixing');

    $projected = $engine->compoundedSaron(['2026-01-02' => '0.50'], new DateTimeImmutable('2026-02-02'), new DateTimeImmutable('2026-03-02'), 5, false);
    expect($projected['compounded_rate_percent'])->toStartWith('0.50');

    expect(fn () => $engine->compoundedSaron(['2026-01-02' => '0.50'], new DateTimeImmutable('2026-02-02'), new DateTimeImmutable('2026-03-02'), 5, false, false))->toThrow(DomainException::class, 'missing_fixing');
});

test('the all-in rate applies the floor to the index, the spread in bps and the cap to the total', function (): void {
    $engine = new FinancialActuarialEngine;

    expect($engine->allInRate('-0.25', '95', '0'))->toBe('0.950000')
        ->and($engine->allInRate('2.00', '150'))->toBe('3.500000')
        ->and($engine->allInRate('5.00', '200', null, '6.00'))->toBe('6.000000');
});

test('the lease implicit rate solves the IRR of financed amount, installments and redemption price', function (): void {
    $engine = new FinancialActuarialEngine;
    $result = $engine->leaseImplicitRate('100000', '10000', '2000', 48, '5000');

    expect($result['financed_amount'])->toBe('90000.00')
        ->and($result['annual_rate_percent'])->toBe('5.647721');

    // The present value of the flows at the solved periodic rate is zero within a cent.
    $flows = ['-90000.00', ...array_fill(0, 47, '2000.00'), '7000.00'];
    expect(abs((float) $engine->presentValue($flows, $result['periodic_rate'])))->toBeLessThan(0.01);
});

test('the IRR solver handles a zero-rate lease and rejects flows without a sign change', function (): void {
    $engine = new FinancialActuarialEngine;

    expect($engine->leaseImplicitRate('12000', '0', '1000', 12, '0')['annual_rate_percent'])->toBe('0.000000')
        ->and(fn () => $engine->periodicIrr(['100.00', '100.00']))->toThrow(DomainException::class, 'irr_not_solvable');
});

test('the effective annual rate (TAEG) exceeds the nominal rate when costs are paid upfront', function (): void {
    $engine = new FinancialActuarialEngine;
    $rows = $engine->buildSchedule(dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT));
    $totals = array_map(static fn (array $row): string => $row['total_installment_amount'], $rows);

    $withoutCosts = $engine->effectiveAnnualRate('100000', '0', $totals, InstallmentFrequency::MONTHLY);
    $withCosts = $engine->effectiveAnnualRate('100000', '500', $totals, InstallmentFrequency::MONTHLY);

    expect($withoutCosts)->toBe('6.167806')
        ->and($withCosts)->toBe('7.164706')
        ->and(bccomp($withCosts, $withoutCosts, 6))->toBe(1);
});

test('the early payoff computes residual, accrued interest, penalty and the interest that is avoided', function (): void {
    $engine = new FinancialActuarialEngine;
    $rows = $engine->buildSchedule(dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT, DayCountConvention::ACT_360));
    $payoff = $engine->earlyPayoff($rows, new DateTimeImmutable('2026-06-15'), '1.00', '6.00', DayCountConvention::ACT_360);

    expect($payoff['last_paid_installment'])->toBe(5)
        ->and($payoff['remaining_installments'])->toBe(7)
        ->and($payoff['residual_principal'])->toBe('59070.66')
        ->and($payoff['accrued_interest'])->toBe('137.83')
        ->and($payoff['penalty_amount'])->toBe('590.71')
        ->and($payoff['total_payoff'])->toBe('59799.20')
        ->and($payoff['future_interest_avoided'])->toBe('1071.27');
});

test('the early payoff before the first installment owes the whole principal', function (): void {
    $engine = new FinancialActuarialEngine;
    $rows = $engine->buildSchedule(dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT));
    $payoff = $engine->earlyPayoff($rows, new DateTimeImmutable('2026-01-15'), '0', '6.00', DayCountConvention::THIRTY_E_360);

    expect($payoff['last_paid_installment'])->toBe(0)
        ->and($payoff['residual_principal'])->toBe('100000.00')
        ->and($payoff['accrued_interest'])->toBe('233.33')
        ->and($payoff['remaining_installments'])->toBe(12);
});

test('a renegotiation to a lower rate lowers the installment and the remaining interest', function (): void {
    $engine = new FinancialActuarialEngine;
    $template = dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT, DayCountConvention::THIRTY_E_360);
    $rows = $engine->buildSchedule($template);
    $result = $engine->renegotiate($rows, new DateTimeImmutable('2026-04-01'), '3.00', null, $template, '200.00');

    expect($result['current']['installments'])->toBe(9)
        ->and($result['renegotiated']['installments'])->toBe(9)
        ->and(bccomp($result['renegotiated']['next_installment'], $result['current']['next_installment'], 2))->toBe(-1)
        ->and(bccomp($result['interest_delta'], '0', 2))->toBe(-1)
        ->and($result['renegotiated']['schedule'][0]['installment_number'])->toBe(4)
        ->and($result['renegotiated']['schedule'][0]['due_date'])->toBe('2026-05-01')
        ->and($result['renegotiated']['schedule'][8]['closing_principal'])->toBe('0.00');
});

test('a renegotiation can stretch the remaining term', function (): void {
    $engine = new FinancialActuarialEngine;
    $template = dlSpec(AmortizationMethod::ITALIAN_CONSTANT_PRINCIPAL, DayCountConvention::THIRTY_E_360);
    $rows = $engine->buildSchedule($template);
    $result = $engine->renegotiate($rows, new DateTimeImmutable('2026-06-01'), '6.00', 12, $template);

    expect($result['renegotiated']['installments'])->toBe(12)
        ->and(bccomp($result['renegotiated']['next_installment'], $result['current']['next_installment'], 2))->toBe(-1)
        ->and(bccomp($result['interest_delta'], '0', 2))->toBe(1);
});

test('invalid inputs are rejected', function (): void {
    $engine = new FinancialActuarialEngine;

    expect(fn () => $engine->buildSchedule(dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT, installments: 0)))->toThrow(DomainException::class, 'invalid_installments')
        ->and(fn () => $engine->buildSchedule(dlSpec(AmortizationMethod::FRENCH_CONSTANT_INSTALLMENT, principal: '0')))->toThrow(DomainException::class, 'invalid_principal')
        ->and(fn () => $engine->leaseImplicitRate('1000', '1000', '100', 10, '0'))->toThrow(DomainException::class, 'invalid_principal')
        ->and(fn () => $engine->earlyPayoff([], new DateTimeImmutable('2026-01-01'), '0', '1', DayCountConvention::ACT_360))->toThrow(DomainException::class, 'empty_schedule');
});
