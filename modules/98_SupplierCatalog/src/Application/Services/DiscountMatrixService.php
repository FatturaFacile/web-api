<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SupplierCatalog\Domain\Services\DiscountResolver;
use Modules\SupplierCatalog\Domain\Services\PriceCalculator;

/**
 * Discount rules of a supplier: loading them for the price engine, importing a METEL discount family file and re-pricing the stored
 * articles of a supplier after the rules changed.
 */
final class DiscountMatrixService
{
    public function resolverFor(string $tenantId, string $supplierId): DiscountResolver
    {
        $rows = DB::table('supplier_discount_matrices')
            ->where('tenant_id', $tenantId)
            ->where('supplier_id', $supplierId)
            ->whereNull('deleted_at')
            ->where('is_active', true)
            ->get(['rule_type', 'code', 'discount_1', 'discount_2', 'discount_3', 'net_override_price', 'multiplier_override', 'valid_from', 'valid_until']);

        return new DiscountResolver($rows);
    }

    /**
     * Stores the rules of a parsed METEL discount family file: a rule with the same family and start date is updated, every other one inserted.
     *
     * @param  iterable<int, array{rule_type: string, code: string, description: string|null, discount_1: float, discount_2: float, discount_3: float, valid_from: string|null}>  $rules
     * @return array{inserted: int, updated: int}
     */
    public function importRules(string $tenantId, string $supplierId, ?string $importId, string $source, iterable $rules): array
    {
        $existing = [];

        foreach (DB::table('supplier_discount_matrices')->where('tenant_id', $tenantId)->where('supplier_id', $supplierId)->whereNull('deleted_at')->select(['id', 'rule_type', 'code', 'valid_from'])->lazyById(2000) as $row) {
            $existing[$this->key((string) $row->rule_type, (string) $row->code, $row->valid_from === null ? null : substr((string) $row->valid_from, 0, 10))] = (string) $row->id;
        }

        $now = now()->format('Y-m-d H:i:s');
        $inserted = $updated = 0;
        $batch = [];

        foreach ($rules as $rule) {
            $key = $this->key($rule['rule_type'], $rule['code'], $rule['valid_from']);
            $values = [
                'description' => $rule['description'],
                'discount_1' => $rule['discount_1'],
                'discount_2' => $rule['discount_2'],
                'discount_3' => $rule['discount_3'],
                'source' => $source,
                'import_id' => $importId,
                'is_active' => true,
                'updated_at' => $now,
            ];

            if (isset($existing[$key])) {
                DB::table('supplier_discount_matrices')->where('id', $existing[$key])->update($values);
                $updated++;

                continue;
            }

            $id = (string) Str::uuid7();
            $existing[$key] = $id;
            $batch[] = $values + [
                'id' => $id, 'tenant_id' => $tenantId, 'supplier_id' => $supplierId, 'rule_type' => $rule['rule_type'], 'code' => $rule['code'],
                'net_override_price' => null, 'multiplier_override' => null, 'valid_from' => $rule['valid_from'], 'valid_until' => null,
                'created_at' => $now, 'deleted_at' => null,
            ];
            $inserted++;

            if (count($batch) >= 1000) {
                DB::table('supplier_discount_matrices')->insert($batch);
                $batch = [];
            }
        }

        if ($batch !== []) {
            DB::table('supplier_discount_matrices')->insert($batch);
        }

        return ['inserted' => $inserted, 'updated' => $updated];
    }

    /**
     * Prices the stored articles of a supplier again with the current rules. Articles that carry their own terms from the file
     * (raw_attributes.inline_pricing) keep them. Returns the number of articles whose net price changed.
     */
    public function reprice(string $tenantId, string $supplierId): int
    {
        $resolver = $this->resolverFor($tenantId, $supplierId);
        $today = now()->toDateString();
        $changed = 0;

        DB::table('external_catalog_items')
            ->where('tenant_id', $tenantId)
            ->where('supplier_id', $supplierId)
            ->whereNull('deleted_at')
            ->select(['id', 'list_price', 'price_unit_multiplier', 'is_net_price', 'net_price_cached', 'discount_family_code', 'merchandise_group_code', 'manufacturer_name', 'raw_attributes'])
            ->chunkById(2000, function ($items) use ($resolver, $today, &$changed): void {
                DB::transaction(function () use ($items, $resolver, $today, &$changed): void {
                    foreach ($items as $item) {
                        $attributes = is_string($item->raw_attributes) ? (array) json_decode($item->raw_attributes, true) : [];

                        if (($attributes['inline_pricing'] ?? false) === true) {
                            continue;
                        }

                        $brand = $attributes['brand_code'] ?? null;
                        $rule = $resolver->resolve($item->discount_family_code, [is_string($brand) ? $brand : null, $item->manufacturer_name], $item->merchandise_group_code, $today);
                        $multiplier = $rule->multiplierOverride ?? (int) $item->price_unit_multiplier;
                        $net = PriceCalculator::net((float) $item->list_price, $multiplier, (bool) $item->is_net_price, $rule);
                        $chain = $rule === null || $rule->netOverridePrice !== null || $item->is_net_price ? [0.0, 0.0, 0.0] : $rule->chain();

                        DB::table('external_catalog_items')->where('id', $item->id)->update([
                            'net_price_cached' => $net,
                            'price_unit_multiplier' => $multiplier,
                            'applied_discount_1' => $chain[0],
                            'applied_discount_2' => $chain[1],
                            'applied_discount_3' => $chain[2],
                            'updated_at' => now()->format('Y-m-d H:i:s'),
                        ]);

                        if (abs($net - (float) $item->net_price_cached) >= 0.00005) {
                            $changed++;
                        }
                    }
                });
            });

        return $changed;
    }

    private function key(string $type, string $code, ?string $validFrom): string
    {
        return $type.'|'.mb_strtoupper($code).'|'.($validFrom ?? '');
    }
}
