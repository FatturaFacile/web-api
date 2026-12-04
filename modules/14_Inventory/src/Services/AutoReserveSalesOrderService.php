<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Models\SalesOrder;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Str;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\SalesOrderAutoReservation;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Support\Quantity;
use Throwable;

/**
 * Reserves the stock of a sales order as soon as it is approved: the open lines (phantom kits through their
 * components) take the available stock of the order's warehouse, else the primary warehouse, in FEFO / FIFO order per
 * item and without the lots that fail the customer's minimum residual shelf life (SalesOrderReservationService does the
 * allocation). The run is idempotent per order (the SalesOrderAutoReservation row is its key) and never fails the
 * approval: partial availability reserves what exists and records the shortfall, any other problem is recorded on the
 * row and left for the manual reservation. The tenant must be the current tenant of the caller.
 */
final readonly class AutoReserveSalesOrderService
{
    public function __construct(private SalesOrderReservationService $reservations) {}

    public function reserveApproved(string $salesOrderId, ?string $approvedBy, ?string $eventId = null): SalesOrderAutoReservation
    {
        $record = $this->claim($salesOrderId, $eventId);

        if ($record->status !== SalesOrderAutoReservation::PENDING) {
            return $record;
        }

        try {
            return DB::transaction(fn (): SalesOrderAutoReservation => $this->process($record, $approvedBy));
        } catch (Throwable $exception) {
            Log::warning('Automatic stock reservation of an approved sales order failed.', ['sales_order_id' => $salesOrderId, 'error' => $exception->getMessage()]);

            $record->forceFill([
                'status' => SalesOrderAutoReservation::FAILED,
                'failure_reason' => mb_substr($exception->getMessage(), 0, 1000),
                'processed_at' => Carbon::now(),
            ])->save();

            return $record;
        }
    }

    /**
     * The row of the order, created on the first delivery; a failed run is taken up again, a finished one is returned as it is.
     */
    private function claim(string $salesOrderId, ?string $eventId): SalesOrderAutoReservation
    {
        return DB::transaction(function () use ($salesOrderId, $eventId): SalesOrderAutoReservation {
            $record = SalesOrderAutoReservation::query()->where('sales_order_id', $salesOrderId)->lockForUpdate()->first();

            if ($record === null) {
                return SalesOrderAutoReservation::create([
                    'sales_order_id' => $salesOrderId,
                    'status' => SalesOrderAutoReservation::PENDING,
                    'event_id' => $eventId,
                    'attempts' => 1,
                ]);
            }

            if ($record->status === SalesOrderAutoReservation::FAILED) {
                $record->forceFill([
                    'status' => SalesOrderAutoReservation::PENDING,
                    'failure_reason' => null,
                    'attempts' => $record->attempts + 1,
                    'event_id' => $eventId ?? $record->event_id,
                ])->save();
            }

            return $record;
        });
    }

    private function process(SalesOrderAutoReservation $record, ?string $approvedBy): SalesOrderAutoReservation
    {
        $order = SalesOrder::query()->whereKey($record->sales_order_id)->lockForUpdate()->first();

        if ($order === null || ! in_array((string) $order->status, SalesOrderReservationService::RESERVABLE_STATUSES, true)) {
            return $this->finish($record, SalesOrderAutoReservation::SKIPPED, null, [], 'The order is no longer in a reservable status.');
        }

        $warehouse = $this->warehouseOf($order);

        if ($warehouse === null) {
            return $this->finish($record, SalesOrderAutoReservation::NO_WAREHOUSE, null, [], 'No active warehouse to reserve from.');
        }

        try {
            $lines = $this->reservations->reserve($order, $warehouse, $approvedBy !== null && Str::isUuid($approvedBy) ? $approvedBy : null);
        } catch (StockRuleViolation $violation) {
            return $this->finish($record, SalesOrderAutoReservation::SKIPPED, $warehouse, [], $violation->getMessage());
        }

        $reserved = 0;
        $short = 0;
        $shortQuantity = '0';
        $details = [];

        foreach ($lines as $line) {
            $holds = Quantity::isPositive($line['reserved']) || Quantity::isPositive($line['already_reserved']);
            $reserved += $holds ? 1 : 0;

            if (Quantity::isPositive($line['short'])) {
                $short++;
                $shortQuantity = Quantity::add($shortQuantity, $line['short']);
            }

            $details[] = [
                'sales_order_item_id' => $line['sales_order_item_id'],
                'product_id' => $line['product_id'],
                'kit_product_id' => $line['kit_product_id'],
                'stock_item_id' => $line['stock_item_id'],
                'open' => $line['open'],
                'reserved' => Quantity::add($line['reserved'], $line['already_reserved']),
                'short' => $line['short'],
            ];
        }

        $status = match (true) {
            $lines === [] => SalesOrderAutoReservation::NOT_REQUIRED,
            $short === 0 => SalesOrderAutoReservation::RESERVED,
            $reserved > 0 => SalesOrderAutoReservation::PARTIAL,
            default => SalesOrderAutoReservation::NONE,
        };

        SalesOrder::query()->whereKey($order->id)->update(['inventory_status' => match ($status) {
            SalesOrderAutoReservation::RESERVED => 'reserved',
            SalesOrderAutoReservation::PARTIAL => 'partially_reserved',
            SalesOrderAutoReservation::NONE => 'not_reserved',
            default => 'not_required',
        }]);

        return $this->finish($record, $status, $warehouse, $details, null, $reserved, $short, $shortQuantity);
    }

    /**
     * The warehouse of the order, else the primary one, else the oldest active one.
     */
    private function warehouseOf(SalesOrder $order): ?Warehouse
    {
        if ($order->warehouse_id !== null) {
            return Warehouse::query()->whereKey($order->warehouse_id)->first();
        }

        return Warehouse::query()->where('is_active', true)->orderByDesc('is_primary')->orderBy('created_at')->orderBy('id')->first();
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     */
    private function finish(SalesOrderAutoReservation $record, string $status, ?Warehouse $warehouse, array $lines, ?string $note, int $reserved = 0, int $short = 0, string $shortQuantity = '0'): SalesOrderAutoReservation
    {
        $record->forceFill([
            'status' => $status,
            'warehouse_id' => $warehouse?->id,
            'reserved_lines' => $reserved,
            'short_lines' => $short,
            'short_quantity' => $shortQuantity,
            'lines' => $lines === [] ? null : $lines,
            'failure_reason' => $note,
            'processed_at' => Carbon::now(),
        ])->save();

        return $record;
    }
}
