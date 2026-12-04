<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SupplierCatalog\Domain\Services\DiscountResolver;
use Modules\SupplierCatalog\Domain\Services\Gtin;
use Modules\SupplierCatalog\Domain\Services\PriceCalculator;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;
use Modules\SupplierCatalog\Domain\Values\DiscountRule;

/**
 * Writes a batch of parsed articles into external_catalog_items with one bulk UPSERT on (tenant, supplier, supplier SKU).
 *
 * The batch first reads the stored rows of its SKUs (one query), merges every record on top of the stored row (a partial record only
 * completes an article that exists, a null never wipes a value), prices the article with the discount engine, compares the new net price
 * with the stored one for the diff report, and finally upserts in statements small enough for the bind parameter limit of the database.
 */
final class CatalogBatchWriter
{
    private const string TABLE = 'external_catalog_items';

    /**
     * Pseudo fields of a record that feed the price engine and are not stored.
     */
    private const array INLINE_PRICING = ['discount_1', 'discount_2', 'discount_3', 'net_price'];

    private const array JSON_COLUMNS = ['etim_features', 'image_urls', 'datasheet_urls', 'raw_attributes'];

    /**
     * @var list<string>
     */
    private const array CONTENT_COLUMNS = [
        'import_id', 'manufacturer_code', 'mpn_key', 'manufacturer_name', 'ean_gtin', 'etim_class_code', 'etim_version', 'etim_features',
        'merchandise_group_code', 'short_description', 'long_description', 'unit_of_measure', 'price_unit_multiplier', 'list_price',
        'net_price_cached', 'is_net_price', 'currency', 'vat_rate', 'discount_family_code', 'applied_discount_1', 'applied_discount_2', 'applied_discount_3', 'moq', 'order_multiple', 'lead_time_days',
        'availability_status', 'stock_quantity_supplier', 'image_urls', 'datasheet_urls', 'raw_attributes', 'valid_from', 'valid_until',
        'last_imported_at', 'promoted_product_id', 'updated_at', 'deleted_at',
    ];

    private const int MAX_BINDINGS = 30000;

