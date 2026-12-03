<?php

declare(strict_types=1);

use Modules\BillsPortfolio\Domain\Data\PostingPlan;
use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Enums\PortfolioAccountRole;
use Modules\BillsPortfolio\Domain\Enums\PortfolioListType;
use Modules\BillsPortfolio\Domain\Enums\StampStatus;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\AmountInWords;
use Modules\BillsPortfolio\Domain\Services\BillDiscountCalculator;
use Modules\BillsPortfolio\Domain\Services\EffectStateMachine;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Domain\Services\StampDutyCalculator;

// --- Money ---

test('money arithmetic is exact at two decimals and rounds half up', function (): void {
    expect(Money::add('0.10', '0.20'))->toBe('0.30')
        ->and(Money::sub('10.00', '0.01'))->toBe('9.99')
        ->and(Money::halfUp('1.005'))->toBe('1.01')
        ->and(Money::halfUp('1.004'))->toBe('1.00')
        ->and(Money::compare('2.00', '2.00'))->toBe(0)
        ->and(Money::isPositive('0.00'))->toBeFalse()
        ->and(Money::isZero('0.00'))->toBeTrue()
        ->and(Money::sum(['1.10', '2.20', '3.30']))->toBe('6.60');
});

test('percentages, per mille and interest use the day basis they are given', function (): void {
    expect(Money::percent('10000.00', '0.1'))->toBe('10.00')
        ->and(Money::perMille('1000.00', '12'))->toBe('12.00')
        ->and(Money::interest('10000.00', '6', 32, 360))->toBe('53.33')
        ->and(Money::interest('10000.00', '6', 32, 365))->toBe('52.60');
});

// --- Stamp duty ---

test('the bill stamp duty is 12 per mille on the pagherò and 11 per mille on the accepted draft, rounded up per 100 euro', function (): void {
    expect(StampDutyCalculator::expected('1000.00', '12'))->toBe('12.00')
        ->and(StampDutyCalculator::expected('1000.50', '12'))->toBe('13.20')
        ->and(StampDutyCalculator::expected('1000.00', '11'))->toBe('11.00')
        ->and(StampDutyCalculator::expected('99.00', '12'))->toBe('1.20');
});

test('no stamp duty is due at a zero rate or a zero amount, and a minimum applies', function (): void {
    expect(StampDutyCalculator::expected('1000.00', '0'))->toBe('0.00')
        ->and(StampDutyCalculator::expected('0.00', '12'))->toBe('0.00')
        ->and(StampDutyCalculator::expected('50.00', '12', '100.00', '1.00'))->toBe('1.00');
});

test('the stamp duty is regular when the declared amount covers it and insufficient otherwise, with the shortfall', function (): void {
    expect(StampDutyCalculator::assess('12.00', '12.00'))->toBe(StampStatus::REGOLARE)
        ->and(StampDutyCalculator::assess('12.00', '15.00'))->toBe(StampStatus::REGOLARE)
        ->and(StampDutyCalculator::assess('12.00', '10.00'))->toBe(StampStatus::INSUFFICIENTE)
        ->and(StampDutyCalculator::assess('12.00', null))->toBe(StampStatus::INSUFFICIENTE)
        ->and(StampDutyCalculator::assess('0.00', null))->toBe(StampStatus::NON_DOVUTO)
        ->and(StampDutyCalculator::shortfall('12.00', '10.00'))->toBe('2.00')
        ->and(StampDutyCalculator::shortfall('12.00', '12.00'))->toBe('0.00')
        ->and(StampDutyCalculator::shortfall('12.00', null))->toBe('12.00');
});

// --- Discount, SBF, after collection, deposit ---

test('the discount list advances the whole nominal: net = nominal - interest - commission', function (): void {
    $quote = BillDiscountCalculator::quote(PortfolioListType::DISTINTA_SCONTO, '10000.00', '2028-03-31', '2028-03-01', '6', '100', 2, '0.1', '5', 'EUR');

    expect($quote)->toBe(['exposure' => '10000.00', 'bank_days' => 32, 'interest' => '53.33', 'commission' => '15.00', 'net' => '9931.67']);
});

