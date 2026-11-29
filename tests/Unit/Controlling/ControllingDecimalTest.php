<?php

declare(strict_types=1);

use Modules\Controlling\Support\Decimal;

test('norm turns null, empty strings, integers, floats and strings into four-decimal strings', function (): void {
    expect(Decimal::norm(null))->toBe('0.0000')
        ->and(Decimal::norm(''))->toBe('0.0000')
        ->and(Decimal::norm(7))->toBe('7.0000')
        ->and(Decimal::norm('1.5'))->toBe('1.5000')
        ->and(Decimal::norm(1.1))->toBe('1.1000');
});

test('add and sub work on exact decimal strings without float drift', function (): void {
    expect(Decimal::add('0.1', '0.2'))->toBe('0.3000')
        ->and(Decimal::add(null, '5'))->toBe('5.0000')
        ->and(Decimal::sub('1', '2.5'))->toBe('-1.5000')
        ->and(Decimal::sub('10.0001', '0.0001'))->toBe('10.0000');
});

test('mul rounds half away from zero at four decimals', function (): void {
    expect(Decimal::mul('2.5', '3'))->toBe('7.5000')
        ->and(Decimal::mul('0.0001', '0.5'))->toBe('0.0001')
        ->and(Decimal::mul('-0.0001', '0.5'))->toBe('-0.0001');
});

test('div keeps extra precision and returns zero for a zero divisor', function (): void {
    expect(Decimal::div('10', '4'))->toBe('2.5000000000')
        ->and(Decimal::div('1', '0'))->toBe('0.0000')
        ->and(Decimal::div('5', '0', 2))->toBe('0.00');
});

test('round, cmp, isZero, neg and abs behave on signed values', function (): void {
    expect(Decimal::round('2.34565'))->toBe('2.3457')
        ->and(Decimal::cmp('2', '10'))->toBe(-1)
        ->and(Decimal::cmp('10', '2'))->toBe(1)
        ->and(Decimal::cmp('3', '3.0000'))->toBe(0)
        ->and(Decimal::isZero('0.00004'))->toBeTrue()
        ->and(Decimal::isZero('0.0001'))->toBeFalse()
        ->and(Decimal::neg('2'))->toBe('-2.0000')
        ->and(Decimal::abs('-3.5'))->toBe('3.5000')
        ->and(Decimal::abs('3.5'))->toBe('3.5000');
});

test('percent returns a two-decimal ratio and zero when the base is zero', function (): void {
    expect(Decimal::percent('25', '200'))->toBe('12.50')
        ->and(Decimal::percent('1', '3'))->toBe('33.33')
        ->and(Decimal::percent('1', '0'))->toBe('0.00');
});

test('spread allocates the exact total and gives the rounding remainder to the largest weight', function (): void {
    expect(Decimal::spread('100', ['a' => 1, 'b' => 1, 'c' => 1]))
        ->toBe(['a' => '33.3334', 'b' => '33.3333', 'c' => '33.3333'])
        ->and(Decimal::spread('10', ['x' => 3, 'y' => 1]))
        ->toBe(['x' => '7.5000', 'y' => '2.5000']);
});

test('spread always sums back to the total, whatever the weights', function (): void {
    $total = '1000.01';
    $shares = Decimal::spread($total, ['p' => '0.7', 'q' => '1.3', 'r' => '2.9', 's' => '5.1']);

    $sum = '0.0000';
    foreach ($shares as $share) {
        $sum = Decimal::add($sum, $share);
    }

    expect(Decimal::cmp($sum, $total))->toBe(0);
});

test('spread with no positive weight allocates nothing', function (): void {
    expect(Decimal::spread('100', ['a' => 0, 'b' => '0.0000']))
        ->toBe(['a' => '0.0000', 'b' => '0.0000'])
        ->and(Decimal::spread('100', []))->toBe([]);
});
