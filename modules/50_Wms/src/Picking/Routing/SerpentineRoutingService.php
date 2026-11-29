<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Routing;

use InvalidArgumentException;

/**
 * Orders the stops of a pick list as a serpentine (S-shape) walk and refines it with 2-opt.
 *
 * Model of the floor: aisles run along Y and are laid side by side along X; a front cross aisle at Y = 0 (where the
 * depot is) and a back cross aisle at the far end connect them. Inside an aisle the picker walks Y; between two aisles
 * the cheaper of the two cross aisles is taken plus the lateral distance; every meter of vertical reach (Z) costs
 * `vertical_weight` meters of walking. The S-shape visits the aisles in order, up one and down the next, then 2-opt
 * only ever accepts a shorter tour, so zone transitions and sparse aisles get skipped sensibly while an already good
 * S-shape stays untouched. The result is deterministic for the same stops. Distances are in meters, the tour starts and
 * ends at the depot, and the baseline is the same floor walked order by order in the given line order.
 */
final class SerpentineRoutingService
{
    private const float Epsilon = 1.0e-9;

    /**
     * @param  list<RouteStop>  $stops
     * @param  list<list<string>>|null  $baselineTrips  stop keys per order trip in picking order; defaults to one trip with all stops
     */
    public function route(array $stops, ?array $baselineTrips = null): RoutePlan
    {
        if ($stops === []) {
            return new RoutePlan([], 0.0, 0.0, 0.0);
        }

        $points = $this->resolve($stops);
        $backY = max(array_map(static fn (array $point): float => $point['y'], $points));
        $sequence = $this->serpentine($stops, $points);
        $sequence = $this->twoOpt($sequence, $points, $backY);

        $depot = ['x' => 0.0, 'y' => 0.0, 'z' => 0.0, 'aisle' => null];
        $steps = [];
        $previous = $depot;
        $total = 0.0;

        foreach ($sequence as $index => $key) {
            $distance = $this->distance($previous, $points[$key], $backY);
            $total += $distance;
            $steps[] = [
                'key' => $key,
                'route_sequence' => $index + 1,
                'step_distance_meters' => round($distance, 2),
                'x' => $points[$key]['x'],
                'y' => $points[$key]['y'],
                'z' => $points[$key]['z'],
            ];
            $previous = $points[$key];
        }

        $total += $this->distance($previous, $depot, $backY);
        $baseline = $this->baseline($baselineTrips ?? [array_map(static fn (RouteStop $stop): string => $stop->key, $stops)], $points, $backY);
        $saved = $baseline > 0.0 ? max(0.0, ($baseline - $total) / $baseline * 100.0) : 0.0;

        return new RoutePlan($steps, round($total, 2), round($baseline, 2), round($saved, 2));
    }

    /**
     * The floor position (meters) of every stop: measured coordinates, else the grid of aisle, bay and level.
     *
     * @param  list<RouteStop>  $stops
     * @return array<string, array{x: float, y: float, z: float}>
     */
    public function positions(array $stops): array
    {
        $positions = [];

        foreach ($this->resolve($stops) as $key => $point) {
            $positions[$key] = ['x' => $point['x'], 'y' => $point['y'], 'z' => $point['z']];
        }

        return $positions;
    }

    /**
     * The same stops with their position made explicit, so that subsets of them can be routed on the same floor.
     *
     * @param  list<RouteStop>  $stops
     * @return list<RouteStop>
     */
    public function normalize(array $stops): array
    {
        $positions = $this->positions($stops);

        return array_map(static fn (RouteStop $stop): RouteStop => new RouteStop(
            key: $stop->key,
            zone: $stop->zone,
            aisle: $stop->aisle,
            bay: $stop->bay,
            level: $stop->level,
            x: $positions[$stop->key]['x'],
            y: $positions[$stop->key]['y'],
            z: $positions[$stop->key]['z'],
            walkSequence: $stop->walkSequence,
            binCode: $stop->binCode,
        ), $stops);
    }

    /**
     * Length of a tour that visits the stops in the given order and comes back to the depot.
     *
     * @param  list<RouteStop>  $stops
     * @param  list<string>  $keys
     */
    public function tourLength(array $stops, array $keys): float
    {
        $points = $this->resolve($stops);
        $backY = max(array_map(static fn (array $point): float => $point['y'], $points));

        return round($this->tour($keys, $points, $backY), 2);
    }

    /**
     * @param  list<RouteStop>  $stops
     * @return array<string, array{x: float, y: float, z: float, aisle: string|null}>
     */
    private function resolve(array $stops): array
    {
        $aislePitch = (float) config('wms_picking.routing.aisle_pitch_m', 3.0);
        $bayPitch = (float) config('wms_picking.routing.bay_pitch_m', 1.2);
        $levelPitch = (float) config('wms_picking.routing.level_pitch_m', 0.45);

        $aisles = array_values(array_unique(array_map(static fn (RouteStop $stop): string => $stop->zone."\0".$stop->aisle, $stops)));
        usort($aisles, static fn (string $left, string $right): int => strnatcasecmp($left, $right));
        $aisleIndex = array_flip($aisles);

        $points = [];

        foreach ($stops as $stop) {
            if (isset($points[$stop->key])) {
                throw new InvalidArgumentException("Duplicate route stop [{$stop->key}].");
            }

            $aisle = $stop->zone."\0".$stop->aisle;
            $points[$stop->key] = [
                'x' => $stop->x ?? $aisleIndex[$aisle] * $aislePitch,
                'y' => $stop->y ?? ((float) ($stop->bay ?? $stop->walkSequence ?? 0)) * $bayPitch,
                'z' => $stop->z ?? ((float) ($stop->level ?? 0)) * $levelPitch,
                'aisle' => $aisle,
            ];
        }

        return $points;
    }

