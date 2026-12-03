<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Modules\Inventory\Enums\PickingStrategy;
use Modules\Inventory\Enums\ShelfLifeTrackingMode;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Support\Decimal;

/**
 * Decides which quants may serve a request and in which order. A quant is out of reach when its bin is locked, it
 * sits in a quarantine or transit area or in a warehouse that does not ship, its lot is quarantined, expired or
 * shorter than the item's minimum remaining shelf life. The rest follows the strategy of the item, then the
 * warehouse, then FIFO: FIFO and FEFO take the oldest receipts first (FEFO the earliest expiry before that), LIFO the
 * newest.
 *
 * Quants are always locked by id, whatever the strategy: two allocations on the same stock queue on the same rows in
 * the same order and cannot deadlock. The order is then applied to the values read under the lock.
 */
final class StockAllocationPlanner
{
    /** Areas that hold stock which is not available to orders. */
    public const array BLOCKED_ZONE_TYPES = ['quarantine', 'transit', 'scrap_expired'];

    /** Warehouses that hold stock which is not available to orders. */
    public const array NON_SHIPPING_WAREHOUSE_TYPES = ['quarantine', 'transit'];

    public function strategyFor(StockItem $item, Warehouse $warehouse): PickingStrategy
    {
        return ShelfLifeTrackingMode::tryFrom((string) $item->shelf_life_tracking_mode)?->pickingStrategy()
            ?? PickingStrategy::tryFrom((string) $item->picking_strategy)
            ?? PickingStrategy::tryFrom((string) $warehouse->picking_strategy)
            ?? PickingStrategy::Fifo;
    }

    /**
     * The first day a lot must still be good on to be handed out today.
     */
    public function earliestAcceptableExpiry(StockItem $item, ?CarbonImmutable $onDate = null): string
    {
        return ($onDate ?? CarbonImmutable::today())->addDays((int) $item->min_remaining_shelf_life_days)->toDateString();
    }

    /**
     * Locks the quants that may serve the item and returns them in picking order.
     *
     * @return Collection<int, StockQuant>
     */
    public function lockEligibleQuants(StockItem $item, Warehouse $warehouse, ?string $lotId = null, ?string $binId = null, ?string $expiryFloor = null): Collection
    {
        $orderedIds = $this->eligibleQuery($item, $warehouse, $lotId, $binId, $expiryFloor)->pluck('stock_quants.id')->map(static fn ($id): string => (string) $id)->all();

        if ($orderedIds === []) {
            return collect();
        }

        $position = array_flip($orderedIds);

        return StockQuant::query()
            ->whereIn('id', $orderedIds)
            ->orderBy('id')
            ->lockForUpdate()
            ->get()
            ->filter(static fn (StockQuant $quant): bool => Decimal::isPositive(self::available($quant)))
            ->sortBy(static fn (StockQuant $quant): int => $position[(string) $quant->id])
            ->values();
    }

    /**
     * Splits a quantity across quants already in picking order.
     *
     * @param  Collection<int, StockQuant>  $quants
     * @return list<array{quant: StockQuant, quantity: string}>
     *
     * @throws StockRuleViolation when the quants do not cover the quantity
     */
    public function split(Collection $quants, string $quantity, string $warehouseName): array
    {
        ['shares' => $shares, 'short' => $short] = $this->take($quants, $quantity);

        if (Decimal::isPositive($short)) {
            $requested = bcadd($quantity, '0', 4);
            $missing = bcadd($short, '0', 4);

            throw new StockRuleViolation("Insufficient available stock in warehouse [{$warehouseName}]. Requested: {$requested}, short by: {$missing}.");
        }

        return $shares;
    }

    /**
     * Takes what the quants can give towards a quantity, and says how much is missing.
     *
     * @param  Collection<int, StockQuant>  $quants
     * @return array{shares: list<array{quant: StockQuant, quantity: string}>, short: string}
     */
    public function take(Collection $quants, string $quantity): array
    {
        $remaining = Decimal::of($quantity);
        $allocations = [];

        foreach ($quants as $quant) {
            if (! Decimal::isPositive($remaining)) {
                break;
            }

            $available = self::available($quant);
            $share = Decimal::comp($available, $remaining) < 0 ? $available : $remaining;

            if (Decimal::isPositive($share)) {
                $allocations[] = ['quant' => $quant, 'quantity' => $share];
                $remaining = Decimal::sub($remaining, $share);
            }
        }

        return ['shares' => $allocations, 'short' => $remaining];
    }

