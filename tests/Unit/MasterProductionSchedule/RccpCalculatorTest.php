<?php

declare(strict_types=1);

use Modules\MasterProductionSchedule\Domain\Services\RccpCalculator;
use Modules\MasterProductionSchedule\Domain\ValueObjects\RoutingLoad;

it('loads a work centre with the run time of the receipts plus one setup per lot', function (): void {
    $loads = (new RccpCalculator)->calculate(
        [['bucket' => 0, 'item' => 'fg', 'quantity' => 100.0], ['bucket' => 1, 'item' => 'fg', 'quantity' => 50.0]],
        ['fg' => [new RoutingLoad('wc', 1.0, 0.5)]],
        ['wc' => [0 => 80.0, 1 => 80.0]],
    );

    // Bucket 0: 100 x 0.5 h + 1 h setup = 51 h of 80 h. Bucket 1: 26 h of 80 h.
    expect($loads)->toHaveCount(2)
        ->and($loads[0]->requiredHours)->toBe(51.0)->and($loads[0]->loadPct)->toBe(63.75)->and($loads[0]->overloaded)->toBeFalse()
        ->and($loads[1]->requiredHours)->toBe(26.0)->and($loads[1]->loadPct)->toBe(32.5);
});

it('flags a bucket above 100 percent as overloaded', function (): void {
    $loads = (new RccpCalculator)->calculate(
        [['bucket' => 0, 'item' => 'fg', 'quantity' => 200.0]],
        ['fg' => [new RoutingLoad('wc', 0.0, 0.5)]],
        ['wc' => [0 => 80.0]],
    );

    expect($loads[0]->loadPct)->toBe(125.0)->and($loads[0]->overloaded)->toBeTrue();
});

it('sums the load of several items on the same work centre and splits it over several centres', function (): void {
    $loads = (new RccpCalculator)->calculate(
        [['bucket' => 0, 'item' => 'a', 'quantity' => 10.0], ['bucket' => 0, 'item' => 'b', 'quantity' => 10.0]],
        ['a' => [new RoutingLoad('press', 0.0, 1.0), new RoutingLoad('paint', 0.0, 0.2)], 'b' => [new RoutingLoad('press', 0.0, 2.0)]],
        ['press' => [0 => 100.0], 'paint' => [0 => 100.0]],
    );

    $byCenter = [];
    foreach ($loads as $load) {
        $byCenter[$load->workCenterId] = $load->requiredHours;
    }

    expect($byCenter)->toBe(['paint' => 2.0, 'press' => 30.0]);
});

it('ignores receipts of zero and items without a routing', function (): void {
    $loads = (new RccpCalculator)->calculate(
        [['bucket' => 0, 'item' => 'fg', 'quantity' => 0.0], ['bucket' => 0, 'item' => 'unrouted', 'quantity' => 500.0]],
        ['fg' => [new RoutingLoad('wc', 5.0, 1.0)]],
        ['wc' => [0 => 40.0]],
    );

    expect($loads[0]->requiredHours)->toBe(0.0)->and($loads[0]->loadPct)->toBe(0.0)->and($loads[0]->overloaded)->toBeFalse();
});

it('reports the capped maximum for a load on a work centre without capacity', function (): void {
    $loads = (new RccpCalculator)->calculate(
        [['bucket' => 0, 'item' => 'fg', 'quantity' => 10.0]],
        ['fg' => [new RoutingLoad('closed', 0.0, 1.0)]],
        ['closed' => [0 => 0.0]],
    );

    expect($loads[0]->loadPct)->toBe(RccpCalculator::MaxLoadPct)->and($loads[0]->overloaded)->toBeTrue();
});
