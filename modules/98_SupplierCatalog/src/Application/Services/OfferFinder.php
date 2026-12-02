<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Modules\SupplierCatalog\Domain\Services\Gtin;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;

/**
 * Finds the offers of every supplier for one material. The match is the EAN / GTIN first (all zero-padded spellings); an article without a
 * known GTIN falls back to the normalized manufacturer part number, narrowed by the manufacturer name when both sides have one.
 * Discontinued, expired and not yet valid articles are not offers. Each supplier contributes its cheapest offer, priced in the base currency.
 */
final class OfferFinder
{
    /**
     * @param  array{item_id?: string|null, ean_gtin?: string|null, manufacturer_code?: string|null, manufacturer_name?: string|null}  $identity
     * @return array{offers: list<array<string, mixed>>, warnings: list<string>, identity: array{ean_gtin: string|null, manufacturer_code: string|null, manufacturer_name: string|null}}
     */
    public function find(string $tenantId, array $identity, string $baseCurrency, CurrencyRates $rates): array
    {
        $identity = $this->resolve($tenantId, $identity);
        $variants = Gtin::variants($identity['ean_gtin']);
        $mpnKey = TextNormalizer::mpnKey($identity['manufacturer_code']);
        $rows = collect();

        if ($variants !== []) {
            $rows = $this->base($tenantId)->whereIn('i.ean_gtin', $variants)->limit((int) config('supplier_catalog.max_offers_per_line', 100))->get();
        }

        if ($rows->isEmpty() && $mpnKey !== null) {
            $rows = $this->base($tenantId)->where('i.mpn_key', $mpnKey)->limit((int) config('supplier_catalog.max_offers_per_line', 100))->get();
            $name = $identity['manufacturer_name'] === null ? null : mb_strtolower($identity['manufacturer_name']);

            if ($name !== null) {
                $rows = $rows->filter(static fn (object $row): bool => $row->manufacturer_name === null || str_contains(mb_strtolower((string) $row->manufacturer_name), $name) || str_contains($name, mb_strtolower((string) $row->manufacturer_name)))->values();
            }
        }

        $offers = [];
        $warnings = [];

        foreach ($rows as $row) {
            $rate = $rates->rate((string) $row->currency, $baseCurrency);

            if ($rate === null) {
                $warnings[] = 'rate_missing:'.$row->currency;

                continue;
            }

            $unitList = (float) $row->list_price / max(1, (int) $row->price_unit_multiplier);
            $offer = [
                'item_id' => (string) $row->id,
                'supplier_id' => (string) $row->supplier_id,
                'supplier_name' => (string) $row->company_name,
                'supplier_status' => (string) $row->supplier_status,
                'supplier_sku' => (string) $row->supplier_sku,
                'manufacturer_code' => $row->manufacturer_code,
                'ean_gtin' => $row->ean_gtin,
                'description' => $row->short_description,
                'currency' => (string) $row->currency,
                'base_currency' => $baseCurrency,
                'exchange_rate' => $rate,
                'net_unit' => round((float) $row->net_price_cached * $rate, 4),
                'list_unit' => round($unitList * $rate, 4),
                'net_unit_original' => (float) $row->net_price_cached,
                'list_unit_original' => round($unitList, 4),
                'discounts' => [(float) $row->applied_discount_1, (float) $row->applied_discount_2, (float) $row->applied_discount_3],
                'moq' => (float) $row->moq,
                'order_multiple' => (float) $row->order_multiple,
                'lead_time_days' => $row->lead_time_days === null ? null : (int) $row->lead_time_days,
            ];

            $key = (string) $row->supplier_id;

            if (! isset($offers[$key]) || $offer['net_unit'] < $offers[$key]['net_unit']) {
                $offers[$key] = $offer;
            }
        }

        $sorted = array_values($offers);
        usort($sorted, static fn (array $a, array $b): int => $a['net_unit'] <=> $b['net_unit']);

        return ['offers' => $sorted, 'warnings' => array_values(array_unique($warnings)), 'identity' => $identity];
    }

    private function base(string $tenantId): Builder
    {
        $today = now()->toDateString();

        return DB::table('external_catalog_items as i')
            ->join('suppliers as s', 's.id', '=', 'i.supplier_id')
            ->where('i.tenant_id', $tenantId)
            ->whereNull('i.deleted_at')
            ->whereNull('s.deleted_at')
            ->where(static fn (Builder $query) => $query->whereNull('i.valid_from')->orWhere('i.valid_from', '<=', $today))
            ->where(static fn (Builder $query) => $query->whereNull('i.valid_until')->orWhere('i.valid_until', '>=', $today))
            ->where(static fn (Builder $query) => $query->whereNull('i.availability_status')->orWhere('i.availability_status', '!=', 'discontinued'))
            ->select(['i.id', 'i.supplier_id', 's.company_name', 's.status as supplier_status', 'i.supplier_sku', 'i.manufacturer_code', 'i.manufacturer_name', 'i.ean_gtin', 'i.short_description', 'i.currency', 'i.price_unit_multiplier', 'i.list_price', 'i.net_price_cached', 'i.applied_discount_1', 'i.applied_discount_2', 'i.applied_discount_3', 'i.moq', 'i.order_multiple', 'i.lead_time_days']);
    }

    /**
     * An item id supplies the identity the caller left out.
     *
     * @param  array{item_id?: string|null, ean_gtin?: string|null, manufacturer_code?: string|null, manufacturer_name?: string|null}  $identity
     * @return array{ean_gtin: string|null, manufacturer_code: string|null, manufacturer_name: string|null}
     */
    private function resolve(string $tenantId, array $identity): array
    {
        $ean = $identity['ean_gtin'] ?? null;
        $code = $identity['manufacturer_code'] ?? null;
        $name = $identity['manufacturer_name'] ?? null;

        if (! empty($identity['item_id'])) {
            $item = DB::table('external_catalog_items')->where('tenant_id', $tenantId)->where('id', $identity['item_id'])->first(['ean_gtin', 'manufacturer_code', 'manufacturer_name']);

            if ($item !== null) {
                $ean = $ean ?: $item->ean_gtin;
                $code = $code ?: $item->manufacturer_code;
                $name = $name ?: $item->manufacturer_name;
            }
        }

        return ['ean_gtin' => $ean ?: null, 'manufacturer_code' => $code ?: null, 'manufacturer_name' => $name ?: null];
    }
}
