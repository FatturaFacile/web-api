<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use App\Enums\PurchaseOrderStatus;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Support\Decimal;

/**
 * Rapid lookup of the purchase orders that can still receive goods: by order number, supplier name or code, item SKU or barcode, or by the barcode of
 * the order or of the supplier DDT scanned at the dock. Every line comes with its open quantity, the tracking and quality-control requirements of its
 * item and the delivery tolerance that applies to it.
 */
final readonly class PurchaseOrderLookupService
{
    private const int Limit = 25;

    public function __construct(
        private OrderLineItemIndex $items,
        private ToleranceResolver $tolerances,
        private QualityGate $quality,
        private TenantContext $tenant,
    ) {}

    /**
     * @return list<array<string, mixed>>
     */
    public function lookup(?string $query, ?string $barcode, ?string $supplierId): array
    {
        $orders = PurchaseOrder::query()
            ->with(['supplier', 'lines'])
            ->whereIn('status', PurchaseOrderStatus::receivableValues())
            ->when($supplierId !== null && $supplierId !== '', static fn (Builder $builder) => $builder->where('supplier_id', $supplierId))
            ->when($query !== null && trim($query) !== '', fn (Builder $builder) => $this->matchesQuery($builder, trim($query)))
            ->when($barcode !== null && trim($barcode) !== '', fn (Builder $builder) => $this->matchesBarcode($builder, trim($barcode)))
            ->orderByDesc('date')
            ->orderBy('id')
            ->limit(self::Limit)
            ->get();

        $tenantId = (string) $this->tenant->getTenantId();
        $openLines = $orders->flatMap(static fn (PurchaseOrder $order) => $order->lines->filter(static fn (PurchaseOrderLine $line): bool => ! $line->is_closed));
        $itemByLine = $this->items->forLines($openLines, $tenantId);

        $result = [];

        foreach ($orders as $order) {
            $lines = [];

            foreach ($order->lines->sortBy('line_number') as $line) {
                $remaining = Decimal::max('0', Decimal::sub(Decimal::sub((string) $line->quantity_ordered, (string) $line->quantity_cancelled, 4), (string) $line->quantity_received, 4), 4);

                if ($line->is_closed || ! $line->receipt_required) {
                    continue;
                }

                $item = $itemByLine[(string) $line->id] ?? null;
                $tolerance = $this->tolerances->resolve($tenantId, (string) $line->id, $item?->id !== null ? (string) $item->id : null, (string) $order->supplier_id);

                $lines[] = [
                    'purchase_order_line_id' => (string) $line->id,
                    'line_number' => (int) $line->line_number,
                    'item_id' => $item?->id !== null ? (string) $item->id : null,
                    'sku' => $item?->sku,
                    'barcode' => $item?->barcode_ean13 ?? $item?->barcode_custom,
                    'description' => (string) $line->description,
                    'uom' => (string) $line->uom,
                    'ordered_quantity' => Decimal::sub((string) $line->quantity_ordered, (string) $line->quantity_cancelled, 4),
                    'received_quantity' => Decimal::of($line->quantity_received, 4),
                    'remaining_quantity' => $remaining,
                    'requires_quality_control' => $this->quality->requiresInspection($item, (string) $order->supplier_id),
                    'tracking_requirements' => TrackingValidator::requirements($item),
                    'over_delivery_tolerance_pct' => $tolerance['over'],
                    'under_delivery_tolerance_pct' => $tolerance['under'],
                    'enforcement_mode' => $tolerance['mode']->value,
                ];
            }

            $result[] = [
                'purchase_order_id' => (string) $order->id,
                'po_number' => (string) ($order->po_number ?? $order->order_number),
                'status' => (string) $order->status,
                'supplier_id' => (string) $order->supplier_id,
                'supplier_name' => $order->supplier?->company_name,
                'supplier_code' => $order->supplier?->supplier_code,
                'order_date' => $order->date?->toDateString(),
                'expected_delivery_date' => $order->expected_delivery_date?->toDateString() ?? ($order->delivery_due_date !== null ? substr((string) $order->delivery_due_date, 0, 10) : null),
                'lines' => $lines,
            ];
        }

        return $result;
    }

    /**
     * @param  Builder<PurchaseOrder>  $builder
     * @return Builder<PurchaseOrder>
     */
    private function matchesQuery(Builder $builder, string $query): Builder
    {
        $like = '%'.mb_strtolower($query).'%';

        return $builder->where(function (Builder $group) use ($like, $query): void {
            $group->whereRaw('LOWER(po_number) LIKE ?', [$like])
                ->orWhereRaw('LOWER(order_number) LIKE ?', [$like])
                ->orWhereHas('supplier', static function (Builder $supplier) use ($like): void {
                    $supplier->whereRaw('LOWER(company_name) LIKE ?', [$like])->orWhereRaw('LOWER(supplier_code) LIKE ?', [$like]);
                });
            $this->orHasItem($group, $query, false);
        });
    }

    /**
     * A scanned barcode is an order number (exact, or contained in a longer DDT / order barcode), a supplier confirmation number or an item barcode.
     *
     * @param  Builder<PurchaseOrder>  $builder
     * @return Builder<PurchaseOrder>
     */
    private function matchesBarcode(Builder $builder, string $barcode): Builder
    {
        return $builder->where(function (Builder $group) use ($barcode): void {
            $group->where('po_number', $barcode)
                ->orWhere('order_number', $barcode)
                ->orWhere('supplier_confirmation_number', $barcode)
                ->orWhereRaw("(po_number IS NOT NULL AND po_number <> '' AND ? LIKE ('%' || po_number || '%'))", [$barcode])
                ->orWhereRaw("(order_number IS NOT NULL AND order_number <> '' AND ? LIKE ('%' || order_number || '%'))", [$barcode]);
            $this->orHasItem($group, $barcode, true);
        });
    }

    /**
     * Orders that have a line of the stock item with the SKU (partial match) or the exact barcode.
     *
     * @param  Builder<PurchaseOrder>  $group
     */
    private function orHasItem(Builder $group, string $term, bool $exactOnly): void
    {
        $skus = StockItem::query()
            ->where(function (Builder $item) use ($term, $exactOnly): void {
                $item->where('barcode_ean13', $term)->orWhere('barcode_custom', $term);

                if (! $exactOnly) {
                    $item->orWhereRaw('LOWER(sku) LIKE ?', ['%'.mb_strtolower($term).'%']);
                }
            })
            ->select('sku');

        $catalogIds = DB::table('supplier_catalogs')->whereIn('internal_sku', $skus->toBase())->select('id');

        $group->orWhereHas('lines', static fn (Builder $line) => $line->whereIn('supplier_catalog_id', $catalogIds));
    }
}
