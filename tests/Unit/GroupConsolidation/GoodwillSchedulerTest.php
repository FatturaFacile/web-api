<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;
use Modules\GroupConsolidation\Domain\Services\GoodwillScheduler;

test('the goodwill is amortized straight line, the year of the acquisition by the days from the acquisition date', function (): void {
    $rows = (new GoodwillScheduler)->schedule('1000', GoodwillPolicy::Amortize, 5, '2024-07-01', 2026, [2025 => '100']);

    // 2024 is a leap year: 184 of 366 days x 200 = 100.5464.
    expect($rows)->toHaveCount(3)
        ->and($rows[0])->toBe(['fiscal_year' => 2024, 'opening' => '1000.0000', 'amortization' => '100.5464', 'impairment' => '0.0000', 'accumulated_amortization' => '100.5464', 'net_book_value' => '899.4536'])
        ->and($rows[1]['amortization'])->toBe('200.0000')
        ->and($rows[1]['impairment'])->toBe('100.0000')
        ->and($rows[1]['net_book_value'])->toBe('599.4536')
        ->and($rows[2]['accumulated_amortization'])->toBe('600.5464')
        ->and($rows[2]['net_book_value'])->toBe('399.4536');
});

test('under impairment only nothing is amortized and the write-down reduces the net book value', function (): void {
    $rows = (new GoodwillScheduler)->schedule('1000', GoodwillPolicy::ImpairmentOnly, null, '2024-07-01', 2025, [2025 => '100']);

    expect($rows[0]['amortization'])->toBe('0.0000')
        ->and($rows[1]['impairment'])->toBe('100.0000')
        ->and($rows[1]['net_book_value'])->toBe('900.0000');
});

test('the amortization stops when the goodwill is used up and a write-down cannot exceed the book value', function (): void {
    $rows = (new GoodwillScheduler)->schedule('300', GoodwillPolicy::Amortize, 5, '2020-01-01', 2030, [2021 => '1000']);

    expect($rows[1]['impairment'])->toBe('180.0000')
        ->and($rows[1]['net_book_value'])->toBe('0.0000')
        ->and($rows[5]['amortization'])->toBe('0.0000');
});

test('an acquisition after the fiscal year or a zero amount gives an empty schedule', function (): void {
    $scheduler = new GoodwillScheduler;

    expect($scheduler->schedule('1000', GoodwillPolicy::Amortize, 5, '2027-01-01', 2025))->toBe([])
        ->and($scheduler->schedule('0', GoodwillPolicy::Amortize, 5, '2024-01-01', 2025))->toBe([]);
});
