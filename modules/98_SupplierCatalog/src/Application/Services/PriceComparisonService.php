<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;
use Modules\SupplierCatalog\Domain\Services\BestBuyEngine;

/**
 * Builds the multi-supplier best-buy matrix. The material lines come from a manual list, a quote, a bill of materials or a purchase
 * requisition; every line is matched with the offers of all suppliers (OfferFinder) and handed to the BestBuyEngine, which returns the
 * matrix and the lowest cost, fastest and single supplier allocations.
 */
final class PriceComparisonService
{
    public function __construct(
        private readonly OfferFinder $finder,
        private readonly CurrencyRates $rates,
        private readonly BestBuyEngine $engine,
        private readonly OriginDutyResolver $duties,
    ) {}

    /**
     * @param  array<string, mixed>  $request  lines, quote_id, bom_id, purchase_request_id, quantity (bill of materials multiplier), overrides
     * @return array<string, mixed>
     */
    public function evaluate(string $tenantId, array $request): array
    {
        $base = $this->rates->baseCurrency($tenantId);
        $materials = $this->materials($tenantId, $request);

        if ($materials === []) {
            throw SupplierCatalogException::because('no_material_lines');
        }

        $lines = [];
        $warnings = [];
        $identities = [];

        foreach ($materials as $material) {
            $found = $this->finder->find($tenantId, $material, $base, $this->rates);
            $warnings = array_merge($warnings, $found['warnings']);
            $identities[$material['key']] = $found['identity'];
            $lines[] = [
                'key' => $material['key'],
                'quantity' => $material['quantity'],
                'max_lead_time_days' => $material['max_lead_time_days'],
                'description' => $material['description'],
                'offers' => $this->duties->enrich($tenantId, $found['offers']),
            ];
        }

        $result = $this->engine->evaluate($lines, $this->overrides($request));

        foreach ($result['lines'] as $index => $line) {
            $result['lines'][$index]['identity'] = $identities[$line['key']];
            $result['lines'][$index]['source'] = $materials[$index]['source'];
        }

        return $result + ['base_currency' => $base, 'warnings' => array_values(array_unique($warnings))];
    }

    /**
     * @param  array<string, mixed>  $request
     * @return list<array{key: string, quantity: float, max_lead_time_days: int|null, description: string|null, item_id: string|null, ean_gtin: string|null, manufacturer_code: string|null, manufacturer_name: string|null, source: string}>
     */
    public function materials(string $tenantId, array $request): array
    {
        $materials = [];

        foreach ((array) ($request['lines'] ?? []) as $line) {
            $materials[] = $this->material((array) $line, 'manual', count($materials));
        }

        if (! empty($request['quote_id'])) {
            foreach ($this->quoteLines($tenantId, (string) $request['quote_id']) as $line) {
                $materials[] = $this->material($line, 'quote', count($materials));
            }
        }

        if (! empty($request['bom_id'])) {
            foreach ($this->bomLines($tenantId, (string) $request['bom_id'], (float) ($request['quantity'] ?? 1)) as $line) {
                $materials[] = $this->material($line, 'bom', count($materials));
            }
        }

        if (! empty($request['purchase_request_id'])) {
            foreach ($this->requisitionLines($tenantId, (string) $request['purchase_request_id']) as $line) {
                $materials[] = $this->material($line, 'purchase_request', count($materials));
            }
        }

        return $materials;
    }

    /**
     * @param  array<string, mixed>  $line
     * @return array{key: string, quantity: float, max_lead_time_days: int|null, description: string|null, item_id: string|null, ean_gtin: string|null, manufacturer_code: string|null, manufacturer_name: string|null, source: string}
     */
    private function material(array $line, string $source, int $position): array
    {
        return [
            'key' => isset($line['key']) && $line['key'] !== '' ? (string) $line['key'] : 'L'.($position + 1),
            'quantity' => max(0.0001, (float) ($line['quantity'] ?? 1)),
            'max_lead_time_days' => isset($line['max_lead_time_days']) && $line['max_lead_time_days'] !== '' ? (int) $line['max_lead_time_days'] : null,
            'description' => isset($line['description']) ? (string) $line['description'] : null,
            'item_id' => isset($line['item_id']) ? (string) $line['item_id'] : null,
            'ean_gtin' => isset($line['ean_gtin']) ? (string) $line['ean_gtin'] : null,
            'manufacturer_code' => isset($line['manufacturer_code']) ? (string) $line['manufacturer_code'] : null,
            'manufacturer_name' => isset($line['manufacturer_name']) ? (string) $line['manufacturer_name'] : null,
            'source' => $source,
        ];
    }

