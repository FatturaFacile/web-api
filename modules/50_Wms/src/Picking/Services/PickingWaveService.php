<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Wms\Models\PickingCart;
use Modules\Wms\Models\PickingCartSlot;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingTaskLineAllocation;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveOrder;
use Modules\Wms\Picking\Contracts\PickingStockGateway;
use Modules\Wms\Picking\Enums\CartStatus;
use Modules\Wms\Picking\Enums\PickingStrategy;
use Modules\Wms\Picking\Enums\WaveStatus;
use Modules\Wms\Picking\Routing\RouteStop;
use Modules\Wms\Picking\Routing\SerpentineRoutingService;
use Modules\Wms\Picking\Support\PickingBinCatalog;

/**
 * Life cycle of a picking wave after it is generated: release to the floor, operator and cart assignment, route
 * recalculation, cancellation (which gives the stock holds and the cart back) and the data of the printable pick list.
 */
final class PickingWaveService
{
    public function __construct(
        private readonly PickingStockGateway $stock,
        private readonly PickPlanBuilder $planner,
        private readonly SerpentineRoutingService $routing,
    ) {}

    /**
     * Offers the wave to the operators.
     */
    public function release(PickingWave $wave): PickingWave
    {
        return DB::transaction(function () use ($wave): PickingWave {
            $locked = $this->lock($wave);
            $this->assertStatus($locked, [WaveStatus::Draft]);

            if (! PickingTask::query()->where('picking_wave_id', $locked->id)->exists()) {
                throw new BusinessRuleException(__('wms_picking.errors.wave_without_tasks'));
            }

            if ($locked->strategy === PickingStrategy::Cluster->value && $locked->cart_id === null) {
                throw new BusinessRuleException(__('wms_picking.errors.cart_required'));
            }

            $locked->update(['status' => WaveStatus::Released->value, 'released_at' => now()]);

            return $locked->refresh();
        });
    }

    /**
     * Changes what a wave carries besides its content: notes, planned start and operator.
     *
     * @param  array<string, mixed>  $data
     */
    public function update(PickingWave $wave, array $data): PickingWave
    {
        return DB::transaction(function () use ($wave, $data): PickingWave {
            $locked = $this->lock($wave);
            $this->assertStatus($locked, [WaveStatus::Draft, WaveStatus::Released, WaveStatus::InProgress, WaveStatus::PartiallyPicked]);
            $locked->update(array_intersect_key($data, array_flip(['notes', 'planned_start_at', 'cutoff_at'])));

            if (array_key_exists('assigned_user_id', $data)) {
                $this->assignUser($locked, $data['assigned_user_id'] !== null ? (string) $data['assigned_user_id'] : null);
            }

            return $locked->refresh();
        });
    }

    /**
     * Assigns the operator of the wave (and of its tasks nobody has started) and, for a cluster wave, its cart.
     */
    public function assign(PickingWave $wave, ?string $userId, ?string $cartId): PickingWave
    {
        return DB::transaction(function () use ($wave, $userId, $cartId): PickingWave {
            $locked = $this->lock($wave);
            $this->assertStatus($locked, [WaveStatus::Draft, WaveStatus::Released, WaveStatus::InProgress, WaveStatus::PartiallyPicked]);

            if ($userId !== null) {
                $this->assignUser($locked, $userId);
            }

            if ($cartId !== null) {
                $this->assignCart($locked, $cartId);
            }

            return $locked->refresh();
        });
    }