test('the SBF list advances only the advance percentage of the nominal', function (): void {
    $quote = BillDiscountCalculator::quote(PortfolioListType::DISTINTA_SBF, '10000.00', '2028-03-31', '2028-03-01', '6', '80', 2, '0.1', '5', 'EUR');

    expect($quote['exposure'])->toBe('8000.00')
        ->and($quote['interest'])->toBe('42.67')
        ->and($quote['net'])->toBe('7942.33');
});

test('the after collection list credits nothing and charges no interest', function (): void {
    $quote = BillDiscountCalculator::quote(PortfolioListType::DISTINTA_DOPO_INCASSO, '10000.00', '2028-03-31', '2028-03-01', '6', '80', 2, '0.1', '5', 'EUR');

    expect($quote['exposure'])->toBe('0.00')
        ->and($quote['interest'])->toBe('0.00')
        ->and($quote['net'])->toBe('0.00')
        ->and($quote['commission'])->toBe('15.00');
});

test('the check deposit finances nothing and credits the cheque net of the commission at the value date', function (): void {
    $quote = BillDiscountCalculator::quote(PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI, '10000.00', '2028-03-01', '2028-03-01', '0', '0', 2, '0.1', '5', 'EUR');

    expect($quote['exposure'])->toBe('0.00')
        ->and($quote['bank_days'])->toBe(2)
        ->and($quote['net'])->toBe('9985.00')
        ->and(BillDiscountCalculator::valueDate('2028-03-01', 2))->toBe('2028-03-03');
});

test('the bank days never go negative and Swiss francs use a 365 day basis', function (): void {
    expect(BillDiscountCalculator::bankDays('2028-03-10', '2028-03-01', 0))->toBe(0)
        ->and(BillDiscountCalculator::bankDays('2028-03-10', '2028-03-01', 3))->toBe(3)
        ->and(BillDiscountCalculator::dayBasis('CHF'))->toBe(365)
        ->and(BillDiscountCalculator::dayBasis('EUR'))->toBe(360);
});

// --- State machine ---

test('a receivable in the vault can be endorsed, presented, renewed or collected', function (): void {
    $allowed = EffectStateMachine::allowed(EffectStatus::IN_PORTAFOGLIO, EffectDirection::ATTIVO);

    expect($allowed)->toContain(EffectStatus::GIRATO_A_FORNITORE, EffectStatus::PRESENTATO_ALLO_SCONTO, EffectStatus::PRESENTATO_AL_SBF, EffectStatus::PRESENTATO_AL_DOPO_INCASSO, EffectStatus::VERSATO_IN_BANCA, EffectStatus::RINNOVATO, EffectStatus::INCASSATO)
        ->and($allowed)->not->toContain(EffectStatus::INSOLUTO, EffectStatus::PROTESTATO, EffectStatus::RICHIAMATO);
});

test('what is with the bank or the supplier is collected, recalled, unpaid or protested', function (EffectStatus $from): void {
    expect(EffectStateMachine::allowed($from, EffectDirection::ATTIVO))->toBe([EffectStatus::INCASSATO, EffectStatus::RICHIAMATO, EffectStatus::INSOLUTO, EffectStatus::PROTESTATO]);
})->with([
    EffectStatus::GIRATO_A_FORNITORE,
    EffectStatus::PRESENTATO_ALLO_SCONTO,
    EffectStatus::PRESENTATO_AL_SBF,
    EffectStatus::PRESENTATO_AL_DOPO_INCASSO,
    EffectStatus::VERSATO_IN_BANCA,
]);

test('an unpaid effect can still be protested, collected or renewed, a protested one collected or renewed', function (): void {
    expect(EffectStateMachine::allowed(EffectStatus::INSOLUTO, EffectDirection::ATTIVO))->toBe([EffectStatus::PROTESTATO, EffectStatus::INCASSATO, EffectStatus::RINNOVATO])
        ->and(EffectStateMachine::allowed(EffectStatus::PROTESTATO, EffectDirection::ATTIVO))->toBe([EffectStatus::INCASSATO, EffectStatus::RINNOVATO]);
});

test('the final states accept no move', function (EffectStatus $final): void {
    expect(EffectStateMachine::allowed($final, EffectDirection::ATTIVO))->toBe([])
        ->and(EffectStateMachine::allowed($final, EffectDirection::PASSIVO))->toBe([]);
})->with([EffectStatus::INCASSATO, EffectStatus::PAGATO, EffectStatus::RINNOVATO, EffectStatus::RICHIAMATO]);

