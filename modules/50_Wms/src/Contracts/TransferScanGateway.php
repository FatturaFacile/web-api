<?php

declare(strict_types=1);

namespace Modules\Wms\Contracts;

use App\Exceptions\BusinessRuleException;

/**
 * What the transfer scanning flow needs from the transfer orders and the stock, without knowing which module keeps them. The
 * inventory module answers through InventoryTransferScanGateway. Implementations work on the application database only and call
 * no external system, so the flow may call them inside its own transactions.
 *
 * An order is described by an array: id, transfer_number, status, source_warehouse_id, destination_warehouse_id, transit_bin_id
 * and `lines` - each {id, stock_item_id, sku, lot_id, lot_number, quantity, quantity_shipped, quantity_received,
 * quantity_damaged, outstanding}. Quantities are decimal strings.
 */
interface TransferScanGateway
{
    /**
     * The order a scan names: its transfer number or its id. Null when none matches in the active company.
     *
     * @return array<string, mixed>|null
     */
    public function findOrder(string $reference): ?array;

    /**
     * The order with this id, or null.
     *
     * @return array<string, mixed>|null
     */
    public function order(string $orderId): ?array;

    /**
     * The orders a terminal can work on offline: approved ones (to ship) and in transit ones (to receive).
     *
     * @return list<array<string, mixed>>
     */
    public function openOrders(?string $warehouseId = null, int $limit = 50): array;

    /**
     * Moves the quantity of a stock item between two bins. Idempotent per event: when the event already has its movement, that
     * reference is returned and nothing is posted again.
     *
     * @throws BusinessRuleException when the source bin does not hold the quantity or a bin is frozen by a count
     */
    public function move(string $eventUuid, string $stockItemId, ?string $lotId, ?string $serialId, string $sourceBinId, string $destinationBinId, string $quantity, ?string $userId): string;

    /**
     * Ships an approved order: every line leaves the source warehouse and waits on the transit bin of the destination.
     *
     * @return array<string, mixed> the order after the shipment
     *
     * @throws BusinessRuleException when the order cannot be shipped
     */
    public function ship(string $orderId, ?string $userId): array;

    /**
     * Receives units of an order in transit: good units go to the given bin (or the default bin of the destination), damaged
     * ones stay on the transit bin. With `$final` whatever did not arrive becomes a shortage.
     *
     * @param  list<array{line_id: string, quantity: string, damaged_qty?: string, destination_bin_id?: ?string}>  $receipts
     * @return array<string, mixed> the order after the receipt
     *
     * @throws BusinessRuleException when the order cannot receive or a line is over received
     */
    public function receive(string $orderId, array $receipts, ?string $userId, bool $final): array;
}
