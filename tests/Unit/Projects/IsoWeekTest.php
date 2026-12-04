<?php

declare(strict_types=1);

use Modules\Projects\Support\IsoWeek;

test('a week is parsed to its Monday and Sunday', function (): void {
    $week = IsoWeek::parse('2026-W49');

    expect($week->start()->toDateString())->toBe('2026-11-30')
        ->and($week->end()->toDateString())->toBe('2026-12-06')
        ->and($week->toString())->toBe('2026-W49')
        ->and($week->dates())->toHaveCount(7)->and($week->dates()[0])->toBe('2026-11-30')->and($week->dates()[6])->toBe('2026-12-06');
});

test('a date belongs to the ISO week of its Thursday, also across the year end', function (): void {
    expect(IsoWeek::fromDate('2026-12-31')->toString())->toBe('2026-W53')
        ->and(IsoWeek::fromDate('2027-01-01')->toString())->toBe('2026-W53')
        ->and(IsoWeek::fromDate('2027-01-04')->toString())->toBe('2027-W01')
        ->and(IsoWeek::fromDate('2024-12-30')->toString())->toBe('2025-W01');
});

test('the previous and next weeks cross the year boundary', function (): void {
    expect(IsoWeek::parse('2027-W01')->previous()->toString())->toBe('2026-W53')
        ->and(IsoWeek::parse('2026-W53')->next()->toString())->toBe('2027-W01')
        ->and(IsoWeek::parse('2026-W10')->previous()->toString())->toBe('2026-W09');
});

test('weeks that do not exist are refused', function (string $value): void {
    expect(IsoWeek::isValid($value))->toBeFalse();
    expect(fn () => IsoWeek::parse($value))->toThrow(InvalidArgumentException::class);
})->with(['2027-W53', '2026-W00', '2026-W54', '2026-49', '2026W49', 'W49', '']);

test('a date is contained in its week only', function (): void {
    $week = IsoWeek::parse('2026-W49');

    expect($week->contains('2026-12-06'))->toBeTrue()->and($week->contains('2026-12-07'))->toBeFalse()->and($week->contains('2026-11-29'))->toBeFalse();
});
