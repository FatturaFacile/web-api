<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Routing;

/**
 * The outcome of the routing: the stops in walking order with the distance of every step, the length of the whole tour
 * (depot to depot) and what it saves against picking order by order.
 */
final readonly class RoutePlan
{
    /**
     * @param  list<array{key: string, route_sequence: int, step_distance_meters: float, x: float, y: float, z: float}>  $steps
     */
    public function __construct(
        public array $steps,
        public float $totalDistanceMeters,
        public float $baselineDistanceMeters,
        public float $distanceSavedPercent,
    ) {}

    /**
     * @return array<array-key, array{route_sequence: int, step_distance_meters: float}>
     */
    public function byKey(): array
    {
        $indexed = [];

        foreach ($this->steps as $step) {
            $indexed[$step['key']] = ['route_sequence' => $step['route_sequence'], 'step_distance_meters' => $step['step_distance_meters']];
        }

        return $indexed;
    }
}
