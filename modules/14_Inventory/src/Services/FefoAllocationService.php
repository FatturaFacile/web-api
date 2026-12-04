<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Models\Product;
use App\Models\SalesOrder;
use App\Services\Sales\DocumentNumberingService;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\StockPickList;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Support\Decimal;

/**
 * Plans, and on request executes, the FEFO / FIFO allocation of a sales order, of an existing pick list or of a list of
 * items. Simulating only reports the plan. Executing holds the stock and writes the pick list: for a sales order the
 * reservations it held are released first, so the customer's shelf-life rule is applied to the whole quantity.
 */
final class FefoAllocationService
{
    public function __construct(
        private readonly FefoFifoAllocationEngine $engine,
        private readonly KitStockExpander $kits,
        private readonly SalesOrderReservationService $orderReservations,
        private readonly PickRouteOptimizer $route,
        private readonly DocumentNumberingService $numbering,
    ) {}

    /**
     * @param  array{warehouse_id: string, mode?: string, sales_order_id?: ?string, pick_list_id?: ?string, items?: list<array{stock_item_id: string, quantity: float|int|string}>, customer_id?: ?string, sales_channel?: ?string, reference_date?: ?string, assigned_picker_user_id?: ?string}  $input
     * @return array<string, mixed>
     */
    public function allocate(array $input): array
    {
        $execute = ($input['mode'] ?? 'simulate') === 'execute';

        return DB::transaction(function () use ($input, $execute): array {
            $warehouse = Warehouse::query()->findOrFail($input['warehouse_id']);
            $reference = isset($input['reference_date']) ? CarbonImmutable::parse($input['reference_date']) : CarbonImmutable::today();
            $channel = $input['sales_channel'] ?? null;
            $customerId = $input['customer_id'] ?? null;
            $order = null;
            $pickList = null;

            if (! empty($input['sales_order_id'])) {
                $order = SalesOrder::query()->with('items')->findOrFail($input['sales_order_id']);
                $customerId ??= (string) $order->contact_id;
                $requests = $this->orderRequests($order);

                if ($execute) {
                    $this->orderReservations->release($order);
                }
            } elseif (! empty($input['pick_list_id'])) {
                $pickList = StockPickList::query()->with('lines')->findOrFail($input['pick_list_id']);

                if (in_array($pickList->status, ['completed', 'cancelled', 'shipped'], true)) {
                    throw new StockRuleViolation("A pick list in status [{$pickList->status}] cannot be allocated again.");
                }

                if ($pickList->origin_document_type === 'sales_order' && $pickList->origin_document_id !== null) {
                    $customerId ??= SalesOrder::query()->whereKey($pickList->origin_document_id)->value('contact_id');
                }

                $requests = $this->listRequests($pickList);

                if ($execute) {
                    $this->freePending($pickList);
                }
            } else {
                $requests = [];

                foreach ($input['items'] ?? [] as $row) {
                    foreach ($this->kits->forStockItem(StockItem::query()->findOrFail($row['stock_item_id']), Decimal::of($row['quantity'])) as $leg) {
                        $requests[] = ['stock_item_id' => (string) $leg['stock_item']->id, 'quantity' => Decimal::of($leg['quantity'])];
                    }
                }
            }

            $results = [];
            $stops = [];
            $warnings = [];

            foreach ($requests as $request) {
                $item = StockItem::query()->findOrFail($request['stock_item_id']);
                $plan = $this->engine->plan($item, $warehouse, $request['quantity'], $customerId === null ? null : (string) $customerId, $channel, $reference);

                $results[] = ['stock_item_id' => (string) $item->id, 'sku' => $item->sku, 'name' => $item->name] + $plan;

                if ($plan['shortfall'] !== null) {
                    $warnings[] = [
                        'stock_item_id' => (string) $item->id,
                        'code' => $plan['shortfall']['blocked_by_shelf_life'] ? 'stock_fails_shelf_life' : 'insufficient_stock',
                        'short' => $plan['shortfall']['short'],
                    ];
                }

                foreach ($plan['lines'] as $line) {
                    $stops[] = ['item' => $item, 'line' => $line];
                }
            }

            $response = [
                'mode' => $execute ? 'execute' : 'simulate',
                'warehouse_id' => (string) $warehouse->id,
                'sales_order_id' => $order === null ? null : (string) $order->id,
                'customer_id' => $customerId === null ? null : (string) $customerId,
                'items' => $results,
                'warnings' => $warnings,
                'pick_list_id' => $pickList === null ? null : (string) $pickList->id,
            ];

            if ($execute) {
                if ($stops === []) {
                    throw new StockRuleViolation("Nothing can be picked from warehouse [{$warehouse->name}].");
                }

                $list = $pickList ?? $this->createList($warehouse, $input, $order, $warnings);
                $this->writeLines($list, $warehouse, $stops);
                $response['pick_list_id'] = (string) $list->id;
            }

            return $response;
        });
    }