    /**
     * Routes the open stops again (after bins moved or coordinates were corrected). Only while nothing was picked.
     */
    public function recalculateRoute(PickingWave $wave): PickingWave
    {
        return DB::transaction(function () use ($wave): PickingWave {
            $locked = $this->lock($wave);
            $this->assertStatus($locked, [WaveStatus::Draft, WaveStatus::Released]);
            $this->assertNothingPicked($locked);

            $lines = PickingTaskLine::query()->where('picking_wave_id', $locked->id)->with('allocations')->get();
            $waveOrders = PickingWaveOrder::query()->where('picking_wave_id', $locked->id)->get()->keyBy('sales_order_id');
            $supplyByOrder = [];

            foreach ($lines as $line) {
                if ($line->sales_order_id !== null) {
                    $supplyByOrder[(string) $line->sales_order_id][] = $this->supplyRow((string) $line->sales_order_item_id, $line, (string) $line->quantity_requested);

                    continue;
                }

                foreach ($line->allocations as $allocation) {
                    $supplyByOrder[(string) $allocation->sales_order_id][] = $this->supplyRow((string) $allocation->sales_order_line_id, $line, (string) $allocation->quantity);
                }
            }

            $orders = [];

            foreach ($waveOrders->sortBy('sequence_no') as $orderId => $waveOrder) {
                if (isset($supplyByOrder[$orderId])) {
                    $orders[] = ['sales_order_id' => (string) $orderId, 'sequence' => (int) $waveOrder->sequence_no, 'supply' => $supplyByOrder[$orderId]];
                }
            }

            $slotByOrder = $waveOrders->filter(static fn (PickingWaveOrder $order): bool => $order->picking_cart_slot_id !== null)->map(static fn (PickingWaveOrder $order): string => (string) $order->picking_cart_slot_id)->all();
            $plan = $this->planner->build((string) $locked->tenant_id, PickingStrategy::from($locked->strategy), $orders, $slotByOrder);
            $assigned = PickingTask::query()->where('picking_wave_id', $locked->id)->whereNotNull('assigned_user_id')->value('assigned_user_id');

            $this->deleteContent($locked);

            foreach ($plan['tasks'] as $taskData) {
                $task = PickingTask::create([
                    'tenant_id' => $locked->tenant_id,
                    'picking_wave_id' => $locked->id,
                    'warehouse_id' => $locked->warehouse_id,
                    'zone_id' => $taskData['zone_id'],
                    'handoff_sequence' => $taskData['handoff_sequence'],
                    'assigned_user_id' => $assigned,
                    'status' => PickingTask::Pending,
                    'total_lines' => count($taskData['lines']),
                    'estimated_walk_distance_meters' => $taskData['distance'],
                ]);

                foreach ($taskData['lines'] as $line) {
                    $record = PickingTaskLine::create([
                        'tenant_id' => $locked->tenant_id,
                        'picking_task_id' => $task->id,
                        'picking_wave_id' => $locked->id,
                        'sales_order_id' => $line['sales_order_id'],
                        'sales_order_item_id' => $line['sales_order_item_id'],
                        'product_id' => $line['product_id'],
                        'kit_product_id' => $line['kit_product_id'] ?? null,
                        'stock_item_id' => $line['stock_item_id'],
                        'lot_id' => $line['lot_id'],
                        'source_location_id' => $line['bin_id'],
                        'target_cart_slot_id' => $line['target_cart_slot_id'],
                        'route_sequence' => $line['route_sequence'],
                        'step_distance_meters' => $line['step_distance_meters'],
                        'quantity_requested' => $line['quantity'],
                        'status' => 'pending',
                    ]);

                    foreach ($line['allocations'] as $allocation) {
                        PickingTaskLineAllocation::create([
                            'tenant_id' => $locked->tenant_id,
                            'picking_task_line_id' => $record->id,
                            'sales_order_id' => $allocation['sales_order_id'],
                            'sales_order_line_id' => $allocation['sales_order_line_id'],
                            'picking_wave_order_id' => $waveOrders->get($allocation['sales_order_id'])?->id,
                            'target_cart_slot_id' => $allocation['target_cart_slot_id'],
                            'quantity' => $allocation['quantity'],
                        ]);
                    }
                }
            }

            $locked->update([
                'total_lines' => $plan['total_lines'],
                'estimated_walk_distance_meters' => $plan['total_distance'],
                'baseline_walk_distance_meters' => $plan['baseline_distance'],
                'distance_saved_percent' => $plan['saved_percent'],
            ]);

            return $locked->refresh();
        });
    }