test('a payable bill is paid, renewed or protested and never endorsed or presented to the bank', function (): void {
    expect(EffectStateMachine::allowed(EffectStatus::IN_PORTAFOGLIO, EffectDirection::PASSIVO))->toBe([EffectStatus::PAGATO, EffectStatus::RINNOVATO, EffectStatus::PROTESTATO])
        ->and(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::GIRATO_A_FORNITORE, EffectType::CAMBIALE_PASSIVA))->toBeFalse()
        ->and(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::PAGATO, EffectType::CAMBIALE_PASSIVA))->toBeTrue();
});

test('cheques are deposited and never discounted, collected after or renewed, bills are never deposited', function (): void {
    expect(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::VERSATO_IN_BANCA, EffectType::ASSEGNO_BANCARIO))->toBeTrue()
        ->and(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::PRESENTATO_ALLO_SCONTO, EffectType::ASSEGNO_BANCARIO))->toBeFalse()
        ->and(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::PRESENTATO_AL_DOPO_INCASSO, EffectType::ASSEGNO_CIRCOLARE))->toBeFalse()
        ->and(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::RINNOVATO, EffectType::ASSEGNO_BANCARIO))->toBeFalse()
        ->and(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::PRESENTATO_AL_SBF, EffectType::ASSEGNO_BANCARIO))->toBeTrue()
        ->and(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::VERSATO_IN_BANCA, EffectType::TRATTA_ACCETTATA))->toBeFalse()
        ->and(EffectStateMachine::can(EffectStatus::IN_PORTAFOGLIO, EffectStatus::PRESENTATO_ALLO_SCONTO, EffectType::PAGHERO))->toBeTrue();
});

test('an illegal move raises the illegal_transition problem with its context', function (): void {
    try {
        EffectStateMachine::assert(EffectStatus::INCASSATO, EffectStatus::INSOLUTO, EffectType::PAGHERO);
        $this->fail('The move must be refused.');
    } catch (PortfolioException $exception) {
        expect($exception->errorCode())->toBe('illegal_transition')
            ->and($exception->context())->toMatchArray(['from' => 'INCASSATO', 'to' => 'INSOLUTO', 'type' => 'PAGHERO']);
    }
});

// --- Posting plans: double entry ---

/**
 * @param  list<array{string, string}>  $lines  [debit, credit]
 */
function bpPlan(array $lines): PostingPlan
{
    return new PostingPlan('t', 'c', '2028-03-01', 'BP', 'effect', 'e', 'test', null, array_map(
        static fn (array $row, int $index): array => ['key' => 'r:line'.$index, 'debit_amount' => $row[0], 'credit_amount' => $row[1], 'description' => 'line'],
        $lines,
        array_keys($lines),
    ));
}

test('a discount posting balances: bank net + interest + fees = nominal credited to the bills account', function (): void {
    $plan = bpPlan([['9931.67', '0.00'], ['53.33', '0.00'], ['15.00', '0.00'], ['0.00', '10000.00']]);

    expect($plan->totalDebit())->toBe('10000.00')->and($plan->totalCredit())->toBe('10000.00')->and($plan->isBalanced())->toBeTrue();
});

test('an unbalanced plan is detected', function (): void {
    expect(bpPlan([['100.00', '0.00'], ['0.00', '99.99']])->isBalanced())->toBeFalse();
});

test('every posting role has a default ledger account code and the normal balance of its type', function (): void {
    $codes = [];

    foreach (PortfolioAccountRole::cases() as $role) {
        $defaults = $role->defaults();
        $codes[] = $defaults['code'];

        expect($defaults['code'])->not->toBe('')
            ->and($defaults['name'])->not->toBe('')
            ->and($defaults['balance'])->toBe(in_array($defaults['type'], ['asset', 'expense'], true) ? 'debit' : 'credit');
    }

    expect(count(PortfolioAccountRole::cases()))->toBe(16)->and(count(array_unique($codes)))->toBe(16);
});

// --- Amount in words ---

test('the amount in words spells the whole part and gives the cents over one hundred', function (): void {
    expect(AmountInWords::of('1200.50', 'it'))->toBe('milleduecento/50')
        ->and(AmountInWords::of('12.00', 'en'))->toBe('twelve/00');
});
