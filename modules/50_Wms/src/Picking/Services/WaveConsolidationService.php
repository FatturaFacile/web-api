<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use App\Models\SalesOrder;
use App\Support\Database\TransactionLock;
use Illuminate\Database\Eloquent\Collection as EloquentCollection;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Inventory\Models\ShippingCarrier;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Services\SalesOrderReservationService;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Models\PickingCart;
use Modules\Wms\Models\PickingCartSlot;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingTaskLineAllocation;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveOrder;
use Modules\Wms\Models\PickingWaveRule;
use Modules\Wms\Picking\Contracts\PickingStockGateway;
use Modules\Wms\Picking\Enums\CartStatus;
use Modules\Wms\Picking\Enums\PickingStrategy;
use Modules\Wms\Picking\Enums\WaveStatus;
use Modules\Wms\Picking\Support\ShippingAddressParser;
use Modules\Wms\Services\WmsNumbering;

/**
 * Wave consolidation: picks the open sales orders that fit the criteria (filters or a saved wave rule) and are not in
 * another active wave, holds their stock, and builds the routed pick tasks of the chosen strategy. The same selection
 * runs read-only for the preview, so the planner sees the orders, units, weight, cart compartments and the walking
 * distance saved before the wave is created.
 */
final class WaveConsolidationService
{
    /** Wave statuses that still own their sales orders. */
    public const array ActiveWaveStatuses = ['draft', 'released', 'in_progress', 'partially_picked', 'picked', 'packing'];

    public function __construct(
        private readonly PickingStockGateway $stock,
        private readonly PickPlanBuilder $planner,
        private readonly WmsNumbering $numbering,
    ) {}

    /**
     * Read-only simulation of a wave: the orders it would take, their totals and the routed walk.
     *
     * @return array<string, mixed>
     */
    public function preview(string $tenantId, WaveCriteria $criteria, PickingStrategy $strategy, ?string $cartId = null): array
    {
        $selection = $this->select($tenantId, $criteria, false, null);
        $orders = $selection['orders'];
        $plan = $this->planner->build($tenantId, $strategy, array_map(static fn (array $entry): array => ['sales_order_id' => $entry['order_id'], 'sequence' => $entry['sequence'], 'supply' => $entry['supply']], $orders));
        $slotsNeeded = $strategy === PickingStrategy::Cluster ? count($orders) : 0;
        $cart = $cartId !== null ? PickingCart::query()->where('tenant_id', $tenantId)->find($cartId) : null;

        return [
            'strategy' => $strategy->value,
            'orders' => array_map(static fn (array $entry): array => [
                'sales_order_id' => $entry['order_id'],
                'order_number' => $entry['order_number'],
                'customer' => $entry['customer'],
                'lines' => $entry['lines'],
                'units' => $entry['units'],
                'weight_kg' => $entry['weight_kg'],
                'shortages' => $entry['shortages'],
            ], $orders),
            'totals' => [
                'orders' => count($orders),
                'lines' => $plan['total_lines'],
                'units' => $plan['total_units'],
                'weight_kg' => $selection['weight_kg'],
                'required_cart_slots' => $slotsNeeded,
                'cart_slots_available' => $cart?->slot_count,
                'estimated_walk_distance_meters' => $plan['total_distance'],
                'baseline_walk_distance_meters' => $plan['baseline_distance'],
                'distance_saved_percent' => $plan['saved_percent'],
                'tasks' => count($plan['tasks']),
            ],
            'skipped' => $selection['skipped'],
        ];
    }

