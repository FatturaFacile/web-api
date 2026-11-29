<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Contracts;

use App\Exceptions\BusinessRuleException;

/**
 * What picking needs from stock without knowing which module keeps it: holding stock for the orders of a wave, moving
 * picked goods to the staging bin, and reconciling the book stock of a bin when a pick comes up short. Implementations
 * work on the application database only, so the WMS may call them inside its own transactions.
 */
interface PickingStockGateway
{
    /**
     * Holds the stock of the open lines of a sales order in the warehouse and returns where each unit is taken from.
     *
     * @return array{supply: list<array{sales_order_item_id: string, product_id: string, stock_item_id: string, bin_id: string, lot_id: string|null, quantity: string}>, shortages: list<array{sales_order_item_id: string, stock_item_id: string, short: string}>}
     *
     * @throws BusinessRuleException when the order cannot hold stock
     */
    public function reserve(string $salesOrderId, string $warehouseId, ?string $userId): array;

    /**
     * What reserve() would hold, without holding anything. The taken map carries what earlier previews of the same call
     * already counted, by stock item, bin and lot, so two orders do not count the same units twice.
     *
     * @param  array<string, string>  $taken  key "stockItemId|binId|lotId" => quantity, updated in place
     * @return array{supply: list<array{sales_order_item_id: string, product_id: string, stock_item_id: string, bin_id: string, lot_id: string|null, quantity: string}>, shortages: list<array{sales_order_item_id: string, stock_item_id: string, short: string}>}
     */
    public function preview(string $salesOrderId, string $warehouseId, array &$taken): array;

    /**
     * Gives back the holds of the order that no pick has consumed.
     */
    public function release(string $salesOrderId): void;

    /**
     * The bin where picked goods wait for shipment: the requested one when it is a staging or shipping bin of the
     * warehouse, otherwise the first staging or shipping bin, otherwise the default bin of the warehouse.
     *
     * @throws BusinessRuleException when the requested bin is not a staging or shipping bin of the warehouse
     */
    public function stagingBinId(string $warehouseId, ?string $requestedBinId): string;

    /**
     * Frees the hold of a pick line and moves what was picked to the staging bin; returns the stock movement reference.
     *
     * @throws BusinessRuleException when the bin does not hold the quantity or is frozen
     */
    public function pick(string $lineId, string $salesOrderItemId, string $stockItemId, string $sourceBinId, string $stagingBinId, ?string $lotId, string $requested, string $picked, ?string $userId): ?string;

    /**
     * What the inventory ledger would book for a quantity not found in a bin: units on hand, units held for others and
     * the book-stock correction.
     *
     * @return array{on_hand: string, reserved: string, adjustment: string}
     */
    public function previewShortfall(string $binId, string $stockItemId, ?string $lotId, string $short): array;

    /**
     * Corrects the book stock of a bin by the quantity that was not found and returns the adjustment number, together
     * with the quantity that other bins could still cover for the order line (the re-allocation check).
     *
     * @return array{reference: string|null, adjusted: string, reallocatable: string}
     */
    public function reconcileShortfall(string $warehouseId, string $salesOrderItemId, string $binId, string $stockItemId, ?string $lotId, string $short, string $reason, ?string $userId): array;
}
