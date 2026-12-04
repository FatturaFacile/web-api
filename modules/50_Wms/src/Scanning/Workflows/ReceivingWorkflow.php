<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Workflows;

use App\Enums\PurchaseOrderStatus;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\PurchaseOrderLineStockItemResolver;
use Modules\Inventory\Services\WarehouseTerminalService;
use Modules\Inventory\Support\Quantity;
use Modules\Procurement\Contracts\ProcurementServiceInterface;
use Modules\Procurement\DTOs\ProcessGoodsReceiptDTO;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Wms\Enterprise\Services\LoadUnitService;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Services\ScanDecoder;
use Modules\Wms\Scanning\Services\ScanResolver;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;

/**
 * Receiving: scan the purchase order (or ASN number), the dock or staging bin, then each item. Every item scan is checked
 * against the order lines (wrong item, over receipt) and against expiry, lot and serial rules; posting books a goods receipt
 * on the order (or, without an order, a plain stock receipt) and can wrap the goods in a load unit with its SSCC label.
 */
final class ReceivingWorkflow extends AbstractWorkflow
{
    public function __construct(
        ScanDecoder $decoder,
        ScanResolver $resolver,
        private readonly PurchaseOrderLineStockItemResolver $lineItems,
        private readonly ProcurementServiceInterface $procurement,
        private readonly WarehouseTerminalService $terminal,
        private readonly LoadUnitService $loadUnits,
    ) {
        parent::__construct($decoder, $resolver);
    }

    public function verify(array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        return $this->verified(function () use ($payload, $scan, $resolution): ScanOutcome {
            return match ((string) ($payload['step'] ?? 'item')) {
                'document' => $this->verifyDocument($scan),
                'location' => $this->verifyLocation($scan),
                default => $this->verifyItem($payload, $scan, $resolution),
            };
        });
    }

    public function commit(array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        [$scan, $resolution] = $this->read((string) ($payload['scan'] ?? ''));
        $bin = $this->bin((string) ($payload['bin_code'] ?? ''));
        $checked = $this->itemChecks($payload, $scan, $resolution, $bin);
        /** @var StockItem $item */
        $item = StockItem::query()->findOrFail($resolution['item']['id']);
        $quantity = $checked['quantity'];

        $result = DB::transaction(function () use ($payload, $userId, $deviceUid, $scan, $item, $bin, $checked, $quantity): array {
            $result = $checked['line'] !== null
                ? $this->receiveAgainstOrder($payload, $userId, $item, $bin, $checked, $quantity)
                : $this->receiveWithoutOrder($payload, $userId, $deviceUid, $scan, $bin, $checked, $quantity);

            if (! empty($payload['create_load_unit'])) {
                $result['load_unit'] = $this->wrap($bin, $item, $result['lot_id'] ?? null, $quantity, (string) ($payload['container_type'] ?? 'euro_pallet'));
            }

            return $result;
        });

        return $this->passed('received', $checked['warnings'], 'item', ['quantity' => $quantity, 'sku' => (string) $item->sku], $result);
    }

    private function verifyDocument(DecodedScan $scan): ScanOutcome
    {
        $order = $this->order($scan->normalized);

        return new ScanOutcome(ScanFeedback::success('document_ok', 'location', ['number' => (string) $order->order_number]), ['order' => $this->orderPayload($order)]);
    }