    /**
     * Creates a draft wave with its orders, routed tasks and lines, holding the stock of the orders.
     *
     * @param  array{rule_id?: string|null, cart_id?: string|null, staging_bin_id?: string|null, assigned_user_id?: string|null, planned_start_at?: string|null, notes?: string|null}  $options
     */
    public function generate(string $tenantId, WaveCriteria $criteria, PickingStrategy $strategy, array $options, ?string $userId): PickingWave
    {
        return DB::transaction(function () use ($tenantId, $criteria, $strategy, $options, $userId): PickingWave {
            TransactionLock::acquire("wms:wavegen:{$tenantId}");

            $cart = null;

            if ($strategy === PickingStrategy::Cluster) {
                $cart = $this->lockedCart($tenantId, (string) ($options['cart_id'] ?? ''), $criteria->warehouseId);
                $criteria = $criteria->withMaxOrders((int) $cart->slot_count);
            }

            if ($criteria->salesOrderIds !== []) {
                $this->assertNotInActiveWave($tenantId, $criteria->salesOrderIds);
            }

            $selection = $this->select($tenantId, $criteria, true, $userId);
            $orders = $selection['orders'];

            if ($orders === []) {
                throw new BusinessRuleException(__('wms_picking.errors.no_eligible_orders'));
            }

            $stagingBinId = $this->stock->stagingBinId($criteria->warehouseId, $options['staging_bin_id'] ?? null);

            $wave = PickingWave::create([
                'tenant_id' => $tenantId,
                'warehouse_id' => $criteria->warehouseId,
                'wave_number' => $this->numbering->next(PickingWave::class, 'wave_number', 'PW', $tenantId),
                'rule_id' => $options['rule_id'] ?? null,
                'strategy' => $strategy->value,
                'status' => WaveStatus::Draft->value,
                'cart_id' => $cart?->id,
                'staging_bin_id' => $stagingBinId,
                'cutoff_at' => $criteria->cutoffTime !== null ? Carbon::today()->setTimeFromTimeString($criteria->cutoffTime) : null,
                'planned_start_at' => $options['planned_start_at'] ?? null,
                'assigned_user_id' => $options['assigned_user_id'] ?? null,
                'created_by' => $userId,
                'notes' => $options['notes'] ?? null,
            ]);

            $waveOrders = $this->attachOrders($wave, $orders, $cart);
            $slotByOrder = [];

            foreach ($waveOrders as $orderId => $waveOrder) {
                if ($waveOrder->picking_cart_slot_id !== null) {
                    $slotByOrder[$orderId] = (string) $waveOrder->picking_cart_slot_id;
                }
            }

            $plan = $this->planner->build($tenantId, $strategy, array_map(static fn (array $entry): array => ['sales_order_id' => $entry['order_id'], 'sequence' => $entry['sequence'], 'supply' => $entry['supply']], $orders), $slotByOrder);
            $this->persistTasks($wave, $plan, $orders, $waveOrders, (string) ($options['assigned_user_id'] ?? ''));

            $wave->update([
                'total_orders' => count($orders),
                'total_lines' => $plan['total_lines'],
                'total_units' => $plan['total_units'],
                'total_weight_kg' => array_sum(array_map(static fn (array $entry): float => (float) $entry['weight_kg'], $orders)),
                'estimated_walk_distance_meters' => $plan['total_distance'],
                'baseline_walk_distance_meters' => $plan['baseline_distance'],
                'distance_saved_percent' => $plan['saved_percent'],
            ]);

            return $wave->refresh();
        });
    }

    /**
     * Selects the eligible orders in delivery-date order, holds (or, for a preview, only counts) their stock and applies
     * the size caps.
     *
     * @return array{orders: list<array<string, mixed>>, weight_kg: string, skipped: list<array{sales_order_id: string, order_number: string, reason: string}>}
     */
    private function select(string $tenantId, WaveCriteria $criteria, bool $reserve, ?string $userId): array
    {
        $candidates = $this->eligibleOrders($tenantId, $criteria);
        $taken = [];
        $orders = [];
        $skipped = [];
        $lineCount = 0;
        $weight = '0';

        foreach ($candidates as $order) {
            if ($criteria->maxOrders !== null && count($orders) >= $criteria->maxOrders) {
                break;
            }

            $openLines = $this->openLines($order);
            $orderWeight = $this->weightOf($order);

            if ($criteria->maxLines !== null && $lineCount + $openLines > $criteria->maxLines) {
                $skipped[] = ['sales_order_id' => (string) $order->id, 'order_number' => (string) $order->order_number, 'reason' => 'max_lines'];

                continue;
            }

            if ($criteria->maxWeightKg !== null && Quantity::compare(Quantity::add($weight, $orderWeight, 3), $criteria->maxWeightKg) > 0) {
                $skipped[] = ['sales_order_id' => (string) $order->id, 'order_number' => (string) $order->order_number, 'reason' => 'max_weight'];

                continue;
            }

            $held = $reserve
                ? $this->stock->reserve((string) $order->id, $criteria->warehouseId, $userId)
                : $this->stock->preview((string) $order->id, $criteria->warehouseId, $taken);

            if ($held['supply'] === []) {
                $skipped[] = ['sales_order_id' => (string) $order->id, 'order_number' => (string) $order->order_number, 'reason' => 'no_stock'];

                continue;
            }

            $units = array_reduce($held['supply'], static fn (string $sum, array $row): string => Quantity::add($sum, $row['quantity']), '0');
            $orders[] = [
                'order_id' => (string) $order->id,
                'order_number' => (string) $order->order_number,
                'customer' => $this->customerName($order),
                'sequence' => count($orders) + 1,
                'supply' => $held['supply'],
                'shortages' => $held['shortages'],
                'lines' => $openLines,
                'units' => $units,
                'weight_kg' => $orderWeight,
            ];
            $lineCount += $openLines;
            $weight = Quantity::add($weight, $orderWeight, 3);
        }

        return ['orders' => $orders, 'weight_kg' => $weight, 'skipped' => $skipped];
    }