    /**
     * Cancels a wave nothing was picked in: the stock holds, the cart compartments and the orders go back.
     */
    public function cancel(PickingWave $wave): PickingWave
    {
        return DB::transaction(function () use ($wave): PickingWave {
            $locked = $this->lock($wave);
            $this->assertStatus($locked, [WaveStatus::Draft, WaveStatus::Released, WaveStatus::InProgress, WaveStatus::PartiallyPicked]);
            $this->assertNothingPicked($locked);
            $this->giveBack($locked);
            PickingTask::query()->where('picking_wave_id', $locked->id)->update(['status' => PickingTask::Cancelled]);
            $locked->update(['status' => WaveStatus::Cancelled->value, 'completed_at' => now()]);

            return $locked->refresh();
        });
    }

    /**
     * Deletes a draft wave together with its tasks, lines and order links.
     */
    public function delete(PickingWave $wave): void
    {
        DB::transaction(function () use ($wave): void {
            $locked = $this->lock($wave);
            $this->assertStatus($locked, [WaveStatus::Draft, WaveStatus::Cancelled]);

            if ($locked->status === WaveStatus::Draft->value) {
                $this->giveBack($locked);
            }

            $this->deleteContent($locked);
            PickingWaveOrder::query()->where('picking_wave_id', $locked->id)->forceDelete();
            $locked->delete();
        });
    }

    /**
     * The data of the printable pick list: the tasks in walking order with what to take where, for whom.
     *
     * @return array<string, mixed>
     */
    public function pickList(PickingWave $wave): array
    {
        $tasks = PickingTask::query()->where('picking_wave_id', $wave->id)->orderBy('handoff_sequence')->get();
        $lines = PickingTaskLine::query()->where('picking_wave_id', $wave->id)->with('allocations')->orderBy('route_sequence')->get();
        $bins = PickingBinCatalog::forBins((string) $wave->tenant_id, $lines->pluck('source_location_id')->filter()->map(static fn (mixed $id): string => (string) $id)->unique()->all());
        $items = StockItem::query()->whereIn('id', $lines->pluck('stock_item_id')->filter()->all())->get()->keyBy('id');
        $lots = StockLot::query()->whereIn('id', $lines->pluck('lot_id')->filter()->all())->get()->keyBy('id');
        $slots = PickingCartSlot::query()->whereIn('id', $lines->pluck('target_cart_slot_id')->merge($lines->flatMap(static fn (PickingTaskLine $line) => $line->allocations->pluck('target_cart_slot_id')))->filter()->unique()->all())->get()->keyBy('id');
        $waveOrders = PickingWaveOrder::query()->where('picking_wave_id', $wave->id)->with('salesOrder:id,order_number')->get()->keyBy('sales_order_id');

        $payload = [];

        foreach ($tasks as $task) {
            $payload[] = [
                'task_id' => $task->id,
                'handoff_sequence' => $task->handoff_sequence,
                'zone_id' => $task->zone_id,
                'estimated_walk_distance_meters' => (string) $task->estimated_walk_distance_meters,
                'lines' => $lines->where('picking_task_id', $task->id)->map(function (PickingTaskLine $line) use ($bins, $items, $lots, $slots, $waveOrders): array {
                    $bin = $bins[(string) $line->source_location_id] ?? null;
                    $item = $items->get((string) $line->stock_item_id);

                    return [
                        'route_sequence' => $line->route_sequence,
                        'bin_code' => $bin?->code,
                        'aisle' => $bin?->aisle,
                        'bay' => $bin?->bay_number,
                        'level' => $bin?->level_number,
                        'zone_code' => $bin?->zone_code,
                        'sku' => $item?->sku,
                        'name' => $item?->name,
                        'lot_number' => $line->lot_id !== null ? $lots->get((string) $line->lot_id)?->lot_number : null,
                        'quantity' => (string) $line->quantity_requested,
                        'slot_code' => $line->target_cart_slot_id !== null ? $slots->get((string) $line->target_cart_slot_id)?->slot_code : null,
                        'orders' => $line->sales_order_id !== null
                            ? [(string) $waveOrders->get((string) $line->sales_order_id)?->salesOrder?->order_number]
                            : $line->allocations->map(static fn (PickingTaskLineAllocation $allocation): array => [
                                'order_number' => (string) $waveOrders->get((string) $allocation->sales_order_id)?->salesOrder?->order_number,
                                'quantity' => (string) $allocation->quantity,
                                'tote_barcode' => $waveOrders->get((string) $allocation->sales_order_id)?->tote_barcode,
                            ])->values()->all(),
                    ];
                })->values()->all(),
            ];
        }

        return [
            'wave_id' => $wave->id,
            'wave_number' => $wave->wave_number,
            'strategy' => $wave->strategy,
            'status' => $wave->status,
            'orders' => $waveOrders->map(static fn (PickingWaveOrder $order): array => ['order_number' => (string) $order->salesOrder?->order_number, 'tote_barcode' => $order->tote_barcode, 'cart_slot_code' => $order->cart_slot_code])->values()->all(),
            'estimated_walk_distance_meters' => (string) $wave->estimated_walk_distance_meters,
            'distance_saved_percent' => (string) $wave->distance_saved_percent,
            'tasks' => $payload,
        ];
    }

