<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Procurement\Models\PurchaseOrderLine;

/**
 * The stock item every order line delivers, resolved in bulk with the rule of the inventory module: an order line names a supplier catalog entry, whose
 * internal SKU is the SKU of one stock item. A line without exactly one match delivers no stock item (service, non-stock purchase).
 */
final class OrderLineItemIndex
{
    /**
     * @param  iterable<PurchaseOrderLine>  $lines
     * @return array<string, StockItem|null> stock item by order line id
     */
    public function forLines(iterable $lines, string $tenantId): array
    {
        $lines = Collection::make($lines);
        $catalogIds = $lines->pluck('supplier_catalog_id')->filter()->unique()->values()->all();

        /** @var array<string, string> $skuByCatalog */
        $skuByCatalog = $catalogIds === []
            ? []
            : DB::table('supplier_catalogs')->where('tenant_id', $tenantId)->whereIn('id', $catalogIds)->whereNotNull('internal_sku')->pluck('internal_sku', 'id')->all();

        $skus = array_values(array_unique(array_filter(array_map('strval', $skuByCatalog), static fn (string $sku): bool => $sku !== '')));

        $itemsBySku = [];

        if ($skus !== []) {
            foreach (StockItem::withoutGlobalScopes()->where('tenant_id', $tenantId)->whereIn('sku', $skus)->get() as $item) {
                $itemsBySku[$item->sku][] = $item;
            }
        }

        $result = [];

        foreach ($lines as $line) {
            $sku = $skuByCatalog[(string) $line->supplier_catalog_id] ?? null;
            $matches = $sku !== null ? ($itemsBySku[(string) $sku] ?? []) : [];
            $result[(string) $line->id] = count($matches) === 1 ? $matches[0] : null;
        }

        return $result;
    }
}
