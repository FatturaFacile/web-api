<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\DTOs\GrIrOpenItem;
use Modules\Procurement\Enums\InvoiceMatchStatus;
use Modules\Procurement\Support\Decimal;

/**
 * Reads, for the purchase order lines of a tenant that received goods up to a date, what was received, returned and
 * invoiced up to that date. Amounts are summed with bcmath, not in SQL, so SQLite and PostgreSQL agree to the last
 * decimal. An invoice counts when its current matching run cleared (not blocked) and its date is within the period;
 * credit notes count as returns, not as invoices.
 */
final class GrIrOpenItemReader
{
    /**
     * @return list<GrIrOpenItem>
     */
    public function read(string $tenantId, CarbonImmutable $asOf): array
    {
        $day = $asOf->toDateString();
        $received = $this->received($tenantId, $day);

        if ($received === []) {
            return [];
        }

        $lineIds = array_keys($received);
        $returned = $this->returned($tenantId, $day, $lineIds);
        $invoiced = $this->invoiced($tenantId, $day, $lineIds);
        $items = [];

        $rows = DB::table('purchase_order_lines as l')
            ->join('purchase_orders as o', 'o.id', '=', 'l.purchase_order_id')
            ->where('l.tenant_id', $tenantId)
            ->where('o.tenant_id', $tenantId)
            ->whereNull('l.deleted_at')
            ->whereNull('o.deleted_at')
            ->whereIn('l.id', $lineIds)
            ->orderBy('o.id')
            ->orderBy('l.line_number')
            ->get(['l.id', 'l.purchase_order_id', 'l.quantity_ordered', 'l.unit_price', 'o.supplier_id', 'o.currency', 'o.exchange_rate']);

        foreach ($rows as $row) {
            $id = (string) $row->id;

            $items[] = new GrIrOpenItem(
                purchaseOrderId: (string) $row->purchase_order_id,
                purchaseOrderLineId: $id,
                supplierId: $row->supplier_id !== null ? (string) $row->supplier_id : null,
                currency: strtoupper((string) ($row->currency ?? '')),
                exchangeRate: $row->exchange_rate !== null ? Decimal::of($row->exchange_rate, 6) : '1.000000',
                orderedQuantity: Decimal::of($row->quantity_ordered, 4),
                receivedQuantity: $received[$id],
                returnedQuantity: $returned[$id] ?? '0.0000',
                invoicedQuantity: $invoiced[$id] ?? '0.0000',
                unitPrice: Decimal::of($row->unit_price, 6),
            );
        }

        return $items;
    }

    /**
     * Accepted quantity of the receipts up to the date, per order line.
     *
     * @return array<string, string>
     */
    private function received(string $tenantId, string $day): array
    {
        $totals = [];

        $rows = DB::table('purchase_receipt_lines as rl')
            ->join('purchase_receipts as r', 'r.id', '=', 'rl.purchase_receipt_id')
            ->where('rl.tenant_id', $tenantId)
            ->where('r.tenant_id', $tenantId)
            ->whereNull('rl.deleted_at')
            ->whereNull('r.deleted_at')
            ->whereDate('r.received_date', '<=', $day)
            ->get(['rl.purchase_order_line_id', 'rl.quantity_accepted']);

        foreach ($rows as $row) {
            $id = (string) $row->purchase_order_line_id;
            $totals[$id] = Decimal::add($totals[$id] ?? '0.0000', Decimal::of($row->quantity_accepted, 4), 4);
        }

        return $totals;
    }

    /**
     * Quantity sent back to the supplier up to the date, per order line.
     *
     * @param  list<string>  $lineIds
     * @return array<string, string>
     */
    private function returned(string $tenantId, string $day, array $lineIds): array
    {
        $totals = [];

        $rows = DB::table('purchase_return_lines as rl')
            ->join('purchase_returns as r', 'r.id', '=', 'rl.purchase_return_id')
            ->where('rl.tenant_id', $tenantId)
            ->where('r.tenant_id', $tenantId)
            ->whereNull('rl.deleted_at')
            ->whereNull('r.deleted_at')
            ->where('r.status', '!=', 'cancelled')
            ->whereDate('r.return_date', '<=', $day)
            ->whereIn('rl.purchase_order_line_id', $lineIds)
            ->get(['rl.purchase_order_line_id', 'rl.quantity_returned']);

        foreach ($rows as $row) {
            $id = (string) $row->purchase_order_line_id;
            $totals[$id] = Decimal::add($totals[$id] ?? '0.0000', Decimal::of($row->quantity_returned, 4), 4);
        }

        return $totals;
    }

    /**
     * Quantity of the supplier invoices dated up to the date whose current matching run is not blocked, per order line.
     *
     * @param  list<string>  $lineIds
     * @return array<string, string>
     */
    private function invoiced(string $tenantId, string $day, array $lineIds): array
    {
        $totals = [];

        $rows = DB::table('invoice_match_lines as ml')
            ->join('invoice_matching_runs as r', 'r.id', '=', 'ml.run_id')
            ->join('passive_invoices as p', 'p.id', '=', 'r.passive_invoice_id')
            ->where('ml.tenant_id', $tenantId)
            ->where('r.tenant_id', $tenantId)
            ->where('r.is_current', true)
            ->whereNotIn('r.status', InvoiceMatchStatus::blockingValues())
            ->whereNull('ml.deleted_at')
            ->whereNull('r.deleted_at')
            ->whereNull('p.deleted_at')
            ->whereDate('p.date', '<=', $day)
            ->where(static fn ($query) => $query->whereNull('p.document_type')->orWhere('p.document_type', '!=', 'TD04'))
            ->whereIn('ml.purchase_order_line_id', $lineIds)
            ->get(['ml.purchase_order_line_id', 'ml.invoiced_quantity']);

        foreach ($rows as $row) {
            $id = (string) $row->purchase_order_line_id;
            $totals[$id] = Decimal::add($totals[$id] ?? '0.0000', Decimal::of($row->invoiced_quantity, 4), 4);
        }

        return $totals;
    }
}