    /**
     * Floor positions of the bins of a wave for the route map: the same grid every route of the wave was computed on.
     *
     * @return array<string, array<string, mixed>>
     */
    public function locations(PickingWave $wave): array
    {
        $binIds = PickingTaskLine::query()->where('picking_wave_id', $wave->id)->pluck('source_location_id')->filter()->map(static fn (mixed $id): string => (string) $id)->unique()->values()->all();
        $catalog = PickingBinCatalog::forBins((string) $wave->tenant_id, $binIds);
        $stops = array_map(static fn (object $bin): RouteStop => PickingBinCatalog::stop((string) $bin->id, $bin), array_values($catalog));
        $positions = $this->routing->positions($stops);
        $locations = [];

        foreach ($catalog as $binId => $bin) {
            $locations[$binId] = [
                'bin_id' => $binId,
                'bin_code' => (string) $bin->code,
                'barcode' => (string) $bin->barcode,
                'zone_code' => (string) $bin->zone_code,
                'aisle' => (string) $bin->aisle,
                'bay' => $bin->bay_number !== null ? (int) $bin->bay_number : null,
                'level' => $bin->level_number !== null ? (int) $bin->level_number : null,
                'x' => $positions[$binId]['x'] ?? 0.0,
                'y' => $positions[$binId]['y'] ?? 0.0,
                'z' => $positions[$binId]['z'] ?? 0.0,
            ];
        }

        return $locations;
    }

    /**
     * @return array{sales_order_item_id: string, product_id: string, kit_product_id: string|null, stock_item_id: string, bin_id: string, lot_id: string|null, quantity: string}
     */
    private function supplyRow(string $itemId, PickingTaskLine $line, string $quantity): array
    {
        return [
            'sales_order_item_id' => $itemId,
            'product_id' => (string) $line->product_id,
            'kit_product_id' => $line->kit_product_id !== null ? (string) $line->kit_product_id : null,
            'stock_item_id' => (string) $line->stock_item_id,
            'bin_id' => (string) $line->source_location_id,
            'lot_id' => $line->lot_id !== null ? (string) $line->lot_id : null,
            'quantity' => $quantity,
        ];
    }

    private function assignUser(PickingWave $wave, ?string $userId): void
    {
        $wave->update(['assigned_user_id' => $userId]);
        PickingTask::query()
            ->where('picking_wave_id', $wave->id)
            ->where('status', PickingTask::Pending)
            ->update(['assigned_user_id' => $userId]);
    }

