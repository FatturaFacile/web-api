<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Cmms\Domain\Services\ReliabilityCalculator;

$from = CarbonImmutable::parse('2028-01-01 00:00:00');
$to = CarbonImmutable::parse('2028-01-31 00:00:00'); // 30 days = 720 h

function reliabilityFailure(string $failed, ?string $restored, ?string $started = null, ?string $completed = null): array
{
    return [
        'failed_at' => CarbonImmutable::parse($failed),
        'restored_at' => $restored !== null ? CarbonImmutable::parse($restored) : null,
        'started_at' => $started !== null ? CarbonImmutable::parse($started) : null,
        'completed_at' => $completed !== null ? CarbonImmutable::parse($completed) : null,
    ];
}

it('computes MTTR, MTBF and availability from the failures of the period', function () use ($from, $to): void {
    $metrics = (new ReliabilityCalculator)->calculate([
        reliabilityFailure('2028-01-05 08:00', '2028-01-05 10:00'),
        reliabilityFailure('2028-01-20 08:00', '2028-01-20 12:00'),
    ], $from, $to);

    expect($metrics->failuresCount)->toBe(2)
        ->and($metrics->downtimeMinutes)->toBe(360)
        ->and($metrics->mttrHours)->toBe(3.0)
        ->and($metrics->operatingHours)->toBe(714.0)
        ->and($metrics->mtbfHours)->toBe(357.0)
        ->and($metrics->availabilityPercentage)->toBe(99.17);
});

it('reports a full availability and no MTBF or MTTR without failures', function () use ($from, $to): void {
    $metrics = (new ReliabilityCalculator)->calculate([], $from, $to);

    expect($metrics->failuresCount)->toBe(0)
        ->and($metrics->mtbfHours)->toBeNull()
        ->and($metrics->mttrHours)->toBeNull()
        ->and($metrics->availabilityPercentage)->toBe(100.0)
        ->and($metrics->operatingHours)->toBe(720.0);
});

it('scales the operating time by the daily operating hours', function () use ($from, $to): void {
    $metrics = (new ReliabilityCalculator)->calculate([reliabilityFailure('2028-01-05 08:00', '2028-01-05 10:00')], $from, $to, 12.0);

    expect($metrics->operatingHours)->toBe(358.0)->and($metrics->mtbfHours)->toBe(358.0);
});

it('clips a failure that started before the period to the part inside it', function () use ($from, $to): void {
    $metrics = (new ReliabilityCalculator)->calculate([reliabilityFailure('2027-12-31 20:00', '2028-01-01 04:00')], $from, $to);

    expect($metrics->failuresCount)->toBe(1)->and($metrics->downtimeMinutes)->toBe(240);
});

it('ignores the failures outside the period', function () use ($from, $to): void {
    $metrics = (new ReliabilityCalculator)->calculate([
        reliabilityFailure('2027-11-01 00:00', '2027-11-01 05:00'),
        reliabilityFailure('2028-03-01 00:00', '2028-03-01 05:00'),
    ], $from, $to);

    expect($metrics->failuresCount)->toBe(0);
});

it('counts a failure that is still open until the end of the period', function () use ($from, $to): void {
    $metrics = (new ReliabilityCalculator)->calculate([reliabilityFailure('2028-01-30 00:00', null)], $from, $to);

    expect($metrics->failuresCount)->toBe(1)->and($metrics->downtimeMinutes)->toBe(1440);
});

it('stops the period at now when the end lies in the future', function () use ($from, $to): void {
    $now = CarbonImmutable::parse('2028-01-11 00:00:00'); // 10 days = 240 h
    $metrics = (new ReliabilityCalculator)->calculate([reliabilityFailure('2028-01-05 08:00', '2028-01-05 10:00')], $from, $to, 24.0, $now);

    expect($metrics->operatingHours)->toBe(238.0);
});

it('reports the active repair time next to the MTTR', function () use ($from, $to): void {
    $metrics = (new ReliabilityCalculator)->calculate([
        reliabilityFailure('2028-01-05 08:00', '2028-01-05 12:00', '2028-01-05 09:00', '2028-01-05 11:00'),
    ], $from, $to);

    expect($metrics->mttrHours)->toBe(4.0)->and($metrics->activeRepairMttrHours)->toBe(2.0);
});
