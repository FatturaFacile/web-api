<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Illuminate\Support\Str;
use Modules\SupplierCatalog\Models\CatalogImport;
use Modules\SupplierCatalog\Models\PriceDiffReport;

/**
 * Builds the price diff report of an import: the import writes the changed rows while it parses (it compares each article with its stored
 * state), the report is then completed with the counters and, for articles already promoted to products, with the product cost and sale
 * price and the number of open quotes and bills of materials that use the product.
 */
final class PriceDiffService
{
    private const array OPEN_QUOTE_STATUSES = ['draft', 'sent'];

    public function open(CatalogImport $import): PriceDiffReport
    {
        $report = PriceDiffReport::create([
            'tenant_id' => $import->tenant_id,
            'import_id' => $import->id,
            'supplier_id' => $import->supplier_id,
            'threshold_percent' => $import->diff_threshold,
            'status' => 'building',
        ]);

        $import->forceFill(['diff_report_id' => $report->id])->save();

        return $report;
    }

    /**
     * @param  list<array<string, mixed>>  $rows  rows of CatalogBatchWriter
     */
    public function append(PriceDiffReport $report, array $rows): void
    {
        if ($rows === []) {
            return;
        }

        $now = now()->format('Y-m-d H:i:s');
        $records = array_map(static fn (array $row): array => $row + [
            'id' => (string) Str::uuid7(),
            'tenant_id' => $report->tenant_id,
            'report_id' => $report->id,
            'product_cost_price' => null,
            'product_sale_price' => null,
            'impacted_quotes_count' => 0,
            'impacted_boms_count' => 0,
            'recalculated_at' => null,
            'created_at' => $now,
            'updated_at' => $now,
            'deleted_at' => null,
        ], $rows);

        foreach (array_chunk($records, 800) as $chunk) {
            DB::table('catalog_price_diff_items')->insert($chunk);
        }
    }

    /**
     * @param  array{compared: int, changed: int, above: int, new: int}  $totals
     */
    public function finalize(PriceDiffReport $report, array $totals): void
    {
        $impacted = $this->enrichPromoted($report);

        $report->forceFill([
            'items_compared' => $totals['compared'],
            'items_changed' => $totals['changed'],
            'items_above_threshold' => $totals['above'],
            'items_new' => $totals['new'],
            'promoted_impacted' => $impacted,
            'status' => 'ready',
            'generated_at' => now(),
        ])->save();
    }

    /**
     * Adds product prices and usage counts to the diff rows of promoted articles. Returns the number of promoted articles that changed.
     */
    public function enrichPromoted(PriceDiffReport $report): int
    {
        $tenantId = (string) $report->tenant_id;
        $total = 0;

        DB::table('catalog_price_diff_items')
            ->where('report_id', $report->id)
            ->where('is_promoted_product', true)
            ->whereNotNull('promoted_product_id')
            ->orderBy('id')
            ->chunkById(500, function ($items) use ($tenantId, &$total): void {
                $productIds = $items->pluck('promoted_product_id')->unique()->values()->all();
                $products = DB::table('products')->whereIn('id', $productIds)->get(['id', 'cost_price', 'sale_price'])->keyBy('id');
                $quotes = $this->quoteUsage($tenantId, $productIds);
                $boms = $this->bomUsage($tenantId, $productIds);

                foreach ($items as $item) {
                    $product = $products->get($item->promoted_product_id);

                    DB::table('catalog_price_diff_items')->where('id', $item->id)->update([
                        'product_cost_price' => $product?->cost_price,
                        'product_sale_price' => $product?->sale_price,
                        'impacted_quotes_count' => $quotes[$item->promoted_product_id] ?? 0,
                        'impacted_boms_count' => $boms[$item->promoted_product_id] ?? 0,
                        'updated_at' => now()->format('Y-m-d H:i:s'),
                    ]);
                    $total++;
                }
            });

        return $total;
    }

    /**
     * @param  list<string>  $productIds
     * @return array<string, int> product id => open quotes using it
     */
    private function quoteUsage(string $tenantId, array $productIds): array
    {
        if (! Schema::hasTable('quote_items') || ! Schema::hasTable('quotes')) {
            return [];
        }

        return DB::table('quote_items')
            ->join('quotes', 'quotes.id', '=', 'quote_items.quote_id')
            ->where('quotes.tenant_id', $tenantId)
            ->whereNull('quotes.deleted_at')
            ->whereIn('quotes.status', self::OPEN_QUOTE_STATUSES)
            ->whereIn('quote_items.product_id', $productIds)
            ->groupBy('quote_items.product_id')
            ->selectRaw('quote_items.product_id as product_id, COUNT(DISTINCT quote_items.quote_id) as total')
            ->pluck('total', 'product_id')
            ->map(static fn (mixed $count): int => (int) $count)
            ->all();
    }

    /**
     * @param  list<string>  $productIds
     * @return array<string, int> product id => active bills of materials using it
     */
    private function bomUsage(string $tenantId, array $productIds): array
    {
        if (! Schema::hasTable('bom_items') || ! Schema::hasTable('bills_of_materials')) {
            return [];
        }

        return DB::table('bom_items')
            ->join('bills_of_materials', 'bills_of_materials.id', '=', 'bom_items.bill_of_materials_id')
            ->where('bills_of_materials.tenant_id', $tenantId)
            ->whereNull('bills_of_materials.deleted_at')
            ->where('bills_of_materials.is_active', true)
            ->whereIn('bom_items.raw_product_id', $productIds)
            ->groupBy('bom_items.raw_product_id')
            ->selectRaw('bom_items.raw_product_id as product_id, COUNT(DISTINCT bom_items.bill_of_materials_id) as total')
            ->pluck('total', 'product_id')
            ->map(static fn (mixed $count): int => (int) $count)
            ->all();
    }
}
