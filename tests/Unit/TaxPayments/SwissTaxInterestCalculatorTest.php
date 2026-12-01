<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Domain\Services\SwissTaxInterestCalculator;

test('an advance paid before the due date earns remunerative interest on the days in advance', function (): void {
    $result = (new SwissTaxInterestCalculator)->calculate(
        [['due_date' => '2025-03-31', 'billed' => 100_000, 'paid' => 100_000, 'payment_date' => '2025-03-01']],
        CarbonImmutable::parse('2025-04-15'),
        0.25,
        3.0,
        360,
    );

    // 1,000.00 x 0.25% x 30 / 360
    expect($result['remunerative'])->toBe(21)->and($result['default'])->toBe(0)
        ->and($result['lines'][0])->toMatchArray(['kind' => 'remunerative', 'days' => 30]);
});

test('an open installment accrues default interest from the day after the grace period', function (): void {
    $installment = [['due_date' => '2025-03-31', 'billed' => 100_000, 'paid' => 0, 'payment_date' => null]];

    $late = (new SwissTaxInterestCalculator)->calculate($installment, CarbonImmutable::parse('2025-05-30'), 0.25, 3.0, 360);
    $grace = (new SwissTaxInterestCalculator)->calculate($installment, CarbonImmutable::parse('2025-05-30'), 0.25, 3.0, 360, 30);
    $notDue = (new SwissTaxInterestCalculator)->calculate($installment, CarbonImmutable::parse('2025-03-15'), 0.25, 3.0, 360);

    // 1,000.00 x 3% x 60 / 360
    expect($late['default'])->toBe(500)
        ->and($grace['default'])->toBe(250)
        ->and($notDue['default'])->toBe(0);
});

test('a payment made after the due date pays default interest only up to the payment day', function (): void {
    $result = (new SwissTaxInterestCalculator)->calculate(
        [['due_date' => '2025-03-31', 'billed' => 100_000, 'paid' => 100_000, 'payment_date' => '2025-04-30']],
        CarbonImmutable::parse('2025-12-31'),
        0.25,
        3.0,
        360,
    );

    expect($result['default'])->toBe(250)->and($result['remunerative'])->toBe(0);
});

test('a part payment charges the paid part until the payment day and the open part until today', function (): void {
    $result = (new SwissTaxInterestCalculator)->calculate(
        [['due_date' => '2025-03-31', 'billed' => 100_000, 'paid' => 40_000, 'payment_date' => '2025-04-30']],
        CarbonImmutable::parse('2025-05-30'),
        0.0,
        3.0,
        360,
    );

    // paid part: 400.00 x 3% x 30 / 360 = 1.00; open part: 600.00 x 3% x 60 / 360 = 3.00
    expect($result['default'])->toBe(400);
});
