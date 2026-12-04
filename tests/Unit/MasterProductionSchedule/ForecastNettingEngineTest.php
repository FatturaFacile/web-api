<?php

declare(strict_types=1);

use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;
use Modules\MasterProductionSchedule\Domain\Services\ForecastNettingEngine;

it('takes the larger of forecast and firm orders and consumes the smaller', function (): void {
    $result = (new ForecastNettingEngine)->net([100, 100, 100], [130, 20, 0], NetDemandConsumptionRule::MaxOfForecastOrActual);

    expect($result)->toBe([
        ['consumed' => 100.0, 'net' => 130.0],
        ['consumed' => 20.0, 'net' => 100.0],
        ['consumed' => 0.0, 'net' => 100.0],
    ]);
});

it('adds the firm orders to the forecast and consumes nothing', function (): void {
    $result = (new ForecastNettingEngine)->net([100, 100], [130, 20], NetDemandConsumptionRule::ForecastPlusActual);

    expect($result)->toBe([
        ['consumed' => 0.0, 'net' => 230.0],
        ['consumed' => 0.0, 'net' => 120.0],
    ]);
});

it('lets firm orders in excess of their own bucket consume the neighbouring forecast', function (): void {
    $result = (new ForecastNettingEngine)->net([100, 100, 100], [130, 20, 0], NetDemandConsumptionRule::BackwardForwardForecastConsumption, 1, 1);

    // 30 of bucket 0's orders spill into the forecast of bucket 1, so bucket 1 keeps 100 - 30 - 20 = 50 of forecast.
    expect($result[0])->toBe(['consumed' => 100.0, 'net' => 130.0])
        ->and($result[1])->toBe(['consumed' => 50.0, 'net' => 70.0])
        ->and($result[2])->toBe(['consumed' => 0.0, 'net' => 100.0]);
});

it('consumes backwards before forwards and never beyond the window', function (): void {
    $engine = new ForecastNettingEngine;

    // 40 of excess orders in bucket 1: the previous bucket is consumed first (30 available), the remaining 10 go forward.
    $wide = $engine->net([30, 10, 50], [0, 50, 0], NetDemandConsumptionRule::BackwardForwardForecastConsumption, 1, 1);
    expect($wide[0]['consumed'])->toBe(30.0)->and($wide[1]['consumed'])->toBe(10.0)->and($wide[2]['consumed'])->toBe(10.0);

    // Without a backward window the excess goes forward instead.
    $forwardOnly = $engine->net([30, 10, 50], [0, 50, 0], NetDemandConsumptionRule::BackwardForwardForecastConsumption, 0, 1);
    expect($forwardOnly[0]['consumed'])->toBe(0.0)->and($forwardOnly[2]['consumed'])->toBe(40.0)->and($forwardOnly[2]['net'])->toBe(10.0);

    // No windows at all equals the maximum rule.
    $none = $engine->net([30, 10, 50], [0, 50, 0], NetDemandConsumptionRule::BackwardForwardForecastConsumption, 0, 0);
    expect(array_column($none, 'net'))->toBe([30.0, 50.0, 50.0]);
});

it('never lets the net demand fall below the firm orders', function (): void {
    $result = (new ForecastNettingEngine)->net([10, 0], [25, 5], NetDemandConsumptionRule::BackwardForwardForecastConsumption, 2, 2);

    expect($result[0]['net'])->toBeGreaterThanOrEqual(25.0)->and($result[1]['net'])->toBeGreaterThanOrEqual(5.0);
});

it('treats negative input as zero and pads missing firm orders', function (): void {
    $result = (new ForecastNettingEngine)->net([-5, 20], [3], NetDemandConsumptionRule::MaxOfForecastOrActual);

    expect($result)->toBe([['consumed' => 0.0, 'net' => 3.0], ['consumed' => 0.0, 'net' => 20.0]]);
});