    /**
     * @param  list<CatalogRecord>  $records
     */
    public function write(string $tenantId, string $supplierId, string $importId, array $records, DiscountResolver $resolver, float $threshold, string $defaultCurrency): BatchResult
    {
        $merged = $this->collapse($records);

        if ($merged === []) {
            return new BatchResult;
        }

        $existing = $this->existing($tenantId, $supplierId, array_keys($merged));
        $now = now()->format('Y-m-d H:i:s');
        $today = now()->toDateString();
        $rows = [];
        $diffRows = [];
        $inserted = $updated = $skipped = $compared = $changed = $above = 0;
        $errors = [];

        foreach ($merged as $sku => $entry) {
            $stored = $existing[$sku] ?? null;

            if ($stored === null && $entry['partial']) {
                $skipped++;

                continue;
            }

            $row = $stored ?? $this->blank($tenantId, $supplierId, (string) $sku, $now, $defaultCurrency);
            $wasLive = $stored !== null && $stored['deleted_at'] === null;
            $row = $this->overlay($row, $entry['fields']);

            if ((float) $row['list_price'] < 0.0 || ($stored === null && ! isset($entry['fields']['list_price']))) {
                $errors[] = ['line' => $entry['line'], 'message' => ((float) $row['list_price'] < 0.0 ? 'negative_price' : 'missing_price')];
                $skipped++;

                continue;
            }

            $row = $this->normalize($row);
            $oldNet = $stored !== null ? (float) $stored['net_price_cached'] : 0.0;
            $oldList = $stored !== null ? (float) $stored['list_price'] : 0.0;
            $inline = $this->hasInline($entry['fields']);

            // A record that only completes text, media or classification keeps the price terms already stored.
            if ($stored === null || $inline || $this->touchesPricing($entry['fields'])) {
                $rule = $this->rule($entry['fields'], $row, $resolver, $today);

                if ($rule?->multiplierOverride !== null) {
                    $row['price_unit_multiplier'] = $rule->multiplierOverride;
                }

                $chain = $rule === null || $rule->netOverridePrice !== null || $row['is_net_price'] ? [0.0, 0.0, 0.0] : $rule->chain();
                [$row['applied_discount_1'], $row['applied_discount_2'], $row['applied_discount_3']] = $chain;
                $row['net_price_cached'] = PriceCalculator::net((float) $row['list_price'], (int) $row['price_unit_multiplier'], (bool) $row['is_net_price'], $rule);
                $row['raw_attributes'] = $this->flagInline($row['raw_attributes'], $inline);
            }

            $row['import_id'] = $importId;
            $row['last_imported_at'] = $now;
            $row['updated_at'] = $now;
            $row['deleted_at'] = null;

            if ($wasLive) {
                $compared++;
                $priceChanged = abs($row['net_price_cached'] - $oldNet) >= 0.00005 || abs((float) $row['list_price'] - $oldList) >= 0.00005;

                // A line that arrives again with the very same data is a confirmation, not an update.
                if ($priceChanged || $this->differs($stored, $row, array_keys($entry['fields']))) {
                    $updated++;
                }

                if ($priceChanged) {
                    $changed++;
                    $delta = PriceCalculator::deltaPercent($oldNet, (float) $row['net_price_cached']);
                    $exceeds = $delta > $threshold;
                    $above += $exceeds ? 1 : 0;

                    if (abs($delta) >= $threshold || $row['promoted_product_id'] !== null) {
                        $diffRows[] = [
                            'external_item_id' => $row['id'],
                            'supplier_id' => $supplierId,
                            'supplier_sku' => (string) $sku,
                            'manufacturer_code' => $row['manufacturer_code'],
                            'ean_gtin' => $row['ean_gtin'],
                            'description' => $row['short_description'] === null ? null : mb_substr((string) $row['short_description'], 0, 255),
                            'currency' => $row['currency'],
                            'old_list_price' => $oldList,
                            'new_list_price' => (float) $row['list_price'],
                            'old_net_price' => $oldNet,
                            'new_net_price' => $row['net_price_cached'],
                            'delta_percent' => max(-999999.0, min(999999.0, $delta)),
                            'exceeds_threshold' => $exceeds,
                            'is_promoted_product' => $row['promoted_product_id'] !== null,
                            'promoted_product_id' => $row['promoted_product_id'],
                        ];
                    }
                }
            } else {
                $inserted++;
            }

            $rows[] = $this->encode($row);
        }

        $this->upsert($rows);

        return new BatchResult($inserted, $updated, $skipped, $compared, $changed, $above, $diffRows, $errors);
    }

    /**
     * The records of one SKU in the batch, merged in file order; the SKU is partial only when all its records are.
     *
     * @param  list<CatalogRecord>  $records
     * @return array<string, array{fields: array<string, mixed>, partial: bool, line: int}>
     */
    private function collapse(array $records): array
    {
        $merged = [];

        foreach ($records as $record) {
            $sku = $record->supplierSku;
            $merged[$sku] ??= ['fields' => [], 'partial' => true, 'line' => $record->sourceLine];
            $merged[$sku]['fields'] = $this->mergeFields($merged[$sku]['fields'], $record->fields);

            if (! $record->partial) {
                $merged[$sku]['partial'] = false;
            }
        }

        return $merged;
    }

    /**
     * @param  array<string, mixed>  $base
     * @param  array<string, mixed>  $fields
     * @return array<string, mixed>
     */
    private function mergeFields(array $base, array $fields): array
    {
        foreach ($fields as $column => $value) {
            if ($value === null) {
                continue;
            }

            $base[$column] = $column === 'raw_attributes' && is_array($value) && is_array($base[$column] ?? null)
                ? array_merge($base[$column], $value)
                : $value;
        }

        return $base;
    }