    /**
     * @param  array<string, mixed>  $request
     * @return array<string, string>
     */
    private function overrides(array $request): array
    {
        $overrides = [];

        foreach ((array) ($request['overrides'] ?? []) as $key => $supplierId) {
            if (is_string($supplierId) && $supplierId !== '') {
                $overrides[(string) $key] = $supplierId;
            }
        }

        return $overrides;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function quoteLines(string $tenantId, string $quoteId): array
    {
        $quote = DB::table('quotes')->where('tenant_id', $tenantId)->where('id', $quoteId)->whereNull('deleted_at')->exists();

        if (! $quote) {
            throw SupplierCatalogException::because('source_not_found', ['source' => 'quote'], 404);
        }

        $items = DB::table('quote_items')->where('quote_id', $quoteId)->orderBy('created_at')->get(['product_id', 'description', 'quantity']);

        return $this->withProducts($items->map(static fn (object $row): array => ['product_id' => $row->product_id, 'description' => $row->description, 'quantity' => (float) $row->quantity])->all());
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function bomLines(string $tenantId, string $bomId, float $multiplier): array
    {
        $bom = Schema::hasTable('bills_of_materials') && DB::table('bills_of_materials')->where('tenant_id', $tenantId)->where('id', $bomId)->whereNull('deleted_at')->exists();

        if (! $bom) {
            throw SupplierCatalogException::because('source_not_found', ['source' => 'bom'], 404);
        }

        $items = DB::table('bom_items')->where('bill_of_materials_id', $bomId)->get(['raw_product_id', 'quantity', 'scrap_percentage']);

        return $this->withProducts($items->map(static fn (object $row): array => [
            'product_id' => $row->raw_product_id,
            'quantity' => round((float) $row->quantity * (1 + (float) $row->scrap_percentage / 100) * max(0.0001, $multiplier), 4),
        ])->all());
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function requisitionLines(string $tenantId, string $requisitionId): array
    {
        $exists = DB::table('purchase_requisitions')->where('tenant_id', $tenantId)->where('id', $requisitionId)->exists();

        if (! $exists) {
            throw SupplierCatalogException::because('source_not_found', ['source' => 'purchase_request'], 404);
        }

        $rows = DB::table('purchase_requisition_lines as l')
            ->leftJoin('supplier_catalogs as c', 'c.id', '=', 'l.supplier_catalog_id')
            ->where('l.tenant_id', $tenantId)
            ->where('l.purchase_requisition_id', $requisitionId)
            ->whereNull('l.deleted_at')
            ->orderBy('l.line_number')
            ->get(['l.description', 'l.quantity_requested', 'c.internal_sku']);

        return $this->withProducts($rows->map(static fn (object $row): array => [
            'description' => $row->description,
            'quantity' => (float) $row->quantity_requested,
            'sku' => $row->internal_sku,
        ])->all());
    }

    /**
     * Gives each line the EAN and part number of its product (by product id or by SKU).
     *
     * @param  list<array<string, mixed>>  $lines
     * @return list<array<string, mixed>>
     */
    private function withProducts(array $lines): array
    {
        $ids = array_values(array_filter(array_column($lines, 'product_id')));
        $skus = array_values(array_filter(array_column($lines, 'sku')));
        $products = collect();

        if ($ids !== [] || $skus !== []) {
            $products = DB::table('products')->whereNull('deleted_at')->where(static function ($query) use ($ids, $skus): void {
                $query->whereIn('id', $ids)->orWhereIn('sku', $skus);
            })->get(['id', 'sku', 'barcode', 'name']);
        }

        $byId = $products->keyBy('id');
        $bySku = $products->keyBy('sku');

        return array_map(static function (array $line) use ($byId, $bySku): array {
            $product = $byId->get($line['product_id'] ?? '') ?? $bySku->get($line['sku'] ?? '');

            return $line + [
                'ean_gtin' => $product?->barcode,
                'manufacturer_code' => $product?->sku,
                'description' => $line['description'] ?? $product?->name,
            ];
        }, $lines);
    }
}
