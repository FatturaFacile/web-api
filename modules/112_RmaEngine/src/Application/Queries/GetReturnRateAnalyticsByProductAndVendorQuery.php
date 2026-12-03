<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Queries;

use Illuminate\Support\Facades\DB;
use Modules\Returns\Support\Decimal;

/**
 * Return rate analytics: aggregated KPIs and rates grouped by product, category, vendor and return reason code (defective rate, transit damage
 * rate, remorse rate, financial impact), with the disposition split and the restocking fee recovered. Rates are the returned units (received, or
 * requested while the goods have not arrived) over the units sold in the same period of invoices and POS receipts.
 * Filters: from, to, legal_entity_id, channel, supplier_id, product_id.
 */
final class GetReturnRateAnalyticsByProductAndVendorQuery
{
    /**
     * @param  array<string, mixed>  $filters
     * @return array<string, mixed>
     */
    public function handle(string $tenantId, array $filters): array
    {
        $from = is_string($filters['from'] ?? null) && $filters['from'] !== '' ? $filters['from'] : now()->subMonths(12)->toDateString();
        $to = is_string($filters['to'] ?? null) && $filters['to'] !== '' ? $filters['to'] : now()->toDateString();

        $rows = $this->lines($tenantId, $filters, $from, $to);
        $sold = $this->soldByProduct($tenantId, $from, $to, $filters['product_id'] ?? null);

        $totals = ['rma_count' => 0, 'returned_units' => '0', 'refund_amount' => '0', 'restocking_fee_recovered' => '0', 'write_off_units' => '0'];
        $rmaIds = [];
        $byReason = [];
        $byDisposition = [];
        $byProduct = [];
        $byVendor = [];

        foreach ($rows as $row) {
            $units = Decimal::isPositive($row->received_qty) ? $row->received_qty : $row->requested_qty;
            $refund = Decimal::add($row->net_refund_amount, '0');
            $rmaIds[$row->rma_id] = true;
            $totals['returned_units'] = Decimal::add($totals['returned_units'], $units);
            $totals['refund_amount'] = Decimal::add($totals['refund_amount'], $refund);
            $totals['restocking_fee_recovered'] = Decimal::add($totals['restocking_fee_recovered'], $row->restocking_fee_amount);

            if ($row->inspection_disposition === 'scrap_write_off') {
                $totals['write_off_units'] = Decimal::add($totals['write_off_units'], $units);
            }

            $byReason[$row->return_reason_code] = Decimal::add($byReason[$row->return_reason_code] ?? '0', $units);

            if ($row->inspection_disposition !== null) {
                $byDisposition[$row->inspection_disposition] = Decimal::add($byDisposition[$row->inspection_disposition] ?? '0', $units);
            }

            $this->add($byProduct, (string) $row->product_id, $row, $units, $refund);

            if ($row->supplier_id !== null) {
                $this->add($byVendor, (string) $row->supplier_id, $row, $units, $refund);
            }
        }

        $totals['rma_count'] = count($rmaIds);
        $soldTotal = array_reduce($sold, static fn (string $carry, string $qty): string => Decimal::add($carry, $qty), '0');

        return [
            'period' => ['from' => $from, 'to' => $to],
            'totals' => [
                ...array_map(static fn (mixed $value): mixed => is_string($value) ? Decimal::round($value, 2) : $value, $totals),
                'units_sold' => Decimal::round($soldTotal, 2),
                'return_rate_percent' => $this->rate($totals['returned_units'], $soldTotal),
            ],
            'by_reason' => $this->shares($byReason, 'reason'),
            'by_disposition' => $this->shares($byDisposition, 'disposition'),
            'by_product' => $this->products($byProduct, $sold, $tenantId),
            'by_category' => $this->categories($byProduct, $sold, $tenantId),
            'by_vendor' => $this->vendors($byVendor, $sold, $tenantId),
        ];
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return list<object>
     */
    private function lines(string $tenantId, array $filters, string $from, string $to): array
    {
        $query = DB::table('rma_authorization_lines as l')
            ->join('rma_authorizations as r', 'r.id', '=', 'l.rma_id')
            ->where('r.tenant_id', $tenantId)
            ->whereNull('l.deleted_at')
            ->whereNull('r.deleted_at')
            ->where('r.status', '!=', 'rejected')
            ->whereDate('r.requested_at', '>=', $from)
            ->whereDate('r.requested_at', '<=', $to);

        foreach (['legal_entity_id' => 'r.legal_entity_id', 'channel' => 'r.return_channel', 'supplier_id' => 'l.supplier_id', 'product_id' => 'l.product_id'] as $key => $column) {
            if (is_string($filters[$key] ?? null) && $filters[$key] !== '') {
                $query->where($column, $filters[$key]);
            }
        }

        return $query->get(['l.rma_id', 'l.product_id', 'l.supplier_id', 'l.requested_qty', 'l.received_qty', 'l.return_reason_code', 'l.inspection_disposition', 'l.net_refund_amount', 'l.restocking_fee_amount'])->all();
    }

    /**
     * @return array<string, string> units sold per product id
     */
    private function soldByProduct(string $tenantId, string $from, string $to, mixed $productId): array
    {
        $sold = [];
        $invoices = DB::table('invoice_items as i')
            ->join('invoices as v', 'v.id', '=', 'i.invoice_id')
            ->where('v.tenant_id', $tenantId)
            ->whereNotIn('v.invoice_type', ['credit_note', 'proforma'])
            ->whereNull('i.deleted_at')
            ->whereNull('v.deleted_at')
            ->whereNotNull('i.product_id')
            ->whereDate('v.date', '>=', $from)
            ->whereDate('v.date', '<=', $to)
            ->when(is_string($productId) && $productId !== '', static fn ($q) => $q->where('i.product_id', $productId))
            ->groupBy('i.product_id')
            ->selectRaw('i.product_id as product_id, SUM(i.quantity) as qty')
            ->get();
        $pos = DB::table('pos_sale_items as i')
            ->join('pos_sales as s', 's.id', '=', 'i.pos_sale_id')
            ->where('s.tenant_id', $tenantId)
            ->where('s.status', '!=', 'refunded')
            ->whereNull('s.deleted_at')
            ->whereNotNull('i.product_id')
            ->whereDate('s.created_at', '>=', $from)
            ->whereDate('s.created_at', '<=', $to)
            ->when(is_string($productId) && $productId !== '', static fn ($q) => $q->where('i.product_id', $productId))
            ->groupBy('i.product_id')
            ->selectRaw('i.product_id as product_id, SUM(i.quantity) as qty')
            ->get();

        foreach ([$invoices, $pos] as $set) {
            foreach ($set as $row) {
                $sold[(string) $row->product_id] = Decimal::add($sold[(string) $row->product_id] ?? '0', $row->qty);
            }
        }

        return $sold;
    }

    /**
     * @param  array<string, array<string, mixed>>  $bucket
     */
    private function add(array &$bucket, string $key, object $row, string $units, string $refund): void
    {
        $entry = $bucket[$key] ?? ['units' => '0', 'refund' => '0', 'fee' => '0', 'defective' => '0', 'transit' => '0', 'remorse' => '0', 'products' => []];
        $entry['units'] = Decimal::add($entry['units'], $units);
        $entry['refund'] = Decimal::add($entry['refund'], $refund);
        $entry['fee'] = Decimal::add($entry['fee'], $row->restocking_fee_amount);
        $entry['products'][(string) $row->product_id] = true;

        match ($row->return_reason_code) {
            'defective', 'warranty_claim' => $entry['defective'] = Decimal::add($entry['defective'], $units),
            'damaged_in_transit' => $entry['transit'] = Decimal::add($entry['transit'], $units),
            'customer_remorse' => $entry['remorse'] = Decimal::add($entry['remorse'], $units),
            default => null,
        };

        $bucket[$key] = $entry;
    }

    /**
     * @param  array<string, string>  $units
     * @return list<array<string, mixed>>
     */
    private function shares(array $units, string $label): array
    {
        $total = array_reduce($units, static fn (string $carry, string $value): string => Decimal::add($carry, $value), '0');
        arsort($units);

        return array_values(array_map(fn (string $key, string $value): array => [
            $label => $key,
            'units' => Decimal::round($value, 2),
            'share_percent' => $this->rate($value, $total),
        ], array_keys($units), $units));
    }

    /**
     * @param  array<string, array<string, mixed>>  $bucket
     * @param  array<string, string>  $sold
     * @return list<array<string, mixed>>
     */
    private function products(array $bucket, array $sold, string $tenantId): array
    {
        $names = DB::table('products')->where('tenant_id', $tenantId)->whereIn('id', array_keys($bucket))->get(['id', 'sku', 'name'])->keyBy('id');
        $rows = [];

        foreach ($bucket as $productId => $entry) {
            $units = $sold[$productId] ?? '0';
            $rows[] = [
                'product_id' => $productId,
                'sku' => $names->get($productId)->sku ?? null,
                'name' => $names->get($productId)->name ?? null,
                ...$this->metrics($entry, $units),
            ];
        }

        usort($rows, static fn (array $a, array $b): int => Decimal::compare($b['returned_units'], $a['returned_units']));

        return $rows;
    }

    /**
     * @param  array<string, array<string, mixed>>  $bucket
     * @param  array<string, string>  $sold
     * @return list<array<string, mixed>>
     */
    private function categories(array $bucket, array $sold, string $tenantId): array
    {
        $categoryOf = DB::table('products')->where('tenant_id', $tenantId)->whereIn('id', array_keys($bucket))->pluck('category_id', 'id');
        $names = DB::table('product_categories')->whereIn('id', $categoryOf->filter()->unique()->values()->all())->pluck('name', 'id');
        $grouped = [];

        foreach ($bucket as $productId => $entry) {
            $key = (string) ($categoryOf->get($productId) ?? '');
            $current = $grouped[$key] ?? ['units' => '0', 'refund' => '0', 'fee' => '0', 'defective' => '0', 'transit' => '0', 'remorse' => '0', 'sold' => '0'];

            foreach (['units', 'refund', 'fee', 'defective', 'transit', 'remorse'] as $field) {
                $current[$field] = Decimal::add($current[$field], $entry[$field]);
            }

            $current['sold'] = Decimal::add($current['sold'], $sold[$productId] ?? '0');
            $grouped[$key] = $current;
        }

        $rows = [];

        foreach ($grouped as $categoryId => $entry) {
            $rows[] = ['category_id' => $categoryId === '' ? null : $categoryId, 'name' => $names->get($categoryId), ...$this->metrics($entry, $entry['sold'])];
        }

        usort($rows, static fn (array $a, array $b): int => Decimal::compare($b['returned_units'], $a['returned_units']));

        return $rows;
    }

    /**
     * @param  array<string, array<string, mixed>>  $bucket
     * @param  array<string, string>  $sold
     * @return list<array<string, mixed>>
     */
    private function vendors(array $bucket, array $sold, string $tenantId): array
    {
        $names = DB::table('suppliers')->where('tenant_id', $tenantId)->whereIn('id', array_keys($bucket))->pluck('company_name', 'id');
        $rows = [];

        foreach ($bucket as $supplierId => $entry) {
            $units = '0';

            foreach (array_keys($entry['products']) as $productId) {
                $units = Decimal::add($units, $sold[$productId] ?? '0');
            }

            $rows[] = ['supplier_id' => $supplierId, 'name' => $names->get($supplierId), ...$this->metrics($entry, $units)];
        }

        usort($rows, static fn (array $a, array $b): int => Decimal::compare($b['returned_units'], $a['returned_units']));

        return $rows;
    }

    /**
     * @param  array<string, mixed>  $entry
     * @return array<string, mixed>
     */
    private function metrics(array $entry, string $sold): array
    {
        return [
            'units_sold' => Decimal::round($sold, 2),
            'returned_units' => Decimal::round($entry['units'], 2),
            'return_rate_percent' => $this->rate($entry['units'], $sold),
            'defective_rate_percent' => $this->rate($entry['defective'], $sold),
            'transit_damage_rate_percent' => $this->rate($entry['transit'], $sold),
            'remorse_rate_percent' => $this->rate($entry['remorse'], $sold),
            'refund_amount' => Decimal::round($entry['refund'], 2),
            'restocking_fee_recovered' => Decimal::round($entry['fee'], 2),
        ];
    }

    private function rate(string $part, string $whole): string
    {
        return Decimal::isPositive($whole) ? Decimal::round(Decimal::mul(Decimal::div($part, $whole), '100'), 2) : '0.00';
    }
}
