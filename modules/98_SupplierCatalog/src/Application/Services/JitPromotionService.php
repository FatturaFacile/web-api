<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use App\Models\Product;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;
use Modules\SupplierCatalog\Domain\Services\Gtin;
use Modules\SupplierCatalog\Events\ExternalCatalogItemPromoted;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;

/**
 * Just-in-time promotion: the moment an estimator puts a virtual catalogue article into a quote, a bill of materials or a purchase order,
 * the article becomes an operational product. A product that already carries the same EAN / GTIN, or the same manufacturer part number as
 * SKU, is linked instead of duplicated. The promotion is idempotent: a second call returns the product of the first.
 */
final class JitPromotionService
{
    public function __construct(private readonly EtimCategoryMappingService $categories) {}

    /**
     * @param  array{markup_percent?: int|float|string|null, sale_price?: int|float|string|null}  $options
     * @return array{product: Product, created: bool}
     */
    public function promote(ExternalCatalogItem $item, array $options = []): array
    {
        return DB::transaction(function () use ($item, $options): array {
            $item = ExternalCatalogItem::query()->whereKey($item->id)->lockForUpdate()->firstOrFail();

            if ($item->promoted_product_id !== null) {
                $linked = Product::query()->whereKey($item->promoted_product_id)->first();

                if ($linked !== null) {
                    return ['product' => $linked, 'created' => false];
                }
            }

            $product = $this->existingProduct($item);
            $created = $product === null;

            if ($product !== null && $product->category_id === null) {
                $category = $this->categories->categoryFor($item->etim_class_code);

                if ($category !== null) {
                    $product->forceFill(['category_id' => $category])->save();
                }
            }

            $product ??= $this->create($item, $options);

            $item->forceFill(['promoted_product_id' => $product->id])->save();

            ExternalCatalogItemPromoted::dispatch((string) $item->tenant_id, (string) $item->id, (string) $product->id, (string) $item->supplier_id, $created);

            return ['product' => $product, 'created' => $created];
        });
    }

    private function existingProduct(ExternalCatalogItem $item): ?Product
    {
        $variants = Gtin::variants($item->ean_gtin);

        if ($variants !== []) {
            $product = Product::query()->whereIn('barcode', $variants)->first();

            if ($product !== null) {
                return $product;
            }
        }

        if ($item->manufacturer_code !== null && $item->manufacturer_code !== '') {
            return Product::query()->where('sku', $item->manufacturer_code)->first();
        }

        return null;
    }

    /**
     * @param  array{markup_percent?: int|float|string|null, sale_price?: int|float|string|null}  $options
     */
    private function create(ExternalCatalogItem $item, array $options): Product
    {
        $cost = round($item->net_price_cached, 4);
        $markup = isset($options['markup_percent']) && is_numeric($options['markup_percent']) ? (float) $options['markup_percent'] : (float) config('supplier_catalog.default_markup_percent', 30);
        $sale = isset($options['sale_price']) && is_numeric($options['sale_price']) ? round((float) $options['sale_price'], 4) : round($cost * (1 + $markup / 100), 2);
        $name = $item->short_description ?? $item->manufacturer_code ?? $item->supplier_sku;

        return Product::create([
            'tenant_id' => $item->tenant_id,
            'sku' => $this->uniqueSku($item),
            'barcode' => $item->ean_gtin,
            'name' => mb_substr($name, 0, 255),
            'description' => $item->long_description ?? $item->short_description,
            'unit_measure' => mb_substr($item->unit_of_measure ?? 'PCE', 0, 10),
            'cost_price' => $cost,
            'sale_price' => $sale,
            'tax_rate' => $item->vat_rate ?? (float) (config('supplier_catalog.default_vat_rate')[$item->currency] ?? 22.0),
            'track_inventory' => true,
            'is_active' => true,
            'category_id' => $this->categories->categoryFor($item->etim_class_code),
            'attributes' => $this->attributes($item),
        ]);
    }

    private function uniqueSku(ExternalCatalogItem $item): string
    {
        $base = $item->manufacturer_code;

        if ($base === null || $base === '') {
            $supplier = Supplier::query()->whereKey($item->supplier_id)->value('supplier_code');
            $base = trim((string) $supplier.'-'.$item->supplier_sku, '-');
        }

        $sku = mb_substr($base, 0, 50);

        if (Product::query()->where('sku', $sku)->exists()) {
            $sku = mb_substr($sku, 0, 41).'-'.Str::upper(Str::random(8));
        }

        return $sku;
    }

    /**
     * Flat text attributes of the product: the supplier link, the ETIM classification and the ETIM features (feature code => "value unit").
     *
     * @return array<string, string>
     */
    private function attributes(ExternalCatalogItem $item): array
    {
        $attributes = [
            'supplier_id' => (string) $item->supplier_id,
            'supplier_sku' => $item->supplier_sku,
            'external_catalog_item_id' => (string) $item->id,
        ];

        if ($item->manufacturer_name !== null) {
            $attributes['manufacturer_name'] = $item->manufacturer_name;
        }

        if ($item->etim_class_code !== null) {
            $attributes['etim_class'] = $item->etim_class_code;
            $attributes['etim_version'] = (string) $item->etim_version;
        }

        foreach ($item->etim_features ?? [] as $feature => $entry) {
            $value = is_array($entry) ? ($entry['value'] ?? '') : $entry;
            $value = is_array($value) ? implode(', ', array_map('strval', $value)) : (string) $value;
            $unit = is_array($entry) && isset($entry['unit']) ? ' '.$entry['unit'] : '';
            $attributes['etim.'.$feature] = trim($value.$unit);
        }

        foreach (['datasheet_urls' => 'datasheet_url', 'image_urls' => 'image_url'] as $column => $key) {
            $first = ($item->{$column} ?? [])[0] ?? null;

            if (is_string($first)) {
                $attributes[$key] = $first;
            }
        }

        return $attributes;
    }

    public static function notFound(): SupplierCatalogException
    {
        return SupplierCatalogException::because('item_not_found', [], 404);
    }
}
