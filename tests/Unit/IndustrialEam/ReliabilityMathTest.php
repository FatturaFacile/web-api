<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\IndustrialEam\Domain\Services\ReliabilityMath;

it('computes MTBF, MTTR and availability over the breakdowns', function (): void {
    // 1,000 operating hours, 2 breakdowns, 6 hours of downtime in total.
    $metrics = (new ReliabilityMath)->metrics(1000.0, 2, 360.0);

    expect($metrics['mtbf_hours'])->toBe(497.0)
        ->and($metrics['mttr_minutes'])->toBe(180.0)
        ->and($metrics['availability_percentage'])->toBe(round(497.0 / (497.0 + 3.0) * 100, 3));
});

it('gives an asset without breakdowns an MTBF equal to its operating time and full availability', function (): void {
    $metrics = (new ReliabilityMath)->metrics(250.5, 0, 0.0);

    expect($metrics)->toBe(['mtbf_hours' => 250.5, 'mttr_minutes' => 0.0, 'availability_percentage' => 100.0]);
});

it('never lets the uptime go negative when the downtime exceeds the operating time', function (): void {
    $metrics = (new ReliabilityMath)->metrics(1.0, 1, 600.0);

    expect($metrics['mtbf_hours'])->toBe(0.0)
        ->and($metrics['mttr_minutes'])->toBe(600.0)
        ->and($metrics['availability_percentage'])->toBe(0.0);
});

it('computes the annual maintenance cost against the replacement value', function (): void {
    $math = new ReliabilityMath;

    expect($math->costRatio(12500.0, 100000.0))->toBe(12.5)
        ->and($math->costRatio(0.0, 100000.0))->toBe(0.0)
        ->and($math->costRatio(500.0, 0.0))->toBeNull();
});

it('rounds a restarted stop up to whole minutes and never reports a negative downtime', function (): void {
    $math = new ReliabilityMath;
    $stop = CarbonImmutable::parse('2028-03-01 08:00:00');

    expect($math->downtimeMinutes($stop, $stop->addMinutes(90)))->toBe(90)
        ->and($math->downtimeMinutes($stop, $stop->addSeconds(20)))->toBe(1)
        ->and($math->downtimeMinutes($stop, $stop->addSeconds(61)))->toBe(2)
        ->and($math->downtimeMinutes($stop, $stop))->toBe(0)
        ->and($math->downtimeMinutes($stop, $stop->subMinutes(5)))->toBe(0);
});
