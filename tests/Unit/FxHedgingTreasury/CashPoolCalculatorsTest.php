<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Enums\DayCountConvention;
use Modules\FxHedgingTreasury\Domain\Enums\PoolingType;
use Modules\FxHedgingTreasury\Domain\Services\CashPoolSweepCalculator;
use Modules\FxHedgingTreasury\Domain\Services\HamburgScalarCalculator;

function fxhParticipant(string $id, string $balance, ?string $floor = null, ?string $ceiling = null): array
{
    return ['participant_id' => $id, 'balance' => $balance, 'floor' => $floor, 'ceiling' => $ceiling];
}

test('zero balancing sweeps every account to 0.00', function (): void {
    $plan = (new CashPoolSweepCalculator)->plan(PoolingType::PhysicalZeroBalancing, '0', [fxhParticipant('a', '1000'), fxhParticipant('b', '-400'), fxhParticipant('c', '0')]);

    expect($plan['transfers'][0])->toMatchArray(['transfer_amount' => '1000.00', 'balance_after' => '0.00', 'direction' => 'upstream', 'is_virtual' => false])
        ->and($plan['transfers'][1])->toMatchArray(['transfer_amount' => '-400.00', 'balance_after' => '0.00', 'direction' => 'downstream'])
        ->and($plan['transfers'][2])->toMatchArray(['transfer_amount' => '0.00', 'direction' => 'none'])
        ->and($plan['net_to_master'])->toBe('600.00')
        ->and($plan['upstream_total'])->toBe('1000.00')
        ->and($plan['downstream_total'])->toBe('400.00');
});

test('target balancing moves every account to the pool target', function (): void {
    $plan = (new CashPoolSweepCalculator)->plan(PoolingType::TargetBalancing, '500', [fxhParticipant('a', '1000'), fxhParticipant('b', '-400')]);

    expect($plan['transfers'][0])->toMatchArray(['transfer_amount' => '500.00', 'balance_after' => '500.00'])
        ->and($plan['transfers'][1])->toMatchArray(['transfer_amount' => '-900.00', 'balance_after' => '500.00', 'direction' => 'downstream']);
});

test('target balancing leaves an account alone inside its floor and ceiling band', function (): void {
    $plan = (new CashPoolSweepCalculator)->plan(PoolingType::TargetBalancing, '500', [
        fxhParticipant('inside', '1000', '200', '1500'),
        fxhParticipant('above', '2000', '200', '1500'),
        fxhParticipant('below', '100', '200', null),
    ]);

    expect($plan['transfers'][0])->toMatchArray(['transfer_amount' => '0.00', 'balance_after' => '1000.00', 'direction' => 'none'])
        ->and($plan['transfers'][1])->toMatchArray(['transfer_amount' => '1500.00', 'balance_after' => '500.00'])
        ->and($plan['transfers'][2])->toMatchArray(['transfer_amount' => '-400.00', 'balance_after' => '500.00']);
});

test('notional pooling moves no cash: the offset is virtual', function (): void {
    $plan = (new CashPoolSweepCalculator)->plan(PoolingType::NotionalPooling, '0', [fxhParticipant('a', '1000'), fxhParticipant('b', '-300')]);

    expect($plan['transfers'][0])->toMatchArray(['transfer_amount' => '1000.00', 'balance_after' => '1000.00', 'direction' => 'virtual', 'is_virtual' => true])
        ->and($plan['transfers'][1])->toMatchArray(['transfer_amount' => '-300.00', 'balance_after' => '-300.00', 'is_virtual' => true]);
});

test('the Hamburg method turns balances by value date into credit and debit numbers and interest ACT/360', function (): void {
    $movements = [
        ['value_date' => '2027-01-01', 'balance_after' => '1000'],
        ['value_date' => '2027-02-01', 'balance_after' => '400'],
        ['value_date' => '2027-03-01', 'balance_after' => '-200'],
    ];

    $statement = (new HamburgScalarCalculator)->statement($movements, '0', CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2027-03-31'), DayCountConvention::Act360, '2', '4');

    // 1000 x 31 / 100 = 310, 400 x 28 / 100 = 112 (credit 422), -200 x 31 / 100 = -62 (debit 62)
    expect($statement['intervals'])->toHaveCount(3)
        ->and($statement['intervals'][0])->toMatchArray(['from' => '2027-01-01', 'to' => '2027-01-31', 'days' => 31, 'balance' => '1000.00', 'numbers' => '310.0000', 'side' => 'credit'])
        ->and($statement['intervals'][2])->toMatchArray(['days' => 31, 'side' => 'debit', 'numbers' => '-62.0000'])
        ->and($statement['creditor_numbers'])->toBe('422.0000')
        ->and($statement['debtor_numbers'])->toBe('62.0000')
        // 422 x 2 / 360 = 2.34, 62 x 4 / 360 = 0.69
        ->and($statement['credit_interest'])->toBe('2.34')
        ->and($statement['debit_interest'])->toBe('0.69')
        ->and($statement['net_interest'])->toBe('1.65')
        ->and($statement['closing_balance'])->toBe('-200.00');
});

test('ACT/365 divides the numbers by 365', function (): void {
    $movements = [['value_date' => '2027-01-01', 'balance_after' => '1000'], ['value_date' => '2027-02-01', 'balance_after' => '400'], ['value_date' => '2027-03-01', 'balance_after' => '-200']];

    $statement = (new HamburgScalarCalculator)->statement($movements, '0', CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2027-03-31'), DayCountConvention::Act365, '2', '4');

    expect($statement['credit_interest'])->toBe('2.31')->and($statement['debit_interest'])->toBe('0.68')->and($statement['net_interest'])->toBe('1.63');
});

test('the opening balance carries the first interval when there is no movement', function (): void {
    $statement = (new HamburgScalarCalculator)->statement([], '500', CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2027-03-31'), DayCountConvention::Act360, '1', '3');

    // 500 x 90 / 100 = 450 numbers, 450 x 1 / 360 = 1.25
    expect($statement['creditor_numbers'])->toBe('450.0000')->and($statement['credit_interest'])->toBe('1.25')->and($statement['debit_interest'])->toBe('0.00');
});

test('30/360 counts every month as 30 days', function (): void {
    $calculator = new HamburgScalarCalculator;
    $movements = [['value_date' => '2027-01-01', 'balance_after' => '1000'], ['value_date' => '2027-02-01', 'balance_after' => '500']];

    $statement = $calculator->statement($movements, '0', CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2027-03-31'), DayCountConvention::Thirty360, '1.2', '0');

    // 1000 x 30 / 100 + 500 x 60 / 100 = 600 numbers, 600 x 1.2 / 360 = 2.00
    expect($calculator->days(DayCountConvention::Thirty360, CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2027-04-01')))->toBe(90)
        ->and($calculator->divisor(DayCountConvention::Thirty360))->toBe('360')
        ->and($statement['creditor_numbers'])->toBe('600.0000')
        ->and($statement['credit_interest'])->toBe('2.00');
});

test('movements of the same day count once: the last balance of the day wins', function (): void {
    $movements = [['value_date' => '2027-02-01', 'balance_after' => '300'], ['value_date' => '2027-02-01', 'balance_after' => '700']];

    $statement = (new HamburgScalarCalculator)->statement($movements, '0', CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2027-02-28'), DayCountConvention::Act360, '1', '1');

    expect($statement['intervals'])->toHaveCount(2)->and($statement['creditor_numbers'])->toBe('196.0000');
});