    /**
     * @param  list<string>  $skus
     * @return array<string, array<string, mixed>>
     */
    private function existing(string $tenantId, string $supplierId, array $skus): array
    {
        $found = [];

        foreach (array_chunk(array_map('strval', $skus), 1000) as $chunk) {
            $rows = DB::table(self::TABLE)->where('tenant_id', $tenantId)->where('supplier_id', $supplierId)->whereIn('supplier_sku', $chunk)->get();

            foreach ($rows as $row) {
                $values = (array) $row;

                foreach (self::JSON_COLUMNS as $column) {
                    $values[$column] = isset($values[$column]) && is_string($values[$column]) ? json_decode($values[$column], true) : ($values[$column] ?? null);
                }

                $found[(string) $values['supplier_sku']] = $values;
            }
        }

        return $found;
    }

    /**
     * @return array<string, mixed>
     */
    private function blank(string $tenantId, string $supplierId, string $sku, string $now, string $currency): array
    {
        return [
            'id' => (string) Str::uuid7(), 'tenant_id' => $tenantId, 'supplier_id' => $supplierId, 'supplier_sku' => $sku,
            'import_id' => null, 'manufacturer_code' => null, 'mpn_key' => null, 'manufacturer_name' => null, 'ean_gtin' => null,
            'etim_class_code' => null, 'etim_version' => null, 'etim_features' => null, 'merchandise_group_code' => null,
            'short_description' => null, 'long_description' => null, 'unit_of_measure' => null, 'price_unit_multiplier' => 1,
            'list_price' => 0.0, 'net_price_cached' => 0.0, 'is_net_price' => false, 'currency' => $currency, 'vat_rate' => null,
            'discount_family_code' => null, 'applied_discount_1' => 0.0, 'applied_discount_2' => 0.0, 'applied_discount_3' => 0.0, 'moq' => 1.0, 'order_multiple' => 1.0, 'lead_time_days' => null, 'availability_status' => null,
            'stock_quantity_supplier' => null, 'image_urls' => null, 'datasheet_urls' => null, 'raw_attributes' => null,
            'valid_from' => null, 'valid_until' => null, 'last_imported_at' => null, 'promoted_product_id' => null,
            'created_at' => $now, 'updated_at' => $now, 'deleted_at' => null,
        ];
    }

    /**
     * Whether any of the scalar columns the line states differs from what is stored (numbers compare by value, texts as they are).
     *
     * @param  array<string, mixed>  $stored
     * @param  array<string, mixed>  $row
     * @param  list<string|int>  $columns
     */
    private function differs(array $stored, array $row, array $columns): bool
    {
        foreach ($columns as $column) {
            if (! array_key_exists($column, $stored) || ! array_key_exists($column, $row) || is_array($row[$column]) || is_array($stored[$column])) {
                continue;
            }

            $old = $stored[$column];
            $new = $row[$column];

            if (is_numeric($old) && is_numeric($new) ? abs((float) $old - (float) $new) >= 0.00005 : (string) $old !== (string) $new) {
                return true;
            }
        }

        return false;
    }

    /**
     * @param  array<string, mixed>  $row
     * @param  array<string, mixed>  $fields
     * @return array<string, mixed>
     */
    private function overlay(array $row, array $fields): array
    {
        foreach ($fields as $column => $value) {
            if (in_array($column, self::INLINE_PRICING, true) || $value === null || ! array_key_exists($column, $row) || in_array($column, ['id', 'tenant_id', 'supplier_id', 'supplier_sku', 'created_at', 'promoted_product_id'], true)) {
                continue;
            }

            $row[$column] = $column === 'raw_attributes' && is_array($value) && is_array($row[$column])
                ? array_merge($row[$column], $value)
                : $value;
        }

        return $row;
    }

