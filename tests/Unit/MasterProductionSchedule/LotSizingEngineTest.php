<?php

declare(strict_types=1);

use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;
use Modules\MasterProductionSchedule\Domain\Services\LotSizingEngine;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ScheduleParameters;

function mpsParams(LotSizingPolicy $policy, array $overrides = []): ScheduleParameters
{
    return new ScheduleParameters(
        $policy,
        $overrides['onHand'] ?? 0.0,
        $overrides['safety'] ?? 0.0,
        $overrides['fixed'] ?? 0.0,
        $overrides['eoq'] ?? 0.0,
        $overrides['period'] ?? 1,
        $overrides['min'] ?? 0.0,
        $overrides['multiple'] ?? 0.0,
    );
}

it('orders exactly the requirement lot for lot', function (): void {
    expect((new LotSizingEngine)->size(37.5, mpsParams(LotSizingPolicy::LotForLot)))->toBe(37.5);
});

it('orders whole multiples of the fixed order quantity', function (): void {
    $engine = new LotSizingEngine;
    $parameters = mpsParams(LotSizingPolicy::FixedOrderQty, ['fixed' => 100]);

    expect($engine->size(1, $parameters))->toBe(100.0)
        ->and($engine->size(100, $parameters))->toBe(100.0)
        ->and($engine->size(101, $parameters))->toBe(200.0);
});

it('orders whole multiples of the economic order quantity', function (): void {
    $parameters = mpsParams(LotSizingPolicy::EconomicOrderQty, ['eoq' => 250]);

    expect((new LotSizingEngine)->size(260, $parameters))->toBe(500.0);
});

it('does not round a floating point exact multiple up', function (): void {
    expect((new LotSizingEngine)->size(0.3, mpsParams(LotSizingPolicy::FixedOrderQty, ['fixed' => 0.1])))->toBe(0.3);
});

it('applies the minimum order quantity and the order multiple to every policy', function (): void {
    $engine = new LotSizingEngine;

    expect($engine->size(10, mpsParams(LotSizingPolicy::LotForLot, ['min' => 50])))->toBe(50.0)
        ->and($engine->size(51, mpsParams(LotSizingPolicy::LotForLot, ['multiple' => 12])))->toBe(60.0)
        ->and($engine->size(10, mpsParams(LotSizingPolicy::FixedOrderQty, ['fixed' => 20, 'min' => 100, 'multiple' => 30])))->toBe(120.0);
});

it('orders nothing for a zero or negative requirement', function (): void {
    expect((new LotSizingEngine)->size(0, mpsParams(LotSizingPolicy::FixedOrderQty, ['fixed' => 100, 'min' => 100])))->toBe(0.0)
        ->and((new LotSizingEngine)->size(-4, mpsParams(LotSizingPolicy::LotForLot)))->toBe(0.0);
});

it('covers several buckets only for the period order quantity', function (): void {
    $engine = new LotSizingEngine;

    expect($engine->coverBuckets(mpsParams(LotSizingPolicy::PeriodOrderQty, ['period' => 3])))->toBe(3)
        ->and($engine->coverBuckets(mpsParams(LotSizingPolicy::LotForLot, ['period' => 3])))->toBe(1)
        ->and($engine->coverBuckets(mpsParams(LotSizingPolicy::PeriodOrderQty, ['period' => 0])))->toBe(1);
});