    /**
     * @return list<array{stock_item_id: string, quantity: string}>
     */
    private function orderRequests(SalesOrder $order): array
    {
        $requests = [];

        foreach ($order->items as $orderItem) {
            $product = $orderItem->product_id === null ? null : Product::query()->find($orderItem->product_id);

            if ($product === null) {
                continue;
            }

            $open = Decimal::max('0', Decimal::sub((string) $orderItem->quantity, (string) $orderItem->quantity_delivered));

            if (! Decimal::isPositive($open)) {
                continue;
            }

            // A phantom kit line is allocated through its components.
            foreach ($this->kits->forProduct($product, $open) as $leg) {
                $requests[] = ['stock_item_id' => (string) $leg['stock_item']->id, 'quantity' => Decimal::of($leg['quantity'])];
            }
        }

        return $requests;
    }

    /**
     * @return list<array{stock_item_id: string, quantity: string}>
     */
    private function listRequests(StockPickList $list): array
    {
        $totals = [];

        foreach ($list->lines as $line) {
            if ($line->status === 'pending') {
                $totals[$line->stock_item_id] = Decimal::add($totals[$line->stock_item_id] ?? '0', (string) $line->quantity_to_pick);
            }
        }

        $requests = [];
        foreach ($totals as $itemId => $quantity) {
            $requests[] = ['stock_item_id' => (string) $itemId, 'quantity' => $quantity];
        }

        return $requests;
    }

    /**
     * Gives back the holds of the pending stops of a list and cancels them, before the list is planned again.
     */
    private function freePending(StockPickList $list): void
    {
        foreach (StockPickLine::query()->where('stock_pick_list_id', $list->id)->where('status', 'pending')->orderBy('id')->lockForUpdate()->get() as $line) {
            $quant = StockQuant::query()
                ->where('warehouse_bin_id', $line->warehouse_bin_id)
                ->where('stock_item_id', $line->stock_item_id)
                ->where('lot_id', $line->lot_id)
                ->lockForUpdate()
                ->first();

            if ($quant !== null && $line->stock_reservation_id === null) {
                $left = bcsub((string) $quant->quantity_reserved, (string) $line->quantity_to_pick, 4);
                $quant->quantity_reserved = bccomp($left, '0', 4) < 0 ? '0.0000' : $left;
                $quant->save();
            }

            $line->update(['status' => 'cancelled']);
        }
    }

    /**
     * @param  array<string, mixed>  $input
     * @param  list<array<string, mixed>>  $warnings
     */
    private function createList(Warehouse $warehouse, array $input, ?SalesOrder $order, array $warnings): StockPickList
    {
        $pickerId = $input['assigned_picker_user_id'] ?? null;

        return StockPickList::create([
            'tenant_id' => $warehouse->tenant_id,
            'company_id' => $warehouse->company_id,
            'warehouse_id' => $warehouse->id,
            'pick_list_number' => $this->numbering->next('pick_list', null, (string) $warehouse->tenant_id)['number'],
            'assigned_picker_user_id' => $pickerId,
            'status' => $pickerId === null ? 'draft' : 'assigned',
            'origin_document_type' => $order === null ? null : 'sales_order',
            'origin_document_id' => $order?->id,
            'shortages' => $warnings === [] ? null : $warnings,
        ]);
    }

    /**
     * Holds the planned quants and writes the stops in walking order.
     *
     * @param  list<array{item: StockItem, line: array<string, mixed>}>  $stops
     */
    private function writeLines(StockPickList $list, Warehouse $warehouse, array $stops): void
    {
        $quants = StockQuant::query()
            ->whereIn('id', array_unique(array_map(static fn (array $stop): string => (string) $stop['line']['quant_id'], $stops)))
            ->orderBy('id')
            ->lockForUpdate()
            ->get()
            ->keyBy('id');

        $rows = [];

        foreach ($stops as $stop) {
            $quant = $quants->get($stop['line']['quant_id']);
            $quantity = (string) $stop['line']['quantity'];

            if ($quant === null || Decimal::comp(StockAllocationPlanner::available($quant), $quantity) < 0) {
                throw new StockRuleViolation('The stock of the plan changed while allocating: run the allocation again.');
            }

            $quant->quantity_reserved = bcadd((string) $quant->quantity_reserved, $quantity, 4);
            $quant->save();

            $rows[] = [
                'stock_item_id' => (string) $stop['item']->id,
                'warehouse_bin_id' => (string) $quant->warehouse_bin_id,
                'lot_id' => $quant->lot_id,
                'quantity_to_pick' => bcadd($quantity, '0', 4),
                'stock_reservation_id' => null,
            ];
        }

        $bins = WarehouseBin::query()->with('rack.aisle.zone')->whereIn('id', array_column($rows, 'warehouse_bin_id'))->get()->keyBy('id');

        $existing = (int) StockPickLine::query()->where('stock_pick_list_id', $list->id)->max('sequence_number');

        foreach ($this->route->sequence($rows, $bins) as $sequence => $row) {
            StockPickLine::create($row + [
                'tenant_id' => $warehouse->tenant_id,
                'stock_pick_list_id' => $list->id,
                'quantity_picked' => 0,
                'status' => 'pending',
                'sequence_number' => $existing + $sequence + 1,
            ]);
        }
    }
}