    /**
     * The quants that can serve the item, in picking order, without locking them.
     *
     * @return list<array{quant_id: string, warehouse_bin_id: string, lot_id: ?string, lot_number: ?string, expiration_date: ?string, quantity_available: string}>
     */
    public function availability(StockItem $item, Warehouse $warehouse, ?string $expiryFloor = null): array
    {
        return $this->eligibleQuery($item, $warehouse, null, null, $expiryFloor)
            ->addSelect(['l.lot_number as eligible_lot_number', 'l.expiration_date as eligible_expiration_date'])
            ->get()
            ->map(static fn (StockQuant $quant): array => [
                'quant_id' => (string) $quant->id,
                'warehouse_bin_id' => (string) $quant->warehouse_bin_id,
                'lot_id' => $quant->lot_id,
                'lot_number' => $quant->getAttribute('eligible_lot_number'),
                'expiration_date' => $quant->getAttribute('eligible_expiration_date'),
                'quantity_available' => bcadd(self::available($quant), '0', 4),
            ])
            ->all();
    }

    /**
     * What a quant can still give: on hand less reserved, as a decimal string.
     */
    public static function available(StockQuant $quant): string
    {
        return Decimal::sub((string) $quant->quantity_on_hand, (string) $quant->quantity_reserved);
    }

    /**
     * @return Builder<StockQuant>
     */
    private function eligibleQuery(StockItem $item, Warehouse $warehouse, ?string $lotId = null, ?string $binId = null, ?string $expiryFloor = null): Builder
    {
        $floor = $this->earliestAcceptableExpiry($item);
        if ($expiryFloor !== null && $expiryFloor > $floor) {
            $floor = $expiryFloor;
        }
        $byBestBefore = (string) $item->expiry_basis === 'best_before_date';

        $query = StockQuant::query()
            ->select('stock_quants.*')
            ->join('warehouse_bins as b', 'b.id', '=', 'stock_quants.warehouse_bin_id')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
            ->leftJoin('stock_lots as l', 'l.id', '=', 'stock_quants.lot_id')
            ->where('z.warehouse_id', $warehouse->id)
            ->where('stock_quants.stock_item_id', $item->id)
            ->where('b.is_locked', false)
            ->whereNotIn('z.zone_type', self::BLOCKED_ZONE_TYPES)
            ->whereColumn('stock_quants.quantity_on_hand', '>', 'stock_quants.quantity_reserved')
            ->where(function (Builder|\Illuminate\Database\Query\Builder $lot) use ($floor, $byBestBefore): void {
                $lot->whereNull('stock_quants.lot_id')->orWhere(function ($usable) use ($floor, $byBestBefore): void {
                    $usable->where('l.is_quarantined', false)
                        ->where(function ($status): void {
                            $status->whereNull('l.compliance_status')
                                ->orWhere('l.compliance_status', 'released');
                        })
                        ->where(function ($expiry) use ($floor, $byBestBefore): void {
                            if ($byBestBefore) {
                                $expiry->whereRaw('(COALESCE(l.best_before_date, l.expiration_date) IS NULL OR COALESCE(l.best_before_date, l.expiration_date) >= ?)', [$floor]);

                                return;
                            }

                            $expiry->whereNull('l.expiration_date')->orWhereDate('l.expiration_date', '>=', $floor);
                        });
                });
            });

        if (in_array($warehouse->warehouse_type, self::NON_SHIPPING_WAREHOUSE_TYPES, true)) {
            $query->whereRaw('1 = 0');
        }

        if ($lotId !== null) {
            $query->where('stock_quants.lot_id', $lotId);
        }

        if ($binId !== null) {
            $query->where('stock_quants.warehouse_bin_id', $binId);
        }

        $strategy = $this->strategyFor($item, $warehouse);

        if ($strategy === PickingStrategy::Fefo) {
            $query->orderByRaw('l.expiration_date IS NULL')->orderBy('l.expiration_date');
        }

        $direction = $strategy === PickingStrategy::Lifo ? 'DESC' : 'ASC';

        return $query
            ->orderByRaw("COALESCE(l.received_at, CAST(l.created_at AS date), CAST(stock_quants.created_at AS date)) {$direction}")
            ->orderBy('stock_quants.id', $direction === 'DESC' ? 'desc' : 'asc');
    }
}
