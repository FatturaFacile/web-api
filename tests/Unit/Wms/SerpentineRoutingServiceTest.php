<?php

declare(strict_types=1);

use Modules\Wms\Picking\Routing\RoutePlan;
use Modules\Wms\Picking\Routing\RouteStop;
use Modules\Wms\Picking\Routing\SerpentineRoutingService;

/**
 * @param  list<array{0: string, 1: int}>  $places  aisle and bay of every stop, in the order they are given
 * @return list<RouteStop>
 */
function serpentineStops(array $places, string $zone = 'Z1'): array
{
    $stops = [];

    foreach ($places as $index => [$aisle, $bay]) {
        $stops[] = new RouteStop((string) $index, $zone, $aisle, $bay, 1, binCode: $aisle.'-'.$bay);
    }

    return $stops;
}

/**
 * @param  list<RouteStop>  $stops
 * @return list<string>
 */
function serpentineOrder(array $stops, RoutePlan $plan): array
{
    return array_map(static fn (array $step): string => $stops[(int) $step['key']]->binCode, $plan->steps);
}

test('an empty pick list has an empty route and no distance', function (): void {
    $plan = (new SerpentineRoutingService)->route([]);

    expect($plan->steps)->toBe([])->and($plan->totalDistanceMeters)->toBe(0.0)->and($plan->distanceSavedPercent)->toBe(0.0);
});

test('a single stop is walked from the depot and back', function (): void {
    $plan = (new SerpentineRoutingService)->route(serpentineStops([['A', 5]]));

    // 5 bays of 1.2 m up the first aisle, twice, plus the reach to the first level (0.45 m, weighted 2.5) each way.
    expect($plan->steps)->toHaveCount(1)
        ->and($plan->steps[0]['route_sequence'])->toBe(1)
        ->and($plan->totalDistanceMeters)->toBe(round(2 * (6.0 + 2.5 * 0.45), 2));
});

test('the stops of one aisle are walked in bay order', function (): void {
    $stops = serpentineStops([['A', 9], ['A', 2], ['A', 5]]);
    $plan = (new SerpentineRoutingService)->route($stops);

    expect(serpentineOrder($stops, $plan))->toBe(['A-2', 'A-5', 'A-9']);
});

test('the aisles are visited in order and the route turns around in the second one', function (): void {
    $stops = serpentineStops([['B', 2], ['A', 1], ['B', 8], ['A', 9], ['B', 5]]);
    $plan = (new SerpentineRoutingService)->route($stops);
    $order = serpentineOrder($stops, $plan);

    // Up aisle A, back down aisle B: the S shape.
    expect($order)->toBe(['A-1', 'A-9', 'B-8', 'B-5', 'B-2']);
});

test('the route is deterministic and every step distance adds up to the way out', function (): void {
    $stops = serpentineStops([['C', 7], ['A', 3], ['B', 4], ['A', 8], ['C', 1], ['B', 9]]);
    $first = (new SerpentineRoutingService)->route($stops);
    $second = (new SerpentineRoutingService)->route(array_reverse($stops));

    expect($second->totalDistanceMeters)->toBe($first->totalDistanceMeters)
        ->and(array_column($first->steps, 'route_sequence'))->toBe([1, 2, 3, 4, 5, 6])
        ->and(array_sum(array_column($first->steps, 'step_distance_meters')))->toBeLessThanOrEqual($first->totalDistanceMeters);
});

test('two-opt never makes the s-shape longer', function (): void {
    $service = new SerpentineRoutingService;
    $stops = serpentineStops([['A', 12], ['B', 1], ['C', 12], ['D', 1], ['A', 1], ['C', 1], ['B', 12], ['D', 12]]);
    $plan = $service->route($stops);
    $sShape = $service->tourLength($stops, ['4', '0', '6', '1', '5', '2', '7', '3']);

    expect($plan->totalDistanceMeters)->toBeLessThanOrEqual($sShape + 0.01);
});

test('the vertical reach costs walking: a high shelf is further than a low one', function (): void {
    $service = new SerpentineRoutingService;
    $low = [new RouteStop('low', 'Z1', 'A', 4, 1)];
    $high = [new RouteStop('high', 'Z1', 'A', 4, 6)];

    expect($service->route($high)->totalDistanceMeters)->toBeGreaterThan($service->route($low)->totalDistanceMeters);
});

test('measured coordinates win over the grid derived from aisle and bay', function (): void {
    $service = new SerpentineRoutingService;
    $stops = [new RouteStop('far', 'Z1', 'A', 1, 1, x: 0.0, y: 40.0, z: 0.0)];

    expect($service->route($stops)->totalDistanceMeters)->toBe(80.0)
        ->and($service->positions($stops)['far'])->toBe(['x' => 0.0, 'y' => 40.0, 'z' => 0.0]);
});

test('a route is shorter than picking order by order and the saving is reported', function (): void {
    $stops = serpentineStops([['A', 3], ['B', 4], ['C', 2], ['A', 8], ['B', 9], ['C', 7]]);
    $trips = [['0', '1', '2'], ['3', '4', '5']];
    $plan = (new SerpentineRoutingService)->route($stops, $trips);

    expect($plan->baselineDistanceMeters)->toBeGreaterThan($plan->totalDistanceMeters)
        ->and($plan->distanceSavedPercent)->toBeGreaterThan(0.0)->toBeLessThanOrEqual(100.0)
        ->and($plan->distanceSavedPercent)->toEqualWithDelta(($plan->baselineDistanceMeters - $plan->totalDistanceMeters) / $plan->baselineDistanceMeters * 100, 0.05);
});

test('the saving is never negative', function (): void {
    $stops = serpentineStops([['A', 2]]);
    $plan = (new SerpentineRoutingService)->route($stops, [['0']]);

    expect($plan->distanceSavedPercent)->toBe(0.0);
});

test('a duplicated or unknown stop key is refused', function (): void {
    $service = new SerpentineRoutingService;

    expect(fn () => $service->route([new RouteStop('x', 'Z1', 'A', 1), new RouteStop('x', 'Z1', 'A', 2)]))->toThrow(InvalidArgumentException::class)
        ->and(fn () => $service->route(serpentineStops([['A', 1]]), [['missing']]))->toThrow(InvalidArgumentException::class);
});

test('normalized stops keep the same positions so that subsets route on the same floor', function (): void {
    $service = new SerpentineRoutingService;
    $stops = serpentineStops([['A', 1], ['B', 2], ['C', 3]]);
    $normalized = $service->normalize($stops);

    expect(array_map(static fn (RouteStop $stop): ?float => $stop->x, $normalized))->toBe([0.0, 3.0, 6.0])
        ->and($service->positions([$normalized[2]])['2']['x'])->toBe(6.0);
});
