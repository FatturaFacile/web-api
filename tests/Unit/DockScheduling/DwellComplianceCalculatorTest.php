<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\DockScheduling\Domain\Enums\LiabilityClassification;
use Modules\DockScheduling\Domain\Services\DwellComplianceCalculator;

function dwell(array $overrides = []): array
{
    $day = CarbonImmutable::parse('2026-06-16 08:00:00');
    $args = array_merge([
        'scheduledStart' => $day,
        'arrival' => $day,
        'called' => $day->addMinutes(20),
        'started' => $day->addMinutes(25),
        'completed' => $day->addMinutes(55),
        'exit' => $day->addMinutes(60),
        'grace' => 90,
        'tolerance' => 15,
        'forceMajeure' => false,
        'now' => $day->addHours(5),
    ], $overrides);

    return (new DwellComplianceCalculator)->calculate($args['scheduledStart'], $args['arrival'], $args['called'], $args['started'], $args['completed'], $args['exit'], $args['grace'], $args['tolerance'], $args['forceMajeure'], $args['now']);
}

it('splits the stay into waiting, active operation and total dwell', function (): void {
    $result = dwell();

    expect($result['total_yard_dwell_minutes'])->toBe(60)
        ->and($result['waiting_before_dock_minutes'])->toBe(20)
        ->and($result['active_operation_minutes'])->toBe(30)
        ->and($result['excess_dwell_minutes'])->toBe(0)
        ->and($result['carrier_delay_minutes'])->toBe(0)
        ->and($result['is_carrier_out_of_window'])->toBeFalse()
        ->and($result['liability_classification'])->toBe(LiabilityClassification::WithinGracePeriod->value);
});

it('flags a facility delay when the carrier on time stays beyond the 90 minute grace period', function (): void {
    $day = CarbonImmutable::parse('2026-06-16 08:00:00');
    $result = dwell(['exit' => $day->addMinutes(130)]);

    expect($result['total_yard_dwell_minutes'])->toBe(130)
        ->and($result['excess_dwell_minutes'])->toBe(40)
        ->and($result['liability_classification'])->toBe(LiabilityClassification::FacilityDelayDemurrageRisk->value);
});

it('excludes the demurrage of a carrier that arrives out of its window', function (): void {
    $day = CarbonImmutable::parse('2026-06-16 08:00:00');
    $result = dwell(['arrival' => $day->addMinutes(45), 'called' => $day->addMinutes(60), 'started' => $day->addMinutes(65), 'completed' => $day->addMinutes(200), 'exit' => $day->addMinutes(240)]);

    expect($result['carrier_delay_minutes'])->toBe(45)
        ->and($result['is_carrier_out_of_window'])->toBeTrue()
        ->and($result['excess_dwell_minutes'])->toBe(105)
        ->and($result['liability_classification'])->toBe(LiabilityClassification::CarrierLateArrivalExcluded->value);
});

it('tolerates a delay up to the arrival tolerance', function (): void {
    $day = CarbonImmutable::parse('2026-06-16 08:00:00');
    $result = dwell(['arrival' => $day->addMinutes(15), 'called' => $day->addMinutes(30), 'exit' => $day->addMinutes(70)]);

    expect($result['carrier_delay_minutes'])->toBe(15)->and($result['is_carrier_out_of_window'])->toBeFalse();
});

it('does not count the minutes a carrier arrives before its slot against the grace period', function (): void {
    $day = CarbonImmutable::parse('2026-06-16 08:00:00');
    // Arrives 60 minutes early, leaves 150 minutes after arrival: 150 - 60 early - 90 grace = 0 excess.
    $result = dwell(['arrival' => $day->subMinutes(60), 'called' => $day->addMinutes(10), 'started' => $day->addMinutes(15), 'completed' => $day->addMinutes(80), 'exit' => $day->addMinutes(90)]);

    expect($result['total_yard_dwell_minutes'])->toBe(150)
        ->and($result['excess_dwell_minutes'])->toBe(0)
        ->and($result['liability_classification'])->toBe(LiabilityClassification::WithinGracePeriod->value);
});

it('runs the dwell of a truck still in the yard to now', function (): void {
    $day = CarbonImmutable::parse('2026-06-16 08:00:00');
    $result = dwell(['called' => null, 'started' => null, 'completed' => null, 'exit' => null, 'now' => $day->addMinutes(100)]);

    expect($result['total_yard_dwell_minutes'])->toBe(100)
        ->and($result['waiting_before_dock_minutes'])->toBe(100)
        ->and($result['active_operation_minutes'])->toBe(0)
        ->and($result['excess_dwell_minutes'])->toBe(10)
        ->and($result['liability_classification'])->toBe(LiabilityClassification::FacilityDelayDemurrageRisk->value);
});

it('uses the grace period of the tenant', function (): void {
    $day = CarbonImmutable::parse('2026-06-16 08:00:00');

    expect(dwell(['grace' => 45])['excess_dwell_minutes'])->toBe(15)
        ->and(dwell(['grace' => 120, 'exit' => $day->addMinutes(100)])['excess_dwell_minutes'])->toBe(0);
});

it('gives force majeure the last word and zeroes an unknown arrival', function (): void {
    expect(dwell(['forceMajeure' => true, 'exit' => CarbonImmutable::parse('2026-06-16 12:00:00')])['liability_classification'])->toBe(LiabilityClassification::ForceMajeure->value);

    $none = dwell(['arrival' => null]);
    expect($none['total_yard_dwell_minutes'])->toBe(0)->and($none['liability_classification'])->toBe(LiabilityClassification::WithinGracePeriod->value);
});