    /**
     * @param  array<string, mixed>  $row
     * @return array<string, mixed>
     */
    private function normalize(array $row): array
    {
        $row['short_description'] = TextNormalizer::text($row['short_description'] === null ? null : (string) $row['short_description'], 500);
        $row['manufacturer_code'] = TextNormalizer::text($row['manufacturer_code'] === null ? null : (string) $row['manufacturer_code'], 80);
        $row['mpn_key'] = TextNormalizer::mpnKey($row['manufacturer_code']);
        $row['price_unit_multiplier'] = TextNormalizer::priceUnit($row['price_unit_multiplier']);
        $row['moq'] = (float) $row['moq'] > 0 ? (float) $row['moq'] : 1.0;
        $row['order_multiple'] = (float) $row['order_multiple'] > 0 ? (float) $row['order_multiple'] : 1.0;
        $row['currency'] = strtoupper(substr((string) $row['currency'], 0, 3));
        $row['list_price'] = round((float) $row['list_price'], 4);

        $gtin = Gtin::normalize($row['ean_gtin'] === null ? null : (string) $row['ean_gtin']);

        if ($gtin !== null && ! Gtin::isValid($gtin)) {
            $row['raw_attributes'] = array_merge(is_array($row['raw_attributes']) ? $row['raw_attributes'] : [], ['invalid_gtin' => (string) $row['ean_gtin']]);
            $gtin = null;
        }

        $row['ean_gtin'] = $gtin;

        return $row;
    }

    /**
     * @param  array<string, mixed>  $fields
     */
    private function hasInline(array $fields): bool
    {
        foreach (self::INLINE_PRICING as $column) {
            if (isset($fields[$column])) {
                return true;
            }
        }

        return false;
    }

    /**
     * @param  array<string, mixed>  $fields
     */
    private function touchesPricing(array $fields): bool
    {
        foreach (['list_price', 'is_net_price', 'price_unit_multiplier', 'discount_family_code', 'merchandise_group_code', 'manufacturer_name'] as $column) {
            if (isset($fields[$column])) {
                return true;
            }
        }

        return false;
    }

    /**
     * Marks the article as carrying its own price terms, so a later re-pricing with the discount matrix leaves it alone.
     *
     * @return array<string, mixed>|null
     */
    private function flagInline(mixed $attributes, bool $inline): ?array
    {
        $attributes = is_array($attributes) ? $attributes : [];

        if ($inline) {
            $attributes['inline_pricing'] = true;
        } else {
            unset($attributes['inline_pricing']);
        }

        return $attributes === [] ? null : $attributes;
    }

    /**
     * @param  array<string, mixed>  $fields
     * @param  array<string, mixed>  $row
     */
    private function rule(array $fields, array $row, DiscountResolver $resolver, string $today): ?DiscountRule
    {
        if (isset($fields['discount_1']) || isset($fields['discount_2']) || isset($fields['discount_3']) || isset($fields['net_price'])) {
            return new DiscountRule(
                (float) ($fields['discount_1'] ?? 0),
                (float) ($fields['discount_2'] ?? 0),
                (float) ($fields['discount_3'] ?? 0),
                isset($fields['net_price']) ? (float) $fields['net_price'] : null,
            );
        }

        $brand = is_array($row['raw_attributes']) ? ($row['raw_attributes']['brand_code'] ?? null) : null;

        return $resolver->resolve(
            $row['discount_family_code'] === null ? null : (string) $row['discount_family_code'],
            [is_string($brand) ? $brand : null, $row['manufacturer_name'] === null ? null : (string) $row['manufacturer_name']],
            $row['merchandise_group_code'] === null ? null : (string) $row['merchandise_group_code'],
            $today,
        );
    }

    /**
     * @param  array<string, mixed>  $row
     * @return array<string, mixed>
     */
    private function encode(array $row): array
    {
        foreach (self::JSON_COLUMNS as $column) {
            $row[$column] = is_array($row[$column]) && $row[$column] !== [] ? json_encode($row[$column], JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES) : null;
        }

        $row['is_net_price'] = (bool) $row['is_net_price'];

        foreach (['valid_from', 'valid_until'] as $column) {
            $row[$column] = $row[$column] === null || $row[$column] === '' ? null : substr((string) $row[$column], 0, 10);
        }

        return $row;
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function upsert(array $rows): void
    {
        if ($rows === []) {
            return;
        }

        $columns = array_keys($rows[0]);
        $perStatement = max(1, intdiv(self::MAX_BINDINGS, count($columns)));
        $update = array_values(array_intersect(self::CONTENT_COLUMNS, $columns));

        foreach (array_chunk($rows, $perStatement) as $chunk) {
            DB::table(self::TABLE)->upsert($chunk, ['tenant_id', 'supplier_id', 'supplier_sku'], $update);
        }
    }
}
