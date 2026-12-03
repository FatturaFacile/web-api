<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Domain\Services\VerrechnungssteuerCalculator;

test('the Verrechnungssteuer is 35 percent of the gross benefit rounded to the cent', function (): void {
    $calculator = new VerrechnungssteuerCalculator;

    expect($calculator->compute('10000.00', '35.00'))->toBe(['gross' => '10000.00', 'rate' => '35.00', 'tax' => '3500.00', 'net' => '6500.00'])
        ->and($calculator->compute('1234.57', '35.00'))->toMatchArray(['tax' => '432.10', 'net' => '802.47'])
        ->and($calculator->compute('0.01', '35.00')['tax'])->toBe('0.00')
        ->and($calculator->compute('0.02', '35.00')['tax'])->toBe('0.01')
        ->and($calculator->compute('100.00', '30.00')['tax'])->toBe('30.00');
});

test('the payment deadline is 30 days after the due date', function (): void {
    $calculator = new VerrechnungssteuerCalculator;

    expect($calculator->paymentDeadline(CarbonImmutable::parse('2026-03-05'), 30)->toDateString())->toBe('2026-04-04')
        ->and($calculator->paymentDeadline(CarbonImmutable::parse('2026-12-15'), 30)->toDateString())->toBe('2027-01-14');
});

test('the refund claim expires three years after the end of the due year', function (): void {
    expect((new VerrechnungssteuerCalculator)->claimDeadline(CarbonImmutable::parse('2026-03-05'), 3)->toDateString())->toBe('2029-12-31');
});

test('the deadline state counts the days left and flags the overdue ones', function (): void {
    $calculator = new VerrechnungssteuerCalculator;
    $deadline = CarbonImmutable::parse('2026-04-04');

    expect($calculator->deadlineState($deadline, CarbonImmutable::parse('2026-04-01')))->toBe(['days_remaining' => 3, 'overdue' => false])
        ->and($calculator->deadlineState($deadline, CarbonImmutable::parse('2026-04-04')))->toBe(['days_remaining' => 0, 'overdue' => false])
        ->and($calculator->deadlineState($deadline, CarbonImmutable::parse('2026-04-06')))->toBe(['days_remaining' => -2, 'overdue' => true]);
});
