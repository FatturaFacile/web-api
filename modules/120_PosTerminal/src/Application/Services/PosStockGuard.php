<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\Product;
use App\Models\Warehouse;
use App\Services\Inventory\StockService;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Services\ProductStockLedger;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosOrder;

/**
 * Real-time stock of the till (Mod 051) and lot/serial allocation (Mod 053). The stock ledger never refuses an issue for missing stock (it
 * books the shortfall), so a sale that was already made at the counter, possibly offline, is never lost: what is detected here are
 * the conflicts to flag for the manager (stock sold beyond the on-hand quantity, a serial number that was not in stock).
 */
final readonly class PosStockGuard
{
    public function __construct(private StockService $stock, private ProductStockLedger $ledger) {}

    /**
     * @param  list<array<string, mixed>>  $lines  priced lines of the order input
     * @return list<array{code: string, product_id: string, message: string}>
     */
    public function conflicts(Warehouse $warehouse, array $lines): array
    {
        $tracked = Product::query()->whereIn('id', array_filter(array_column($lines, 'product_id')))->where('track_inventory', true)->pluck('sku', 'id');
        $wanted = [];

        foreach ($lines as $line) {
            $productId = (string) $line['product_id'];

            if ($tracked->has($productId)) {
                $wanted[$productId] = PosMoney::add($wanted[$productId] ?? '0.0000', (string) $line['quantity'], 4);
            }
        }

        $conflicts = [];

        if ($wanted !== []) {
            $levels = $this->ledger->levels((string) $warehouse->id, array_keys($wanted))->keyBy('product_id');

            foreach ($wanted as $productId => $quantity) {
                $available = PosMoney::norm((string) ($levels[$productId]['available'] ?? 0), 4);

                if (PosMoney::cmp($available, $quantity, 4) < 0) {
                    $conflicts[] = [
                        'code' => 'insufficient_stock',
                        'product_id' => $productId,
                        'message' => __('pos_terminal.errors.insufficient_stock', ['sku' => (string) $tracked[$productId], 'available' => $available, 'needed' => $quantity]),
                    ];
                }
            }
        }

        foreach ($lines as $line) {
            $serial = $this->serial($line['lot_or_serial_id'] ?? null);

            if ($serial instanceof StockSerialNumber && $serial->status !== 'in_stock') {
                $conflicts[] = [
                    'code' => 'serial_unavailable',
                    'product_id' => (string) $line['product_id'],
                    'message' => __('pos_terminal.errors.serial_unavailable', ['serial' => (string) $serial->serial_number]),
                ];
            }
        }

        return $conflicts;
    }

    /**
     * Takes the sold goods out of the terminal warehouse (the lot or the lot of the serial number chosen at the till first, else the usual
     * first-in-first-out choice of the ledger) and marks the serial numbers as delivered to the customer.
     */
    public function issue(PosOrder $order, Warehouse $warehouse, ?string $customerId): void
    {
        $lines = $order->lines;

        foreach ($lines as $line) {
            $serial = $this->serial($line->lot_or_serial_id);
            $lotId = $serial instanceof StockSerialNumber ? ($serial->getAttribute('lot_id') ?? $serial->stock_lot_id) : $line->lot_or_serial_id;
            // Transient: read by the stock service, never stored on the order line.
            $line->setAttribute('preferred_lot_id', $lotId === null ? null : (string) $lotId);
        }

        $this->stock->recordForLines('out', $order, $lines, $warehouse);

        foreach ($lines as $line) {
            $serial = $this->serial($line->lot_or_serial_id);

            if ($serial instanceof StockSerialNumber && $serial->status === 'in_stock') {
                $serial->forceFill(['status' => 'delivered', 'customer_id' => $customerId])->save();
            }
        }
    }

    private function serial(mixed $id): ?StockSerialNumber
    {
        if (! is_string($id) || $id === '') {
            return null;
        }

        return StockSerialNumber::query()->find($id);
    }
}
