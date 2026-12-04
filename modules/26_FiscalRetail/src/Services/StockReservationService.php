<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Services;

use App\Models\Product;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\FiscalRetail\Events\StockUpdated;
use Modules\FiscalRetail\Models\RetailStockReservation;
use Modules\Inventory\Services\ProductStockLedger;

/**
 * Stock held for a sales channel. The available quantity is the stock on hand, minus what the inventory module already
 * reserved for orders, minus the active holds of the channels (till and web shops), so one unit cannot be promised twice.
 * Holds expire on their own; committing one turns it into the sale (which moves the stock), releasing it gives it back.
 */
final class StockReservationService
{
    public function __construct(
        private readonly ProductStockLedger $ledger,
        private readonly ChannelEventPublisher $events,
    ) {}

    /**
     * What a channel can still sell of a product (in a warehouse, or over all of them).
     */
    public function available(string $productId, ?string $warehouseId = null): string
    {
        $level = $this->ledger->levels($warehouseId, [$productId])->first();
        $stock = number_format((float) ($level['available'] ?? 0.0), 4, '.', '');

        $available = bcsub($stock, $this->held($productId, $warehouseId), 4);

        return bccomp($available, '0', 4) < 0 ? '0.0000' : $available;
    }

    /**
     * Quantity held by the active, not expired reservations.
     */
    public function held(string $productId, ?string $warehouseId = null): string
    {
        $total = RetailStockReservation::query()
            ->where('product_id', $productId)
            ->where('status', 'active')
            ->where(fn ($query) => $query->whereNull('expires_at')->orWhere('expires_at', '>', now()))
            ->when($warehouseId !== null, fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->sum('quantity');

        return number_format((float) $total, 4, '.', '');
    }

    /**
     * Holds the lines of one order, all or nothing. The product row is locked while the stock is checked so two
     * channels asking for the last unit at the same time are served one after the other.
     *
     * @param  list<array{product_id: string, quantity: numeric-string|float|int}>  $lines
     * @return list<RetailStockReservation>
     */
    public function reserve(array $lines, string $channel, ?string $warehouseId = null, ?string $reference = null, int $ttlMinutes = 30): array
    {
        return DB::transaction(function () use ($lines, $channel, $warehouseId, $reference, $ttlMinutes): array {
            $reservations = [];
            $short = [];
            $expiresAt = $ttlMinutes > 0 ? now()->addMinutes($ttlMinutes) : null;

            foreach ($lines as $index => $line) {
                $product = Product::query()->whereKey($line['product_id'])->lockForUpdate()->first();
                $quantity = number_format((float) $line['quantity'], 4, '.', '');

                if ($product === null || bccomp($quantity, '0', 4) <= 0) {
                    throw ValidationException::withMessages(["lines.{$index}.product_id" => __('pos.reservation_line_invalid')]);
                }

                if ($product->track_inventory && bccomp($this->available((string) $product->id, $warehouseId), $quantity, 4) < 0) {
                    $short["lines.{$index}.quantity"] = __('pos.reservation_not_available');

                    continue;
                }

                $reservations[] = RetailStockReservation::create([
                    'product_id' => $product->id,
                    'warehouse_id' => $warehouseId,
                    'channel' => $channel,
                    'quantity' => $quantity,
                    'status' => 'active',
                    'reference' => $reference,
                    'expires_at' => $expiresAt,
                ]);
            }

            if ($short !== []) {
                throw ValidationException::withMessages($short);
            }

            foreach ($reservations as $reservation) {
                $this->events->publish(new StockUpdated((string) $reservation->tenant_id, (string) $reservation->product_id, $warehouseId, $channel));
            }

            return $reservations;
        });
    }

    /**
     * Ends the holds of a reference: `committed` when the order became a sale, `released` when it was dropped.
     *
     * @return int number of holds changed
     */
    public function close(string $reference, string $status): int
    {
        return DB::transaction(function () use ($reference, $status): int {
            $rows = RetailStockReservation::query()->where('reference', $reference)->where('status', 'active')->lockForUpdate()->get();

            foreach ($rows as $row) {
                $row->update(['status' => $status]);
                $this->events->publish(new StockUpdated((string) $row->tenant_id, (string) $row->product_id, $row->warehouse_id, (string) $row->channel));
            }

            return $rows->count();
        });
    }

    /**
     * Marks the holds past their time as expired, so their quantity is on sale again.
     */
    public function expireStale(): int
    {
        return RetailStockReservation::query()
            ->where('status', 'active')
            ->whereNotNull('expires_at')
            ->where('expires_at', '<=', now())
            ->update(['status' => 'expired']);
    }
}
