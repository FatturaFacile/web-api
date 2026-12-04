<?php

declare(strict_types=1);

namespace Modules\Wms\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Str;
use Modules\Inventory\Contracts\DoubleEntryMovementServiceInterface;
use Modules\Inventory\DTOs\StockTransferDTO;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\StockMovement;
use Modules\Inventory\Models\TransferOrder;
use Modules\Inventory\Models\TransferOrderLine;
use Modules\Inventory\Services\TransferOrderService;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Contracts\TransferScanGateway;

/**
 * The transfer scanning gateway backed by the inventory module: orders are read from the transfer order aggregate, shipping and
 * receiving go through TransferOrderService (one transaction, lot and bin aware), and a plain bin to bin move is a double-entry
 * transfer tagged with the scan event as origin document, which is also what makes it idempotent.
 */
final readonly class InventoryTransferScanGateway implements TransferScanGateway
{
    public const string OriginType = 'wms_scan_transfer';

    /** Statuses a terminal works on: approved orders are shipped, the others received. */
    private const array OPEN_STATUSES = ['approved', 'in_transit', 'partially_received'];

    public function __construct(
        private TransferOrderService $transfers,
        private DoubleEntryMovementServiceInterface $movements,
    ) {}

    public function findOrder(string $reference): ?array
    {
        $reference = trim($reference);

        if ($reference === '') {
            return null;
        }

        $order = TransferOrder::query()
            ->with('lines.item', 'lines.lot')
            ->where(static function ($query) use ($reference): void {
                $query->where('transfer_number', $reference);

                if (Str::isUuid($reference)) {
                    $query->orWhere('id', $reference);
                }
            })
            ->first();

        return $order !== null ? $this->describe($order) : null;
    }

    public function order(string $orderId): ?array
    {
        if (! Str::isUuid($orderId)) {
            return null;
        }

        $order = TransferOrder::query()->with('lines.item', 'lines.lot')->find($orderId);

        return $order !== null ? $this->describe($order) : null;
    }

    public function openOrders(?string $warehouseId = null, int $limit = 50): array
    {
        return TransferOrder::query()
            ->with('lines.item', 'lines.lot')
            ->whereIn('status', self::OPEN_STATUSES)
            ->when($warehouseId !== null, static fn ($query) => $query->where(static fn ($inner) => $inner->where('source_warehouse_id', $warehouseId)->orWhere('destination_warehouse_id', $warehouseId)))
            ->orderBy('transfer_number')
            ->limit(max(1, $limit))
            ->get()
            ->map(fn (TransferOrder $order): array => $this->describe($order))
            ->values()
            ->all();
    }

    public function move(string $eventUuid, string $stockItemId, ?string $lotId, ?string $serialId, string $sourceBinId, string $destinationBinId, string $quantity, ?string $userId): string
    {
        $existing = StockMovement::query()
            ->where('origin_document_type', self::OriginType)
            ->where('origin_document_id', $eventUuid)
            ->value('id');

        if ($existing !== null) {
            return (string) $existing;
        }

        try {
            $movement = $this->movements->executeTransfer(new StockTransferDTO(
                stockItemId: $stockItemId,
                sourceBinId: $sourceBinId,
                destinationBinId: $destinationBinId,
                quantity: (float) $quantity,
                movementType: 'INTERNAL_TRANSFER',
                lotId: $lotId,
                serialNumberId: $serialId,
                originDocumentType: self::OriginType,
                originDocumentId: $eventUuid,
                userId: $userId,
                notes: 'Scanned transfer',
            ));
        } catch (StockRuleViolation $violation) {
            throw new BusinessRuleException($violation->getMessage());
        }

        return (string) $movement->id;
    }

    public function ship(string $orderId, ?string $userId): array
    {
        try {
            $order = $this->transfers->ship(TransferOrder::query()->findOrFail($orderId), $userId);
        } catch (StockRuleViolation $violation) {
            throw new BusinessRuleException($violation->getMessage());
        }

        return $this->describe($order->loadMissing('lines.item', 'lines.lot'));
    }

    public function receive(string $orderId, array $receipts, ?string $userId, bool $final): array
    {
        try {
            $order = $this->transfers->receive(TransferOrder::query()->findOrFail($orderId), $receipts, $userId, $final);
        } catch (StockRuleViolation $violation) {
            throw new BusinessRuleException($violation->getMessage());
        }

        return $this->describe($order->loadMissing('lines.item', 'lines.lot'));
    }

    /**
     * @return array<string, mixed>
     */
    private function describe(TransferOrder $order): array
    {
        return [
            'id' => (string) $order->id,
            'transfer_number' => (string) $order->transfer_number,
            'status' => (string) $order->status,
            'source_warehouse_id' => (string) $order->source_warehouse_id,
            'destination_warehouse_id' => (string) $order->destination_warehouse_id,
            'transit_bin_id' => $order->transit_bin_id !== null ? (string) $order->transit_bin_id : null,
            'lines' => $order->lines->map(fn (TransferOrderLine $line): array => [
                'id' => (string) $line->id,
                'stock_item_id' => (string) $line->stock_item_id,
                'sku' => $line->item?->sku,
                'lot_id' => $line->lot_id !== null ? (string) $line->lot_id : null,
                'lot_number' => $line->lot?->lot_number,
                'quantity' => Quantity::of((string) $line->quantity),
                'quantity_shipped' => Quantity::of((string) $line->quantity_shipped),
                'quantity_received' => Quantity::of((string) $line->quantity_received),
                'quantity_damaged' => Quantity::of((string) $line->quantity_damaged),
                'outstanding' => $this->transfers->outstanding($line),
            ])->values()->all(),
        ];
    }
}
