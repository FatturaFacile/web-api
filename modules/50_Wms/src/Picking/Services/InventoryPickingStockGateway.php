<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use App\Models\Product;
use App\Models\SalesOrder;
use App\Services\Sales\DocumentNumberingService;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Exceptions\FiscalPeriodException;
use Modules\Inventory\Contracts\DoubleEntryMovementServiceInterface;
use Modules\Inventory\DTOs\StockTransferDTO;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\InventoryAdjustment;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\StockReservation;
use Modules\Inventory\Models\StockReservationAllocation;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Services\InventoryAdjustmentPoster;
use Modules\Inventory\Services\KitStockExpander;
use Modules\Inventory\Services\PickWaveService;
use Modules\Inventory\Services\SalesOrderReservationService;
use Modules\Inventory\Services\StockAllocationPlanner;
use Modules\Inventory\Services\WarehouseDefaultBinResolver;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Picking\Contracts\PickingStockGateway;
use Modules\Wms\Picking\Support\PickingBinCatalog;

/**
 * The picking stock gateway backed by the inventory module. Holds are the stock reservations of the order lines (with
 * their bin allocations), a pick frees the hold and moves the goods bin to staging as a double-entry transfer, and a
 * pick that comes up short is reconciled by posting an inventory adjustment right away (found-missing stock goes out of
 * the bin, the cost impact reaches the ledger through the adjustment poster).
 */
