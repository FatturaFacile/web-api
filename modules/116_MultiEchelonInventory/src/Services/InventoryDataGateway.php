<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use App\Support\Database\SqlDialect;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockMovement;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\StockReorderRule;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Services\AbcClassificationService;
use Modules\MultiBranch\Scopes\BranchScope;

/**
 * Reads what the optimization needs from the inventory and procurement tables of the active company: the warehouses that take part, the
 * outbound demand per item, warehouse and day, the stock on hand, the idle time of the stock and the supplier lead times (order date to the first
 * goods receipt). Everything is read-only and scoped to the active tenant; the branch scope is lifted because the analysis covers the whole company.
 */
final readonly class InventoryDataGateway
{
    public function __construct(private TenantContext $tenants) {}

    /**
     * The warehouses that take part: active, real (not virtual) and standard (no transit, van, consignment or subcontractor stock).
     *
     * @return Collection<int, Warehouse>
     */
    public function warehouses(?string $only = null): Collection
    {
        return Warehouse::query()
            ->where(static fn ($query) => $query->whereNull('is_active')->orWhere('is_active', true))
            ->where(static fn ($query) => $query->whereNull('is_virtual')->orWhere('is_virtual', false))
            ->where(static fn ($query) => $query->whereNull('warehouse_type')->orWhere('warehouse_type', 'standard'))
            ->when($only !== null, static fn ($query) => $query->whereKey($only))
            ->orderBy('code')
            ->get();
    }

    /**
     * Bin id => warehouse id.
     *
     * @return array<string, string>
     */
    public function binWarehouseMap(): array
    {
        $tenantId = $this->tenantId();

        return DB::table('warehouse_bins as b')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
            ->where('z.tenant_id', $tenantId)
            ->whereNull('b.deleted_at')
            ->pluck('z.warehouse_id', 'b.id')
            ->map(static fn ($warehouseId): string => (string) $warehouseId)
            ->all();
    }

    /**
     * The active stock items with their cost and selling price.
     *
     * @return Collection<string, array{id: string, sku: string, name: string, category_id: string, unit_cost: float, sale_price: float, pack_multiple: float}>
     */
    public function items(): Collection
    {
        $items = StockItem::query()->where('is_active', true)->get(['id', 'sku', 'name', 'category_id', 'product_id', 'standard_cost', 'current_moving_average_cost', 'units_per_carton']);
        $products = Product::query()->whereIn('id', $items->pluck('product_id')->filter()->all())->get(['id', 'cost_price', 'sale_price'])->keyBy('id');

        return $items->mapWithKeys(static function (StockItem $item) use ($products): array {
            $product = $item->product_id !== null ? $products->get($item->product_id) : null;
            $unitCost = (float) $item->current_moving_average_cost > 0
                ? (float) $item->current_moving_average_cost
                : ((float) $item->standard_cost > 0 ? (float) $item->standard_cost : (float) ($product->cost_price ?? 0));
            $salePrice = (float) ($product->sale_price ?? 0);

            return [(string) $item->id => [
                'id' => (string) $item->id,
                'sku' => (string) $item->sku,
                'name' => (string) $item->name,
                'category_id' => (string) $item->category_id,
                'unit_cost' => $unitCost,
                'sale_price' => $salePrice > 0 ? $salePrice : $unitCost,
                'pack_multiple' => (float) ($item->units_per_carton ?? 0),
            ]];
        });
    }

    /**
     * Outbound demand (every movement that takes stock out without being a correction) per item, warehouse and day.
     *
     * @param  array<string, string>  $binMap
     * @return array<string, array<string, array<string, array{qty: float, value: float, picks: int}>>> item => warehouse => 'Y-m-d' => totals
     */
    public function outboundDaily(CarbonImmutable $from, CarbonImmutable $to, array $binMap): array
    {
        $day = SqlDialect::dateOf('executed_at');

        $rows = StockMovement::query()
            ->withoutGlobalScope(BranchScope::class)
            ->whereNotNull('stock_item_id')
            ->whereNotNull('source_location_id')
            ->whereNull('destination_location_id')
            ->whereNotIn('movement_type', AbcClassificationService::NON_CONSUMPTION_TYPES)
            ->where('executed_at', '>=', $from->startOfDay())
            ->where('executed_at', '<=', $to->endOfDay())
            ->selectRaw("stock_item_id, source_location_id, {$day} AS day, SUM(ABS(quantity)) AS qty, SUM(ABS(COALESCE(total_valuation, 0))) AS value, COUNT(*) AS picks")
            ->groupByRaw("stock_item_id, source_location_id, {$day}")
            ->toBase()
            ->get();

        $demand = [];
        foreach ($rows as $row) {
            $warehouseId = $binMap[(string) $row->source_location_id] ?? null;
            if ($warehouseId === null) {
                continue;
            }

            $itemId = (string) $row->stock_item_id;
            $day = (string) $row->day;
            $cell = $demand[$itemId][$warehouseId][$day] ?? ['qty' => 0.0, 'value' => 0.0, 'picks' => 0];
            $demand[$itemId][$warehouseId][$day] = [
                'qty' => $cell['qty'] + (float) $row->qty,
                'value' => $cell['value'] + (float) $row->value,
                'picks' => $cell['picks'] + (int) $row->picks,
            ];
        }

        return $demand;
    }

    /**
     * Stock on hand and reserved per item and warehouse, with the date the oldest stock arrived (the idle clock of stock never sold).
     *
     * @param  array<string, string>  $binMap
     * @return array<string, array<string, array{on_hand: float, reserved: float, since: ?CarbonImmutable}>>
     */
    public function stockLevels(array $binMap): array
    {
        $rows = StockQuant::query()
            ->selectRaw('stock_item_id, warehouse_bin_id, SUM(quantity_on_hand) AS on_hand, SUM(quantity_reserved) AS reserved, MIN(created_at) AS since')
            ->groupBy('stock_item_id', 'warehouse_bin_id')
            ->toBase()
            ->get();

        $levels = [];
        foreach ($rows as $row) {
            $warehouseId = $binMap[(string) $row->warehouse_bin_id] ?? null;
            if ($warehouseId === null) {
                continue;
            }

            $itemId = (string) $row->stock_item_id;
            $cell = $levels[$itemId][$warehouseId] ?? ['on_hand' => 0.0, 'reserved' => 0.0, 'since' => null];
            $since = $row->since !== null ? CarbonImmutable::parse((string) $row->since) : null;
            if ($since !== null && ($cell['since'] === null || $since->lt($cell['since']))) {
                $cell['since'] = $since;
            }

            $levels[$itemId][$warehouseId] = [
                'on_hand' => $cell['on_hand'] + (float) $row->on_hand,
                'reserved' => $cell['reserved'] + (float) $row->reserved,
                'since' => $cell['since'],
            ];
        }

        return $levels;
    }

    /**
     * The date of the last outbound movement per item and warehouse (all history).
     *
     * @param  array<string, string>  $binMap
     * @return array<string, array<string, CarbonImmutable>>
     */
    public function lastOutbound(array $binMap): array
    {
        $rows = StockMovement::query()
            ->withoutGlobalScope(BranchScope::class)
            ->whereNotNull('stock_item_id')
            ->whereNotNull('source_location_id')
            ->whereNull('destination_location_id')
            ->whereNotIn('movement_type', AbcClassificationService::NON_CONSUMPTION_TYPES)
            ->selectRaw('stock_item_id, source_location_id, MAX(executed_at) AS last_at')
            ->groupBy('stock_item_id', 'source_location_id')
            ->toBase()
            ->get();

        $last = [];
        foreach ($rows as $row) {
            $warehouseId = $binMap[(string) $row->source_location_id] ?? null;
            if ($warehouseId === null || $row->last_at === null) {
                continue;
            }

            $moment = CarbonImmutable::parse((string) $row->last_at);
            $current = $last[(string) $row->stock_item_id][$warehouseId] ?? null;
            if ($current === null || $moment->gt($current)) {
                $last[(string) $row->stock_item_id][$warehouseId] = $moment;
            }
        }

        return $last;
    }

    /**
     * Supplier lead time samples per item: the days from the purchase order date to its first goods receipt, found through the supplier catalogue
     * (internal SKU) and through the product of the receipt lines.
     *
     * @return array<string, list<array{po_id: string, po_number: ?string, supplier_name: ?string, ordered_on: string, received_on: string, days: int}>>
     */
    public function leadTimeSamples(CarbonImmutable $since, ?string $onlyItemId = null): array
    {
        $tenantId = $this->tenantId();

        $viaCatalogue = DB::table('purchase_order_lines as l')
            ->join('supplier_catalogs as c', 'c.id', '=', 'l.supplier_catalog_id')
            ->join('stock_items as s', static fn ($join) => $join->on('s.sku', '=', 'c.internal_sku')->where('s.tenant_id', '=', $tenantId))
            ->join('purchase_orders as po', 'po.id', '=', 'l.purchase_order_id')
            ->join('goods_receipts as gr', 'gr.purchase_order_id', '=', 'po.id')
            ->leftJoin('suppliers as su', 'su.id', '=', 'po.supplier_id')
            ->where('po.tenant_id', $tenantId)
            ->whereNull('po.deleted_at')->whereNull('l.deleted_at')->whereNull('gr.deleted_at')->whereNull('s.deleted_at')
            ->where('po.date', '>=', $since->toDateString())
            ->when($onlyItemId !== null, static fn ($query) => $query->where('s.id', $onlyItemId))
            ->groupBy('s.id', 'po.id', 'po.order_number', 'po.po_number', 'po.date', 'su.company_name')
            ->selectRaw('s.id AS item_id, po.id AS po_id, po.order_number, po.po_number, po.date AS ordered_on, su.company_name AS supplier_name, MIN(gr.date) AS received_on')
            ->get();

        $viaReceipts = DB::table('goods_receipt_items as gri')
            ->join('goods_receipts as gr', 'gr.id', '=', 'gri.goods_receipt_id')
            ->join('purchase_orders as po', 'po.id', '=', 'gr.purchase_order_id')
            ->join('stock_items as s', static fn ($join) => $join->on('s.product_id', '=', 'gri.product_id')->where('s.tenant_id', '=', $tenantId))
            ->leftJoin('suppliers as su', 'su.id', '=', 'po.supplier_id')
            ->where('po.tenant_id', $tenantId)
            ->whereNull('po.deleted_at')->whereNull('gr.deleted_at')->whereNull('gri.deleted_at')->whereNull('s.deleted_at')
            ->where('po.date', '>=', $since->toDateString())
            ->when($onlyItemId !== null, static fn ($query) => $query->where('s.id', $onlyItemId))
            ->groupBy('s.id', 'po.id', 'po.order_number', 'po.po_number', 'po.date', 'su.company_name')
            ->selectRaw('s.id AS item_id, po.id AS po_id, po.order_number, po.po_number, po.date AS ordered_on, su.company_name AS supplier_name, MIN(gr.date) AS received_on')
            ->get();

        $samples = [];
        foreach ($viaCatalogue->concat($viaReceipts) as $row) {
            if ($row->ordered_on === null || $row->received_on === null) {
                continue;
            }

            $ordered = CarbonImmutable::parse((string) $row->ordered_on)->startOfDay();
            $received = CarbonImmutable::parse((string) $row->received_on)->startOfDay();
            $samples[(string) $row->item_id][(string) $row->po_id] ??= [
                'po_id' => (string) $row->po_id,
                'po_number' => $row->po_number !== null ? (string) $row->po_number : ($row->order_number !== null ? (string) $row->order_number : null),
                'supplier_name' => $row->supplier_name !== null ? (string) $row->supplier_name : null,
                'ordered_on' => $ordered->toDateString(),
                'received_on' => $received->toDateString(),
                'days' => max(0, (int) $ordered->diffInDays($received)),
            ];
        }

        return array_map(static fn (array $perOrder): array => array_values($perOrder), $samples);
    }

    /**
     * The lead time configured on the supplier catalogue of each item (average of the active entries) and its minimum order quantity.
     *
     * @return array<string, array{lead_time_days: ?float, moq: float}> keyed by SKU
     */
    public function catalogueTerms(): array
    {
        $rows = DB::table('supplier_catalogs')
            ->where('tenant_id', $this->tenantId())
            ->whereNull('deleted_at')
            ->where('is_active', true)
            ->whereNotNull('internal_sku')
            ->selectRaw('internal_sku, AVG(lead_time_days) AS lead_time_days, MAX(minimum_order_quantity) AS moq')
            ->groupBy('internal_sku')
            ->get();

        $terms = [];
        foreach ($rows as $row) {
            $terms[(string) $row->internal_sku] = [
                'lead_time_days' => $row->lead_time_days !== null && (float) $row->lead_time_days > 0 ? (float) $row->lead_time_days : null,
                'moq' => (float) ($row->moq ?? 0),
            ];
        }

        return $terms;
    }

    /**
     * Lead time days of the reorder rules, per item and warehouse.
     *
     * @return array<string, array<string, float>>
     */
    public function reorderRuleLeadTimes(): array
    {
        $rules = [];
        foreach (StockReorderRule::query()->where('lead_time_days', '>', 0)->get(['stock_item_id', 'warehouse_id', 'lead_time_days']) as $rule) {
            $rules[(string) $rule->stock_item_id][(string) $rule->warehouse_id] = (float) $rule->lead_time_days;
        }

        return $rules;
    }

    /**
     * Stock of an item that can leave a warehouse now (on hand minus reserved, over all its bins).
     */
    public function availableInWarehouse(string $itemId, string $warehouseId): float
    {
        $binIds = DB::table('warehouse_bins as b')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
            ->where('z.tenant_id', $this->tenantId())
            ->where('z.warehouse_id', $warehouseId)
            ->whereNull('b.deleted_at')
            ->pluck('b.id')
            ->all();

        if ($binIds === []) {
            return 0.0;
        }

        $row = StockQuant::query()->where('stock_item_id', $itemId)->whereIn('warehouse_bin_id', $binIds)
            ->selectRaw('SUM(quantity_on_hand) AS on_hand, SUM(quantity_reserved) AS reserved')->toBase()->first();

        return max(0.0, (float) ($row->on_hand ?? 0) - (float) ($row->reserved ?? 0));
    }

    private function tenantId(): ?string
    {
        $tenantId = $this->tenants->getTenantId();

        return $tenantId === null ? null : (string) $tenantId;
    }
}
