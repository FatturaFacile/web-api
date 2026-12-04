<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Picking\Enums\PickingStrategy;
use Modules\Wms\Picking\Routing\RouteStop;
use Modules\Wms\Picking\Routing\SerpentineRoutingService;
use Modules\Wms\Picking\Support\PickingBinCatalog;

/**
 * Turns what the orders of a wave will take from the shelves into routed pick tasks, according to the strategy:
 *  - wave: every order line is a stop of one consolidated route;
 *  - batch: identical (item, lot, bin) lines of several orders become one stop with allocations for the put-wall;
 *  - cluster: one route like the wave, every stop carrying the cart compartment of its order;
 *  - zone: the stops are split by warehouse zone into sequential tasks, each routed on its own.
 * The supply rows are already exploded by the stock gateway (a phantom kit appears as its components, each row naming
 * its `kit_product_id`); the plan carries that trace to its lines.
 * The walking distance of the whole plan is compared with picking order by order (the baseline).
 */
final readonly class PickPlanBuilder
{
    public function __construct(private SerpentineRoutingService $routing) {}

    /**
     * @param  list<array{sales_order_id: string, sequence: int, supply: list<array{sales_order_item_id: string, product_id: string, stock_item_id: string, bin_id: string, lot_id: string|null, quantity: string, kit_product_id?: string|null}>}>  $orders
     * @param  array<string, string>  $slotByOrder  sales order id => cart slot id (cluster)
     * @return array{tasks: list<array{zone_id: string|null, zone_code: string|null, handoff_sequence: int, distance: float, lines: list<array<string, mixed>>}>, total_distance: float, baseline_distance: float, saved_percent: float, total_lines: int, total_units: string}
     */
    public function build(string $tenantId, PickingStrategy $strategy, array $orders, array $slotByOrder = []): array
    {
        $raw = [];

        foreach ($orders as $order) {
            foreach ($order['supply'] as $row) {
                $raw[] = ['order_id' => $order['sales_order_id']] + $row;
            }
        }

        if ($raw === []) {
            return ['tasks' => [], 'total_distance' => 0.0, 'baseline_distance' => 0.0, 'saved_percent' => 0.0, 'total_lines' => 0, 'total_units' => '0.0000'];
        }

        $catalog = PickingBinCatalog::forBins($tenantId, array_column($raw, 'bin_id'));

        foreach ($raw as $row) {
            $bin = $catalog[$row['bin_id']] ?? null;

            if ($bin === null) {
                throw new BusinessRuleException(__('wms_picking.errors.bin_unknown'));
            }

            if ($bin->is_pickable !== null && ! (bool) $bin->is_pickable) {
                throw new BusinessRuleException(__('wms_picking.errors.bin_not_pickable', ['bin' => $bin->code]));
            }
        }

        $floor = $this->floor($raw, $catalog);
        $baseline = $this->baseline($orders, $raw, $floor);
        $lines = $strategy === PickingStrategy::Batch ? $this->aggregate($raw, $slotByOrder) : $this->perOrderLines($raw, $slotByOrder);

        $groups = [];

        foreach ($lines as $line) {
            $bin = $catalog[$line['bin_id']];
            $groups[$strategy === PickingStrategy::Zone ? (string) $bin->zone_id : ''][] = $line;
        }

        if ($strategy === PickingStrategy::Zone) {
            uksort($groups, static fn (string $left, string $right): int => strnatcasecmp((string) ($catalog[$groups[$left][0]['bin_id']]->zone_code), (string) ($catalog[$groups[$right][0]['bin_id']]->zone_code)));
        }

        $tasks = [];
        $total = 0.0;
        $totalLines = 0;
        $handoff = 0;

        foreach ($groups as $zoneId => $groupLines) {
            $stops = [];

            foreach ($groupLines as $index => $line) {
                $stops[] = $this->stopOf((string) $index, $catalog[$line['bin_id']], $floor);
            }

            $plan = $this->routing->route($stops);
            $byKey = $plan->byKey();

            foreach ($groupLines as $index => $line) {
                $step = $byKey[(string) $index];
                $groupLines[$index]['route_sequence'] = $step['route_sequence'];
                $groupLines[$index]['step_distance_meters'] = $step['step_distance_meters'];
                $groupLines[$index]['location'] = $this->describe($catalog[$line['bin_id']], $floor['positions'][$line['bin_id']]);
            }

            usort($groupLines, static fn (array $left, array $right): int => $left['route_sequence'] <=> $right['route_sequence']);
            $total += $plan->totalDistanceMeters;
            $totalLines += count($groupLines);
            $tasks[] = [
                'zone_id' => $zoneId === '' ? null : $zoneId,
                'zone_code' => $zoneId === '' ? null : (string) $catalog[$groupLines[0]['bin_id']]->zone_code,
                'handoff_sequence' => ++$handoff,
                'distance' => $plan->totalDistanceMeters,
                'lines' => $groupLines,
            ];
        }

        $units = '0';

        foreach ($raw as $row) {
            $units = Quantity::add($units, $row['quantity']);
        }

        return [
            'tasks' => $tasks,
            'total_distance' => round($total, 2),
            'baseline_distance' => round($baseline, 2),
            'saved_percent' => $baseline > 0.0 ? round(max(0.0, ($baseline - $total) / $baseline * 100.0), 2) : 0.0,
            'total_lines' => $totalLines,
            'total_units' => $units,
        ];
    }

    /**
     * One line per order line and bin.
     *
     * @param  list<array<string, mixed>>  $raw
     * @param  array<string, string>  $slotByOrder
     * @return list<array<string, mixed>>
     */
    private function perOrderLines(array $raw, array $slotByOrder): array
    {
        $lines = [];

        foreach ($raw as $row) {
            $slot = $slotByOrder[$row['order_id']] ?? null;
            $lines[] = [
                'sales_order_id' => $row['order_id'],
                'sales_order_item_id' => $row['sales_order_item_id'],
                'product_id' => $row['product_id'],
                'stock_item_id' => $row['stock_item_id'],
                'bin_id' => $row['bin_id'],
                'lot_id' => $row['lot_id'],
                'quantity' => $row['quantity'],
                'kit_product_id' => $row['kit_product_id'] ?? null,
                'target_cart_slot_id' => $slot,
                'allocations' => [],
            ];
        }

        return $lines;
    }

    /**
     * One line per item, lot and bin, with the share of every order line as an allocation.
     *
     * @param  list<array<string, mixed>>  $raw
     * @param  array<string, string>  $slotByOrder
     * @return list<array<string, mixed>>
     */
    private function aggregate(array $raw, array $slotByOrder): array
    {
        $lines = [];

        foreach ($raw as $row) {
            $key = $row['stock_item_id'].'|'.$row['bin_id'].'|'.($row['lot_id'] ?? '');

            $lines[$key] ??= [
                'sales_order_id' => null,
                'sales_order_item_id' => null,
                'product_id' => $row['product_id'],
                'stock_item_id' => $row['stock_item_id'],
                'bin_id' => $row['bin_id'],
                'lot_id' => $row['lot_id'],
                'quantity' => '0',
                'kit_product_id' => $row['kit_product_id'] ?? null,
                'target_cart_slot_id' => null,
                'allocations' => [],
            ];
            // A consolidated stop serves several order lines: it names a kit only when they all come from the same one.
            if (($lines[$key]['kit_product_id'] ?? null) !== ($row['kit_product_id'] ?? null)) {
                $lines[$key]['kit_product_id'] = null;
            }
            $lines[$key]['quantity'] = Quantity::add($lines[$key]['quantity'], $row['quantity']);
            $lines[$key]['allocations'][] = [
                'sales_order_id' => $row['order_id'],
                'sales_order_line_id' => $row['sales_order_item_id'],
                'quantity' => $row['quantity'],
                'target_cart_slot_id' => $slotByOrder[$row['order_id']] ?? null,
            ];
        }

        return array_values($lines);
    }

    /**
     * The floor shared by every route of the wave: aisle order, grid pitches and the position of every bin.
     *
     * @param  list<array<string, mixed>>  $raw
     * @param  array<string, object>  $catalog
     * @return array{positions: array<string, array{x: float, y: float, z: float}>, stops: array<string, RouteStop>}
     */
    private function floor(array $raw, array $catalog): array
    {
        $stops = [];

        foreach (array_unique(array_column($raw, 'bin_id')) as $binId) {
            $stops[] = PickingBinCatalog::stop((string) $binId, $catalog[$binId]);
        }

        $normalized = $this->routing->normalize($stops);
        $byBin = [];
        $positions = [];

        foreach ($normalized as $stop) {
            $byBin[$stop->key] = $stop;
            $positions[$stop->key] = ['x' => (float) $stop->x, 'y' => (float) $stop->y, 'z' => (float) $stop->z];
        }

        return ['positions' => $positions, 'stops' => $byBin];
    }

    /**
     * A stop of a route, positioned on the shared floor.
     *
     * @param  array{positions: array<string, array{x: float, y: float, z: float}>, stops: array<string, RouteStop>}  $floor
     */
    private function stopOf(string $key, object $bin, array $floor): RouteStop
    {
        $base = $floor['stops'][(string) $bin->id];

        return new RouteStop($key, $base->zone, $base->aisle, $base->bay, $base->level, $base->x, $base->y, $base->z, $base->walkSequence, $base->binCode);
    }

    /**
     * Length of picking order by order, in the order and line sequence the orders were taken.
     *
     * @param  list<array{sales_order_id: string, sequence: int, supply: list<array<string, mixed>>}>  $orders
     * @param  list<array<string, mixed>>  $raw
     * @param  array{positions: array<string, array{x: float, y: float, z: float}>, stops: array<string, RouteStop>}  $floor
     */
    private function baseline(array $orders, array $raw, array $floor): float
    {
        $stops = [];
        $trips = [];

        foreach ($raw as $index => $row) {
            $stops[] = $this->stopOf((string) $index, (object) ['id' => $row['bin_id']], $floor);
            $trips[$row['order_id']][] = (string) $index;
        }

        $total = 0.0;

        foreach ($orders as $order) {
            if (isset($trips[$order['sales_order_id']])) {
                $total += $this->routing->tourLength($stops, $trips[$order['sales_order_id']]);
            }
        }

        return $total;
    }

    /**
     * @param  array{x: float, y: float, z: float}  $position
     * @return array{bin_id: string, bin_code: string, barcode: string, zone_id: string, zone_code: string, aisle: string, bay: int|null, level: int|null, x: float, y: float, z: float}
     */
    private function describe(object $bin, array $position): array
    {
        return [
            'bin_id' => (string) $bin->id,
            'bin_code' => (string) $bin->code,
            'barcode' => (string) $bin->barcode,
            'zone_id' => (string) $bin->zone_id,
            'zone_code' => (string) $bin->zone_code,
            'aisle' => (string) $bin->aisle,
            'bay' => $bin->bay_number !== null ? (int) $bin->bay_number : null,
            'level' => $bin->level_number !== null ? (int) $bin->level_number : null,
            'x' => $position['x'],
            'y' => $position['y'],
            'z' => $position['z'],
        ];
    }
}