    /**
     * Open sales orders of the warehouse that pass the filters and are not in an active wave, the most urgent first.
     *
     * @return EloquentCollection<int, SalesOrder>
     */
    private function eligibleOrders(string $tenantId, WaveCriteria $criteria): EloquentCollection
    {
        $query = SalesOrder::query()
            ->with(['items', 'contact'])
            ->where('tenant_id', $tenantId)
            ->whereIn('status', SalesOrderReservationService::RESERVABLE_STATUSES)
            ->where(static fn ($inner) => $inner->whereNull('warehouse_id')->orWhere('warehouse_id', $criteria->warehouseId))
            ->whereNotIn('id', DB::table('picking_wave_orders as pwo')
                ->join('picking_waves as pw', 'pw.id', '=', 'pwo.picking_wave_id')
                ->where('pwo.tenant_id', $tenantId)
                ->whereNull('pw.deleted_at')
                ->whereIn('pw.status', self::ActiveWaveStatuses)
                ->select('pwo.sales_order_id'))
            ->whereNotIn('id', DB::table('stock_pick_lists')
                ->where('origin_document_type', (new SalesOrder)->getMorphClass())
                ->whereNotIn('status', ['cancelled', 'shipped'])
                ->whereNotNull('origin_document_id')
                ->select('origin_document_id'))
            ->when($criteria->customerId !== null, static fn ($q) => $q->where('contact_id', $criteria->customerId))
            ->when($criteria->salesOrderIds !== [], static fn ($q) => $q->whereIn('id', $criteria->salesOrderIds))
            ->when($criteria->deliveryDateFrom !== null, static fn ($q) => $q->whereRaw('COALESCE(confirmed_delivery_date, requested_delivery_date, due_date) >= ?', [$criteria->deliveryDateFrom]))
            ->when($criteria->deliveryDateTo !== null, static fn ($q) => $q->whereRaw('COALESCE(confirmed_delivery_date, requested_delivery_date, due_date) <= ?', [$criteria->deliveryDateTo]))
            ->when($criteria->cutoffTime !== null, static fn ($q) => $q->whereRaw('COALESCE(confirmed_at, created_at) <= ?', [Carbon::today()->setTimeFromTimeString((string) $criteria->cutoffTime)->toDateTimeString()]))
            ->when($criteria->productCategoryId !== null, static fn ($q) => $q->whereHas('items', static fn ($items) => $items->whereIn('product_id', StockItem::query()->where('category_id', $criteria->productCategoryId)->select('product_id'))))
            ->orderByRaw('CASE WHEN COALESCE(confirmed_delivery_date, requested_delivery_date, due_date) IS NULL THEN 1 ELSE 0 END')
            ->orderByRaw('COALESCE(confirmed_delivery_date, requested_delivery_date, due_date)')
            ->orderBy('date')
            ->orderBy('created_at')
            ->orderBy('id');

        $methods = $this->carrierMethods($tenantId, $criteria->carrierIds);

        if ($methods !== null) {
            $query->whereRaw('LOWER(COALESCE(shipping_method, \'\')) IN ('.implode(',', array_fill(0, max(1, count($methods)), '?')).')', $methods === [] ? ['__none__'] : $methods);
        }

        return $query->get()->filter(function (SalesOrder $order) use ($criteria): bool {
            $open = $this->openLines($order);

            if ($open === 0 || ($criteria->singleLineOnly && $open !== 1)) {
                return false;
            }

            if ($criteria->deliveryPriority !== 'all' && $this->priorityOf($order) !== $criteria->deliveryPriority) {
                return false;
            }

            return ShippingAddressParser::matches($order->shipping_address, $criteria->countryCodes, $criteria->postalCodePrefixes, $criteria->shippingZone);
        })->values();
    }