    private function verifyLocation(DecodedScan $scan): ScanOutcome
    {
        $bin = $this->bin($scan->attribute('location') ?? $scan->normalized);

        return new ScanOutcome(ScanFeedback::success('location_ok', 'item', ['code' => (string) $bin->code]), ['bin' => ['id' => (string) $bin->id, 'code' => $bin->code, 'zone_type' => $bin->rack?->aisle?->zone?->zone_type]]);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     */
    private function verifyItem(array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        $checked = $this->itemChecks($payload, $scan, $resolution, null);

        return $this->passed('item_ok', $checked['warnings'], 'item', ['sku' => (string) $resolution['item']['sku'], 'quantity' => $checked['quantity']], [
            'item' => $resolution['item'],
            'lot_number' => $checked['lot_number'],
            'expiration_date' => $checked['expiration_date'],
            'serial_number' => $checked['serial_number'],
            'quantity' => $checked['quantity'],
            'line' => $checked['line'],
            'expiry' => $resolution['expiry'],
        ]);
    }

    /**
     * Every rule an item scan must pass before it is posted.
     *
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     * @return array{warnings: list<string>, quantity: string, lot_number: ?string, expiration_date: ?string, serial_number: ?string, line: ?array<string, mixed>}
     *
     * @throws ScanRuleViolation
     */
    private function itemChecks(array $payload, DecodedScan $scan, array $resolution, ?WarehouseBin $bin): array
    {
        $warnings = $this->assertItemUsable($resolution);
        $item = $resolution['item'];
        $quantity = $this->quantity($payload, $scan);

        if (! Quantity::isPositive($quantity)) {
            throw ScanRuleViolation::because('quantity_invalid');
        }

        $lotNumber = $payload['lot_number'] ?? $resolution['lot']['lot_number'] ?? null;
        $serial = $payload['serial_number'] ?? $scan->attribute('serial');

        if ($item['tracking_type'] === 'lot' && ($lotNumber === null || $lotNumber === '')) {
            throw ScanRuleViolation::because('lot_required', ['sku' => (string) $item['sku']]);
        }

        if ($item['tracking_type'] === 'serial') {
            if ($serial === null || $serial === '') {
                throw ScanRuleViolation::because('serial_required', ['sku' => (string) $item['sku']]);
            }

            if (Quantity::compare($quantity, '1') !== 0) {
                throw ScanRuleViolation::because('serial_quantity', ['sku' => (string) $item['sku']]);
            }

            if ($resolution['serial'] !== null) {
                throw ScanRuleViolation::because('serial_duplicate', ['serial' => (string) $serial]);
            }
        }

        if ($bin !== null && isset($payload['warehouse_id']) && (string) ($bin->rack?->aisle?->zone?->warehouse_id) !== (string) $payload['warehouse_id']) {
            throw ScanRuleViolation::because('wrong_warehouse');
        }

        $line = null;

        if (! empty($payload['purchase_order_id'])) {
            $line = $this->orderLine((string) $payload['purchase_order_id'], (string) $item['id'], $quantity, ! empty($payload['allow_over_receipt']));
        }

        return [
            'warnings' => $warnings,
            'quantity' => Quantity::of($quantity),
            'lot_number' => $lotNumber !== null ? (string) $lotNumber : null,
            'expiration_date' => $payload['expiration_date'] ?? $scan->expiry() ?? $resolution['lot']['expiration_date'] ?? null,
            'serial_number' => $serial !== null ? (string) $serial : null,
            'line' => $line,
        ];
    }

    /**
     * The open line of the order for the item: wrong item when the order has none, over receipt when the quantity exceeds
     * what is still to come.
     *
     * @return array<string, mixed>
     *
     * @throws ScanRuleViolation
     */
    private function orderLine(string $orderId, string $itemId, string $quantity, bool $allowOver): array
    {
        $order = PurchaseOrder::query()->findOrFail($orderId);
        $lines = array_values(array_filter($this->lines($order), static fn (array $row): bool => $row['stock_item_id'] === $itemId));

        if ($lines === []) {
            throw ScanRuleViolation::because('wrong_item', ['number' => (string) $order->order_number]);
        }

        $open = array_values(array_filter($lines, static fn (array $row): bool => Quantity::isPositive($row['remaining'])));
        $line = $open[0] ?? $lines[0];

        if (! $allowOver && Quantity::compare($quantity, $line['remaining']) > 0) {
            throw ScanRuleViolation::because('over_receipt', ['remaining' => $line['remaining'], 'quantity' => $quantity], ['line' => $line]);
        }

        return $line + ['remaining_after' => Quantity::of(Quantity::max('0', Quantity::sub($line['remaining'], $quantity)))];
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array{warnings: list<string>, quantity: string, lot_number: ?string, expiration_date: ?string, serial_number: ?string, line: ?array<string, mixed>}  $checked
     * @return array<string, mixed>
     */
    private function receiveAgainstOrder(array $payload, string $userId, StockItem $item, WarehouseBin $bin, array $checked, string $quantity): array
    {
        $line = $checked['line'];
        $receipt = $this->procurement->processGoodsReceipt(new ProcessGoodsReceiptDTO(
            purchaseOrderId: (string) $payload['purchase_order_id'],
            supplierDeliveryNoteRef: (string) ($payload['delivery_note_ref'] ?? 'SCAN-'.now()->format('Ymd')),
            receivedDate: now()->toDateString(),
            receivedByUserId: $userId,
            lines: [[
                'purchase_order_line_id' => (string) $line['line_id'],
                'quantity_received' => $quantity,
                'lot_number' => $checked['lot_number'],
                'serial_number' => $checked['serial_number'],
                'serial_numbers' => $checked['serial_number'] !== null ? [$checked['serial_number']] : [],
                'warehouse_bin_id' => (string) $bin->id,
            ]],
            warehouseId: $bin->rack?->aisle?->zone?->warehouse_id,
            tenantId: $this->tenantId(),
        ));

        $lot = $checked['lot_number'] !== null ? StockLot::query()->where('stock_item_id', $item->id)->where('lot_number', $checked['lot_number'])->first() : null;

        if ($lot !== null && $lot->expiration_date === null && $checked['expiration_date'] !== null) {
            $lot->update(['expiration_date' => $checked['expiration_date']]);
        }

        return ['purchase_receipt_id' => (string) $receipt->id, 'purchase_order_id' => (string) $payload['purchase_order_id'], 'stock_item_id' => (string) $item->id, 'lot_id' => $lot?->id, 'warehouse_bin_id' => (string) $bin->id, 'quantity' => $quantity];
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array{warnings: list<string>, quantity: string, lot_number: ?string, expiration_date: ?string, serial_number: ?string, line: ?array<string, mixed>}  $checked
     * @return array<string, mixed>
     */
    private function receiveWithoutOrder(array $payload, string $userId, string $deviceUid, DecodedScan $scan, WarehouseBin $bin, array $checked, string $quantity): array
    {
        $result = $this->terminal->receive($this->tenantId(), $userId, array_filter([
            'device_id' => $deviceUid,
            'client_scan_id' => (string) ($payload['client_event_uuid'] ?? Str::uuid()),
            'item_code' => $scan->raw,
            'bin_code' => (string) $bin->barcode,
            'quantity' => $quantity,
            'lot_number' => $checked['lot_number'],
            'expiration_date' => $checked['expiration_date'],
            'serial_number' => $checked['serial_number'],
        ], static fn (mixed $value): bool => $value !== null));

        return ['movement_id' => $result['movement_id'] ?? null, 'stock_item_id' => $result['stock_item_id'] ?? null, 'lot_id' => $result['lot_id'] ?? null, 'warehouse_bin_id' => (string) $bin->id, 'quantity' => $quantity];
    }

    /**
     * Puts the received goods in a new load unit and returns its identifiers for the label.
     *
     * @return array<string, mixed>
     */
    private function wrap(WarehouseBin $bin, StockItem $item, ?string $lotId, string $quantity, string $containerType): array
    {
        $unit = $this->loadUnits->create($this->tenantId(), [
            'warehouse_id' => (string) $bin->rack?->aisle?->zone?->warehouse_id,
            'bin_id' => (string) $bin->id,
            'container_type' => $containerType,
        ]);
        $unit = $this->loadUnits->pack($unit, (string) $item->id, $lotId, $quantity);

        return ['id' => (string) $unit->id, 'lpn' => $unit->lpn, 'sscc' => $unit->sscc];
    }

    /**
     * @throws ScanRuleViolation
     */
    private function order(string $code): PurchaseOrder
    {
        $code = trim($code);
        $order = $code === '' ? null : PurchaseOrder::query()
            ->where(static function ($query) use ($code): void {
                $query->where('order_number', $code)->orWhere('po_number', $code);

                if (Str::isUuid($code)) {
                    $query->orWhere('id', $code);
                }
            })
            ->first();

        if ($order === null) {
            throw ScanRuleViolation::because('document_not_found', ['code' => $code]);
        }

        if (! in_array((string) $order->status, PurchaseOrderStatus::receivableValues(), true)) {
            throw ScanRuleViolation::because('document_not_receivable', ['number' => (string) $order->order_number, 'status' => (string) $order->status]);
        }

        return $order;
    }

    /**
     * @return array<string, mixed>
     */
    private function orderPayload(PurchaseOrder $order): array
    {
        return [
            'id' => (string) $order->id,
            'number' => $order->order_number,
            'supplier_id' => $order->supplier_id,
            'status' => $order->status,
            'lines' => $this->lines($order),
        ];
    }

    /**
     * The lines of the order that map to a stock item, with what is ordered, received and still to come.
     *
     * @return list<array{line_id: string, line_number: int, stock_item_id: string, sku: string, ordered: string, received: string, remaining: string}>
     */
    private function lines(PurchaseOrder $order): array
    {
        $rows = [];

        foreach (PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->orderBy('line_number')->get() as $line) {
            $item = $this->lineItems->resolve((string) $line->id, (string) $order->tenant_id);

            if ($item === null) {
                continue;
            }

            $ordered = Quantity::sub((string) $line->quantity_ordered, (string) $line->quantity_cancelled);
            $rows[] = [
                'line_id' => (string) $line->id,
                'line_number' => (int) $line->line_number,
                'stock_item_id' => (string) $item->id,
                'sku' => (string) $item->sku,
                'ordered' => Quantity::of($ordered),
                'received' => Quantity::of((string) $line->quantity_received),
                'remaining' => Quantity::of(Quantity::max('0', Quantity::sub($ordered, (string) $line->quantity_received))),
            ];
        }

        return $rows;
    }
}