final readonly class InventoryPickingStockGateway implements PickingStockGateway
{
    public const string OriginType = 'picking_task_line';

    public function __construct(
        private SalesOrderReservationService $reservations,
        private StockAllocationPlanner $planner,
        private DoubleEntryMovementServiceInterface $movements,
        private InventoryAdjustmentPoster $adjustments,
        private DocumentNumberingService $numbering,
        private WarehouseDefaultBinResolver $defaultBins,
        private KitStockExpander $kits,
    ) {}

    public function reserve(string $salesOrderId, string $warehouseId, ?string $userId): array
    {
        $order = SalesOrder::query()->findOrFail($salesOrderId);
        $warehouse = Warehouse::query()->findOrFail($warehouseId);

        try {
            $lines = $this->reservations->reserve($order, $warehouse, $userId);
        } catch (StockRuleViolation $violation) {
            throw new BusinessRuleException($violation->getMessage());
        }

        $shortages = [];

        foreach ($lines as $line) {
            if (Quantity::isPositive($line['short'])) {
                $shortages[] = ['sales_order_item_id' => $line['sales_order_item_id'], 'stock_item_id' => $line['stock_item_id'], 'short' => $line['short']];
            }
        }

        return ['supply' => $this->heldSupply($order, $warehouse), 'shortages' => $shortages];
    }

    public function preview(string $salesOrderId, string $warehouseId, array &$taken): array
    {
        $order = SalesOrder::query()->with('items')->findOrFail($salesOrderId);
        $warehouse = Warehouse::query()->findOrFail($warehouseId);
        $held = $this->heldSupply($order, $warehouse);
        $supply = [];
        $shortages = [];

        foreach ($order->items as $item) {
            $product = $item->product_id !== null ? Product::query()->find($item->product_id) : null;

            if ($product === null) {
                continue;
            }

            $open = Quantity::max('0', Quantity::sub((string) $item->quantity, (string) $item->quantity_delivered));

            // A phantom kit line is counted through its components (the same explosion the reservation applies).
            try {
                $legs = $this->kits->forProduct($product, $open);
            } catch (StockRuleViolation $violation) {
                throw new BusinessRuleException($violation->getMessage());
            }

            foreach ($legs as $leg) {
                $stockItem = $leg['stock_item'];
                $kitProductId = (string) $leg['product']->id !== (string) $product->id ? (string) $product->id : null;
                $need = $leg['quantity'];

                foreach ($held as $row) {
                    if ($row['sales_order_item_id'] === (string) $item->id && $row['stock_item_id'] === (string) $stockItem->id) {
                        $supply[] = $row;
                        $need = Quantity::max('0', Quantity::sub($need, $row['quantity']));
                    }
                }

                foreach ($this->planner->availability($stockItem, $warehouse) as $quant) {
                    if (! Quantity::isPositive($need)) {
                        break;
                    }

                    $key = $stockItem->id.'|'.$quant['warehouse_bin_id'].'|'.($quant['lot_id'] ?? '');
                    $free = Quantity::max('0', Quantity::sub($quant['quantity_available'], $taken[$key] ?? '0'));
                    $take = Quantity::min($free, $need);

                    if (Quantity::isPositive($take)) {
                        $taken[$key] = Quantity::add($taken[$key] ?? '0', $take);
                        $need = Quantity::sub($need, $take);
                        $supply[] = ['sales_order_item_id' => (string) $item->id, 'product_id' => (string) $leg['product']->id, 'kit_product_id' => $kitProductId, 'stock_item_id' => (string) $stockItem->id, 'bin_id' => $quant['warehouse_bin_id'], 'lot_id' => $quant['lot_id'], 'quantity' => $take];
                    }
                }

                if (Quantity::isPositive($need)) {
                    $shortages[] = ['sales_order_item_id' => (string) $item->id, 'stock_item_id' => (string) $stockItem->id, 'short' => $need];
                }
            }
        }

        return ['supply' => $supply, 'shortages' => $shortages];
    }

    public function release(string $salesOrderId): void
    {
        $this->reservations->release(SalesOrder::query()->findOrFail($salesOrderId));
    }

    public function stagingBinId(string $warehouseId, ?string $requestedBinId): string
    {
        $tenantId = (string) Warehouse::query()->findOrFail($warehouseId)->tenant_id;

        if ($requestedBinId !== null) {
            $bin = PickingBinCatalog::forBins($tenantId, [$requestedBinId])[$requestedBinId] ?? null;

            if ($bin === null || (string) $bin->warehouse_id !== $warehouseId || ! in_array($bin->bin_type, PickWaveService::STAGING_BIN_TYPES, true)) {
                throw new BusinessRuleException(__('wms_picking.errors.staging_bin_invalid'));
            }

            return $requestedBinId;
        }

        $found = DB::table('warehouse_bins as b')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
            ->where('b.tenant_id', $tenantId)
            ->whereNull('b.deleted_at')
            ->where('b.is_locked', false)
            ->where('z.warehouse_id', $warehouseId)
            ->whereIn('b.bin_type', PickWaveService::STAGING_BIN_TYPES)
            ->orderBy('b.code')
            ->value('b.id');

        return $found !== null ? (string) $found : (string) $this->defaultBins->resolve($warehouseId)->id;
    }

    public function pick(string $lineId, string $salesOrderItemId, string $stockItemId, string $sourceBinId, string $stagingBinId, ?string $lotId, string $requested, string $picked, ?string $userId): ?string
    {
        $this->freeHold($salesOrderItemId, $stockItemId, $sourceBinId, $lotId, $requested, Quantity::sub($requested, $picked));

        if (! Quantity::isPositive($picked)) {
            return null;
        }

        try {
            $movement = $this->movements->executeTransfer(new StockTransferDTO(
                stockItemId: $stockItemId,
                sourceBinId: $sourceBinId,
                destinationBinId: $stagingBinId,
                quantity: (float) $picked,
                movementType: 'pick',
                lotId: $lotId,
                originDocumentType: self::OriginType,
                originDocumentId: $lineId,
                userId: $userId,
                notes: 'Wave picking',
            ));
        } catch (StockRuleViolation $violation) {
            throw new BusinessRuleException($violation->getMessage());
        }

        return (string) $movement->id;
    }

    public function previewShortfall(string $binId, string $stockItemId, ?string $lotId, string $short): array
    {
        $quant = $this->quant($binId, $stockItemId, $lotId, false);
        $onHand = $quant !== null ? Quantity::of((string) $quant->quantity_on_hand) : '0';
        $reserved = $quant !== null ? Quantity::of((string) $quant->quantity_reserved) : '0';
        $adjustment = Quantity::min($short, Quantity::max('0', Quantity::sub($onHand, $reserved)));

        return ['on_hand' => $onHand, 'reserved' => $reserved, 'adjustment' => $adjustment];
    }

    public function reconcileShortfall(string $warehouseId, string $salesOrderItemId, string $binId, string $stockItemId, ?string $lotId, string $short, string $reason, ?string $userId): array
    {
        $preview = $this->previewShortfall($binId, $stockItemId, $lotId, $short);
        $reference = null;

        if (Quantity::isPositive($preview['adjustment'])) {
            $reference = $this->postAdjustment($warehouseId, $binId, $stockItemId, $lotId, $preview['adjustment'], $reason, (string) $userId);
        }

        $warehouse = Warehouse::query()->findOrFail($warehouseId);
        $stockItem = StockItem::query()->findOrFail($stockItemId);
        $elsewhere = array_reduce(
            array_filter($this->planner->availability($stockItem, $warehouse), static fn (array $quant): bool => $quant['warehouse_bin_id'] !== $binId),
            static fn (string $sum, array $quant): string => Quantity::add($sum, $quant['quantity_available']),
            '0',
        );

        return ['reference' => $reference, 'adjusted' => $preview['adjustment'], 'reallocatable' => Quantity::min($short, $elsewhere)];
    }

    /**
     * The bins, lots and quantities the active reservations of the order lines hold.
     *
     * @return list<array{sales_order_item_id: string, product_id: string, stock_item_id: string, bin_id: string, lot_id: string|null, quantity: string}>
     */
    private function heldSupply(SalesOrder $order, Warehouse $warehouse): array
    {
        $rows = [];
        $items = $order->items()->get()->keyBy('id');

        foreach ($this->reservations->activeReservations($order, $warehouse) as $reservation) {
            $item = $items->get((string) $reservation->reserved_for_id);

            if ($item === null || $item->product_id === null) {
                continue;
            }

            // The reservation of a kit line holds a component: the row names the component product and the kit it came from.
            $stockProductId = StockItem::query()->whereKey($reservation->stock_item_id)->value('product_id');
            $productId = $stockProductId !== null ? (string) $stockProductId : (string) $item->product_id;
            $kitProductId = $productId !== (string) $item->product_id ? (string) $item->product_id : null;

            foreach (StockReservationAllocation::query()->where('stock_reservation_id', $reservation->id)->orderBy('id')->get() as $allocation) {
                $rows[] = [
                    'sales_order_item_id' => (string) $item->id,
                    'product_id' => $productId,
                    'kit_product_id' => $kitProductId,
                    'stock_item_id' => (string) $reservation->stock_item_id,
                    'bin_id' => (string) $allocation->warehouse_bin_id,
                    'lot_id' => $allocation->lot_id !== null ? (string) $allocation->lot_id : null,
                    'quantity' => Quantity::of((string) $allocation->quantity),
                ];
            }
        }

        return $rows;
    }

    /**
     * Takes the units of a pick line off the reservation count of their quant and off the reservation they came from;
     * what was short also leaves the reservation total, so the order line can be reserved again from another bin.
     */
    private function freeHold(string $salesOrderItemId, string $stockItemId, string $binId, ?string $lotId, string $requested, string $short): void
    {
        $quant = $this->quant($binId, $stockItemId, $lotId, true);

        if ($quant === null) {
            throw new BusinessRuleException(__('wms_picking.errors.stock_not_in_bin'));
        }

        $reserved = Quantity::sub((string) $quant->quantity_reserved, $requested);
        $quant->quantity_reserved = Quantity::isNegative($reserved) ? '0.0000' : $reserved;
        $quant->save();

        $left = $requested;

        $allocations = StockReservationAllocation::query()
            ->join('stock_reservations as sr', 'sr.id', '=', 'stock_reservation_allocations.stock_reservation_id')
            ->where('sr.reserved_for_id', $salesOrderItemId)
            ->where('sr.status', 'active')
            ->where('stock_reservation_allocations.warehouse_bin_id', $binId)
            ->where('stock_reservation_allocations.stock_quant_id', $quant->id)
            ->select('stock_reservation_allocations.*')
            ->orderBy('stock_reservation_allocations.id')
            ->lockForUpdate()
            ->get();

        foreach ($allocations as $allocation) {
            if (! Quantity::isPositive($left)) {
                break;
            }

            $take = Quantity::min((string) $allocation->quantity, $left);
            $left = Quantity::sub($left, $take);
            $remaining = Quantity::sub((string) $allocation->quantity, $take);
            $reservationId = (string) $allocation->stock_reservation_id;

            if (Quantity::isPositive($remaining)) {
                $allocation->update(['quantity' => $remaining]);
            } else {
                $allocation->delete();
            }

            $reservation = StockReservation::query()->whereKey($reservationId)->lockForUpdate()->first();

            if ($reservation === null) {
                continue;
            }

            $changes = [];

            if (Quantity::isPositive($short)) {
                $cut = Quantity::min($short, (string) $reservation->quantity_reserved);
                $short = Quantity::sub($short, $cut);
                $changes['quantity_reserved'] = Quantity::sub((string) $reservation->quantity_reserved, $cut);
            }

            if (! StockReservationAllocation::query()->where('stock_reservation_id', $reservationId)->exists()) {
                $changes['status'] = 'picked';
            }

            if ($changes !== []) {
                $reservation->update($changes);
            }
        }
    }

    private function quant(string $binId, string $stockItemId, ?string $lotId, bool $lock): ?StockQuant
    {
        $query = StockQuant::query()->where('warehouse_bin_id', $binId)->where('stock_item_id', $stockItemId);
        $lotId === null ? $query->whereNull('lot_id') : $query->where('lot_id', $lotId);

        return ($lock ? $query->lockForUpdate() : $query)->first();
    }

    /**
     * Books the quantity that was not found as an approved adjustment and returns its number.
     */
    private function postAdjustment(string $warehouseId, string $binId, string $stockItemId, ?string $lotId, string $quantity, string $reason, string $userId): string
    {
        $stockItem = StockItem::query()->findOrFail($stockItemId);
        $unitCost = Quantity::of((string) ($stockItem->current_moving_average_cost ?: $stockItem->standard_cost));
        $line = ['stock_item_id' => $stockItemId, 'warehouse_bin_id' => $binId, 'quantity_delta' => Quantity::sub('0', $quantity), 'unit_cost' => $unitCost, 'lot_id' => $lotId];
        $tenantId = (string) $stockItem->tenant_id;

        $adjustment = InventoryAdjustment::create([
            'warehouse_id' => $warehouseId,
            'adjustment_number' => $this->numbering->next('inventory_adjustment', null, $tenantId)['number'],
            'reason' => $reason === 'damaged' ? 'damage_loss' : 'cycle_count_variance',
            'status' => 'approved',
            'net_valuation_change' => $this->adjustments->netValue([$line]),
            'is_locked' => false,
            'created_by' => $userId,
            'approved_by' => $userId,
            'approved_at' => Carbon::now(),
        ]);

        try {
            $this->adjustments->post($adjustment, [$line], $userId);
        } catch (StockRuleViolation $violation) {
            throw new BusinessRuleException($violation->getMessage());
        } catch (FiscalPeriodException $exception) {
            throw new BusinessRuleException(__('wms_picking.errors.fiscal_period_closed', ['reason' => $exception->getMessage()]), previous: $exception);
        }

        return (string) $adjustment->adjustment_number;
    }
}