    /**
     * The shipping methods (lower case) a set of carriers serves: their codes and names; null when no carrier filters.
     *
     * @param  list<string>  $carrierIds
     * @return list<string>|null
     */
    private function carrierMethods(string $tenantId, array $carrierIds): ?array
    {
        if ($carrierIds === []) {
            return null;
        }

        $methods = [];

        foreach (ShippingCarrier::query()->where('tenant_id', $tenantId)->whereIn('id', $carrierIds)->get(['code', 'name']) as $carrier) {
            $methods[] = mb_strtolower((string) $carrier->code);
            $methods[] = mb_strtolower((string) $carrier->name);
        }

        return array_values(array_unique($methods));
    }

    /**
     * Lines of the order that still have something to ship and are stocked.
     */
    private function openLines(SalesOrder $order): int
    {
        return $order->items->filter(static fn ($item): bool => $item->product_id !== null
            && Quantity::isPositive(Quantity::sub(Quantity::sub((string) $item->quantity, (string) $item->quantity_delivered), (string) $item->quantity_cancelled)))->count();
    }

    private function priorityOf(SalesOrder $order): string
    {
        $method = mb_strtolower((string) $order->shipping_method);

        return match (true) {
            preg_match('/express|overnight|next[_ -]?day|priority/', $method) === 1 => 'express',
            preg_match('/economy|eco\b|slow/', $method) === 1 => 'economy',
            default => 'standard',
        };
    }

    private function weightOf(SalesOrder $order): string
    {
        $weights = StockItem::query()->whereIn('product_id', $order->items->pluck('product_id')->filter()->all())->get(['product_id', 'weight_kg', 'net_weight_kg'])->keyBy('product_id');
        $total = '0';

        foreach ($order->items as $item) {
            $unit = $weights->get((string) $item->product_id);
            $open = Quantity::max('0', Quantity::sub((string) $item->quantity, (string) $item->quantity_delivered));
            $unitWeight = $unit === null ? 0 : ($unit->weight_kg ?: $unit->net_weight_kg ?: 0);
            $total = Quantity::add($total, Quantity::mul($open, (string) $unitWeight, 3), 3);
        }

        return $total;
    }