    /**
     * Visits the aisles left to right, ascending in the first one and alternating from there.
     *
     * @param  list<RouteStop>  $stops
     * @param  array<string, array{x: float, y: float, z: float, aisle: string|null}>  $points
     * @return list<string>
     */
    private function serpentine(array $stops, array $points): array
    {
        $byAisle = [];

        foreach ($stops as $stop) {
            $byAisle[(string) $points[$stop->key]['aisle']][] = $stop;
        }

        uksort($byAisle, static function (string $left, string $right) use ($byAisle, $points): int {
            $leftPoint = $points[$byAisle[$left][0]->key];
            $rightPoint = $points[$byAisle[$right][0]->key];

            return [$leftPoint['x']] <=> [$rightPoint['x']] ?: strnatcasecmp($left, $right);
        });

        $sequence = [];
        $ascending = true;

        foreach ($byAisle as $aisleStops) {
            usort($aisleStops, static function (RouteStop $left, RouteStop $right) use ($points, $ascending): int {
                $order = [$points[$left->key]['y']] <=> [$points[$right->key]['y']]
                    ?: [$points[$left->key]['z']] <=> [$points[$right->key]['z']]
                    ?: strnatcasecmp($left->binCode.$left->key, $right->binCode.$right->key);

                return $ascending ? $order : -$order;
            });

            foreach ($aisleStops as $stop) {
                $sequence[] = $stop->key;
            }

            $ascending = ! $ascending;
        }

        return $sequence;
    }

    /**
     * Reverses any stretch of the tour whose reversal makes it shorter, until no reversal helps (or the pass cap).
     *
     * @param  list<string>  $sequence
     * @param  array<string, array{x: float, y: float, z: float, aisle: string|null}>  $points
     * @return list<string>
     */
    private function twoOpt(array $sequence, array $points, float $backY): array
    {
        $count = count($sequence);

        if ($count < 3) {
            return $sequence;
        }

        $depot = ['x' => 0.0, 'y' => 0.0, 'z' => 0.0, 'aisle' => null];
        $at = static function (int $index) use (&$sequence, $points, $depot, $count): array {
            return $index < 0 || $index >= $count ? $depot : $points[$sequence[$index]];
        };
        $passes = max(1, (int) config('wms_picking.routing.max_two_opt_passes', 25));

        for ($pass = 0; $pass < $passes; $pass++) {
            $improved = false;

            for ($i = 0; $i < $count - 1; $i++) {
                for ($j = $i + 1; $j < $count; $j++) {
                    $before = $this->distance($at($i - 1), $at($i), $backY) + $this->distance($at($j), $at($j + 1), $backY);
                    $after = $this->distance($at($i - 1), $at($j), $backY) + $this->distance($at($i), $at($j + 1), $backY);

                    if ($after + self::Epsilon < $before) {
                        $reversed = array_reverse(array_slice($sequence, $i, $j - $i + 1));
                        array_splice($sequence, $i, $j - $i + 1, $reversed);
                        $improved = true;
                    }
                }
            }

            if (! $improved) {
                break;
            }
        }

        return $sequence;
    }

    /**
     * @param  list<list<string>>  $trips
     * @param  array<string, array{x: float, y: float, z: float, aisle: string|null}>  $points
     */
    private function baseline(array $trips, array $points, float $backY): float
    {
        $total = 0.0;

        foreach ($trips as $trip) {
            $total += $this->tour($trip, $points, $backY);
        }

        return $total;
    }

    /**
     * @param  list<string>  $keys
     * @param  array<string, array{x: float, y: float, z: float, aisle: string|null}>  $points
     */
    private function tour(array $keys, array $points, float $backY): float
    {
        $depot = ['x' => 0.0, 'y' => 0.0, 'z' => 0.0, 'aisle' => null];
        $previous = $depot;
        $total = 0.0;

        foreach ($keys as $key) {
            if (! isset($points[$key])) {
                throw new InvalidArgumentException("Unknown route stop [{$key}].");
            }

            $total += $this->distance($previous, $points[$key], $backY);
            $previous = $points[$key];
        }

        return $keys === [] ? 0.0 : $total + $this->distance($previous, $depot, $backY);
    }

    /**
     * Walking distance between two points of the floor (symmetric).
     *
     * @param  array{x: float, y: float, z: float, aisle: string|null}  $from
     * @param  array{x: float, y: float, z: float, aisle: string|null}  $to
     */
    private function distance(array $from, array $to, float $backY): float
    {
        $vertical = (float) config('wms_picking.routing.vertical_weight', 2.5) * abs($from['z'] - $to['z']);
        $lateral = abs($from['x'] - $to['x']);

        if ($from['aisle'] !== null && $from['aisle'] === $to['aisle']) {
            return abs($from['y'] - $to['y']) + $vertical;
        }

        $viaFront = $from['y'] + $to['y'];
        $viaBack = ($backY - $from['y']) + ($backY - $to['y']);

        return $lateral + min($viaFront, $viaBack) + $vertical;
    }
}