    private function assignCart(PickingWave $wave, string $cartId): void
    {
        if ($wave->strategy !== PickingStrategy::Cluster->value) {
            throw new BusinessRuleException(__('wms_picking.errors.cart_not_applicable'));
        }

        $this->assertNothingPicked($wave);
        $cart = PickingCart::query()->where('tenant_id', $wave->tenant_id)->whereKey($cartId)->lockForUpdate()->first();
        $orders = PickingWaveOrder::query()->where('picking_wave_id', $wave->id)->orderBy('sequence_no')->get();

        if ($cart === null || (string) $cart->warehouse_id !== (string) $wave->warehouse_id) {
            throw ValidationException::withMessages(['cart_id' => [__('wms_picking.errors.cart_required')]]);
        }

        if ((string) $cart->id === (string) $wave->cart_id) {
            return;
        }

        if ($cart->status !== CartStatus::Available->value) {
            throw ValidationException::withMessages(['cart_id' => [__('wms_picking.errors.cart_not_available', ['code' => $cart->code])]]);
        }

        if ($cart->slot_count < $orders->count()) {
            throw ValidationException::withMessages(['cart_id' => [__('wms_picking.errors.cart_too_small', ['slots' => $cart->slot_count, 'orders' => $orders->count()])]]);
        }

        $this->freeCart($wave);
        $slots = PickingCartSlot::query()->where('picking_cart_id', $cart->id)->orderBy('slot_number')->lockForUpdate()->get()->values();
        $slotByOrder = [];

        foreach ($orders as $index => $waveOrder) {
            $slot = $slots->get($index);
            $waveOrder->update(['picking_cart_slot_id' => $slot?->id, 'cart_slot_code' => $slot?->slot_code]);
            $slot?->update(['current_wave_order_id' => $waveOrder->id]);
            $slotByOrder[(string) $waveOrder->sales_order_id] = (string) $slot?->id;
        }

        foreach (PickingTaskLine::query()->where('picking_wave_id', $wave->id)->get() as $line) {
            if ($line->sales_order_id !== null) {
                $line->update(['target_cart_slot_id' => $slotByOrder[(string) $line->sales_order_id] ?? null]);
            }
        }

        foreach (PickingTaskLineAllocation::query()->whereIn('picking_task_line_id', PickingTaskLine::query()->where('picking_wave_id', $wave->id)->select('id'))->get() as $allocation) {
            $allocation->update(['target_cart_slot_id' => $slotByOrder[(string) $allocation->sales_order_id] ?? null]);
        }

        $cart->update(['status' => CartStatus::InUse->value]);
        $wave->update(['cart_id' => $cart->id]);
    }

    private function freeCart(PickingWave $wave): void
    {
        if ($wave->cart_id === null) {
            return;
        }

        PickingCartSlot::query()->where('picking_cart_id', $wave->cart_id)->update(['current_wave_order_id' => null]);
        PickingCart::query()->whereKey($wave->cart_id)->where('status', CartStatus::InUse->value)->update(['status' => CartStatus::Available->value]);
    }

    /**
     * Gives the stock holds of the orders and the cart back.
     */
    private function giveBack(PickingWave $wave): void
    {
        foreach (PickingWaveOrder::query()->where('picking_wave_id', $wave->id)->get() as $waveOrder) {
            $this->stock->release((string) $waveOrder->sales_order_id);
        }

        $this->freeCart($wave);
    }

    private function deleteContent(PickingWave $wave): void
    {
        $lineIds = PickingTaskLine::query()->where('picking_wave_id', $wave->id)->pluck('id');
        PickingTaskLineAllocation::query()->whereIn('picking_task_line_id', $lineIds)->forceDelete();
        PickingTaskLine::query()->where('picking_wave_id', $wave->id)->forceDelete();
        PickingTask::query()->where('picking_wave_id', $wave->id)->forceDelete();
    }

    private function assertNothingPicked(PickingWave $wave): void
    {
        $touched = PickingTaskLine::query()->where('picking_wave_id', $wave->id)->whereIn('status', ['picked', 'short_picked'])->exists();

        if ($touched) {
            throw new BusinessRuleException(__('wms_picking.errors.work_started'));
        }
    }

    private function lock(PickingWave $wave): PickingWave
    {
        return PickingWave::query()->whereKey($wave->id)->lockForUpdate()->firstOrFail();
    }

    /**
     * @param  list<WaveStatus>  $allowed
     */
    private function assertStatus(PickingWave $wave, array $allowed): void
    {
        if (! in_array($wave->status, array_map(static fn (WaveStatus $status): string => $status->value, $allowed), true)) {
            throw new BusinessRuleException(__('wms_picking.errors.invalid_transition', ['status' => $wave->status]));
        }
    }
}