    private function customerName(SalesOrder $order): string
    {
        $contact = $order->contact;

        if ($contact === null) {
            return '';
        }

        return (string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name));
    }

    /**
     * @param  list<string>  $orderIds
     */
    private function assertNotInActiveWave(string $tenantId, array $orderIds): void
    {
        $taken = DB::table('picking_wave_orders as pwo')
            ->join('picking_waves as pw', 'pw.id', '=', 'pwo.picking_wave_id')
            ->join('sales_orders as so', 'so.id', '=', 'pwo.sales_order_id')
            ->where('pwo.tenant_id', $tenantId)
            ->whereNull('pw.deleted_at')
            ->whereIn('pw.status', self::ActiveWaveStatuses)
            ->whereIn('pwo.sales_order_id', $orderIds)
            ->pluck('so.order_number');

        if ($taken->isNotEmpty()) {
            throw ValidationException::withMessages(['sales_order_ids' => [__('wms_picking.errors.orders_in_active_wave', ['orders' => $taken->implode(', ')])]]);
        }
    }

    private function lockedCart(string $tenantId, string $cartId, string $warehouseId): PickingCart
    {
        $cart = PickingCart::query()->where('tenant_id', $tenantId)->whereKey($cartId)->lockForUpdate()->first();

        if ($cart === null || (string) $cart->warehouse_id !== $warehouseId) {
            throw ValidationException::withMessages(['cart_id' => [__('wms_picking.errors.cart_required')]]);
        }

        if ($cart->status !== CartStatus::Available->value) {
            throw ValidationException::withMessages(['cart_id' => [__('wms_picking.errors.cart_not_available', ['code' => $cart->code])]]);
        }

        return $cart;
    }

    /**
     * @param  list<array<string, mixed>>  $orders
     * @return array<string, PickingWaveOrder>
     */
    private function attachOrders(PickingWave $wave, array $orders, ?PickingCart $cart): array
    {
        $slots = $cart !== null ? PickingCartSlot::query()->where('picking_cart_id', $cart->id)->orderBy('slot_number')->lockForUpdate()->get()->values() : null;
        $created = [];

        foreach ($orders as $index => $entry) {
            $slot = $slots?->get($index);
            $waveOrder = PickingWaveOrder::create([
                'tenant_id' => $wave->tenant_id,
                'picking_wave_id' => $wave->id,
                'sales_order_id' => $entry['order_id'],
                'sequence_no' => $entry['sequence'],
                'tote_barcode' => $wave->wave_number.'-T'.str_pad((string) $entry['sequence'], 3, '0', STR_PAD_LEFT),
                'cart_slot_code' => $slot?->slot_code,
                'picking_cart_slot_id' => $slot?->id,
                'status' => 'pending',
            ]);
            $slot?->update(['current_wave_order_id' => $waveOrder->id]);
            $created[$entry['order_id']] = $waveOrder;
        }

        $cart?->update(['status' => CartStatus::InUse->value]);

        return $created;
    }

    /**
     * @param  array<string, mixed>  $plan
     * @param  list<array<string, mixed>>  $orders
     * @param  array<string, PickingWaveOrder>  $waveOrders
     */
    private function persistTasks(PickingWave $wave, array $plan, array $orders, array $waveOrders, string $assignedUserId): void
    {
        foreach ($plan['tasks'] as $taskData) {
            $task = PickingTask::create([
                'tenant_id' => $wave->tenant_id,
                'picking_wave_id' => $wave->id,
                'warehouse_id' => $wave->warehouse_id,
                'zone_id' => $taskData['zone_id'],
                'handoff_sequence' => $taskData['handoff_sequence'],
                'assigned_user_id' => $assignedUserId !== '' ? $assignedUserId : null,
                'status' => PickingTask::Pending,
                'total_lines' => count($taskData['lines']),
                'estimated_walk_distance_meters' => $taskData['distance'],
            ]);

            foreach ($taskData['lines'] as $line) {
                $record = PickingTaskLine::create([
                    'tenant_id' => $wave->tenant_id,
                    'picking_task_id' => $task->id,
                    'picking_wave_id' => $wave->id,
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
                        'tenant_id' => $wave->tenant_id,
                        'picking_task_line_id' => $record->id,
                        'sales_order_id' => $allocation['sales_order_id'],
                        'sales_order_line_id' => $allocation['sales_order_line_id'],
                        'picking_wave_order_id' => $waveOrders[$allocation['sales_order_id']]->id ?? null,
                        'target_cart_slot_id' => $allocation['target_cart_slot_id'],
                        'quantity' => $allocation['quantity'],
                    ]);
                }
            }
        }

        // An order whose stock is all short has no line; it stays in the wave as short picked.
        $withLines = collect($plan['tasks'])->flatMap(static fn (array $task): array => $task['lines'])->flatMap(static fn (array $line): array => $line['sales_order_id'] !== null ? [$line['sales_order_id']] : array_column($line['allocations'], 'sales_order_id'))->unique()->all();

        foreach ($orders as $entry) {
            if (! in_array($entry['order_id'], $withLines, true)) {
                $waveOrders[$entry['order_id']]->update(['status' => 'short_picked']);
            }
        }
    }

    /**
     * The rule with its defaults as criteria and strategy, for a wave planned from a saved preset.
     *
     * @param  array<string, mixed>  $overrides
     * @return array{criteria: WaveCriteria, strategy: PickingStrategy}
     */
    public function fromRule(string $tenantId, string $ruleId, array $overrides = []): array
    {
        $rule = PickingWaveRule::query()->where('tenant_id', $tenantId)->findOrFail($ruleId);

        if (! $rule->is_active) {
            throw new BusinessRuleException(__('wms_picking.errors.rule_inactive'));
        }

        return [
            'criteria' => WaveCriteria::fromRule($rule, $overrides),
            'strategy' => PickingStrategy::from((string) $rule->default_picking_strategy),
        ];
    }
}
