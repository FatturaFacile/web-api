<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Handlers;

use App\Models\Product;
use Illuminate\Support\Collection;
use Modules\Invoicing\Models\SalesPriceList;
use Modules\Invoicing\Models\SalesPriceListItem;
use Modules\MultiBranch\Application\Contracts\PriceCurrencyConverter;
use Modules\MultiBranch\Application\Queries\ResolveGeographicPriceQuery;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Domain\Services\GeoPriceCalculator;
use Modules\MultiBranch\Domain\Services\GeoZoneMatcher;
use Modules\MultiBranch\Domain\ValueObjects\ResolvedPrice;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\GeographicPriceListItemOverride;
use Modules\MultiBranch\Models\GeographicRegionalPriceList;

/**
 * Resolves the geographic price list that applies to a sale (destination zone and / or emitting branch, validity window, priority, then specificity) and
 * computes the final unit price: the specific item price of the list, else the base price list price adjusted by the regional markup / discount, converted to
 * the currency of the list; plus the transport zone surcharge. A list that cannot price the product is skipped for the next one.
 */
final class ResolveGeographicPriceHandler
{
    public function __construct(private readonly PriceCurrencyConverter $converter) {}

    /**
     * @throws MultiBranchRuleViolation
     */
    public function handle(ResolveGeographicPriceQuery $query): ResolvedPrice
    {
        if (! Product::query()->whereKey($query->productId)->exists()) {
            throw MultiBranchRuleViolation::because('product_not_found', [], 404);
        }

        $lists = $this->candidates($query);

        if ($lists->isEmpty()) {
            throw MultiBranchRuleViolation::because('price_list_not_found', [], 404);
        }

        $weight = $query->weightKg ?? $this->productWeight($query->productId) * $query->quantity;

        foreach ($lists as $list) {
            $price = $this->price($list, $query, $weight);

            if ($price !== null) {
                return $price;
            }
        }

        throw MultiBranchRuleViolation::because('price_not_found', [], 404);
    }

    /**
     * @return Collection<int, GeographicRegionalPriceList>
     */
    private function candidates(ResolveGeographicPriceQuery $query): Collection
    {
        $destination = [
            'country' => $query->country,
            'canton' => $query->canton,
            'region' => $query->region,
            'province' => $query->province,
            'branch_id' => $query->branchId,
        ];

        $lists = GeographicRegionalPriceList::query()
            ->where('is_active', true)
            ->when($query->priceListId !== null, static fn ($builder) => $builder->whereKey($query->priceListId))
            ->where(static fn ($builder) => $builder->whereNull('valid_from')->orWhereDate('valid_from', '<=', $query->date))
            ->where(static fn ($builder) => $builder->whereNull('valid_to')->orWhereDate('valid_to', '>=', $query->date))
            ->get();

        // An explicit list is taken as it is; otherwise the lists whose zone matches the destination or the branch, best first.
        $matching = $lists
            ->map(static fn (GeographicRegionalPriceList $list): array => ['list' => $list, 'score' => $query->priceListId !== null ? 0 : GeoZoneMatcher::specificity($list->region_canton_or_branch_list, $destination)])
            ->filter(static fn (array $row): bool => $row['score'] !== null)
            ->sort(static fn (array $a, array $b): int => [$a['list']->priority, $b['score'], $a['list']->code] <=> [$b['list']->priority, $a['score'], $b['list']->code])
            ->pluck('list')
            ->values();

        if ($matching->isNotEmpty() || $query->branchId === null || $query->priceListId !== null) {
            return $matching;
        }

        // Nothing matches: the default geographic price list of the emitting branch.
        $default = CompanyBranchLocation::query()->find($query->branchId)?->default_geo_price_list_id;

        return $default === null ? $matching : $lists->where('id', $default)->values();
    }

    private function price(GeographicRegionalPriceList $list, ResolveGeographicPriceQuery $query, float $weight): ?ResolvedPrice
    {
        $currency = strtoupper($query->currency ?? $list->currency_code);
        $override = GeographicPriceListItemOverride::query()
            ->where('geo_price_list_id', $list->id)
            ->where('product_id', $query->productId)
            ->where('min_quantity', '<=', $query->quantity)
            ->orderByDesc('min_quantity')
            ->first();

        $overridePrice = $override === null ? null : $this->convert($override->override_unit_price, $list->currency_code, $currency, $query->date);
        $basePrice = $overridePrice === null ? $this->basePrice($list, $query, $currency) : null;

        if ($overridePrice === null && $basePrice === null) {
            return null;
        }

        return GeoPriceCalculator::compute(
            priceListId: (string) $list->id,
            priceListCode: $list->code,
            currency: $currency,
            itemOverridePrice: $overridePrice,
            basePrice: $basePrice,
            markupPct: $list->regional_markup_or_discount_pct,
            surchargeType: $list->transport_zone_surcharge_type,
            surchargeValue: $this->convertSurcharge($list, $currency, $query->date),
            weightTiers: $this->tiers($list, $currency, $query->date),
            quantity: $query->quantity,
            totalWeightKg: $weight,
        );
    }

    private function basePrice(GeographicRegionalPriceList $list, ResolveGeographicPriceQuery $query, string $currency): ?float
    {
        if ($list->base_price_list_id === null) {
            $product = Product::query()->find($query->productId);

            return $product === null || (float) $product->sale_price <= 0 ? null : $this->convert((float) $product->sale_price, $list->currency_code, $currency, $query->date);
        }

        $base = SalesPriceList::query()->find($list->base_price_list_id);

        if ($base === null) {
            return null;
        }

        $item = SalesPriceListItem::query()
            ->where('price_list_id', $base->id)
            ->where('product_id', $query->productId)
            ->where('min_quantity', '<=', $query->quantity)
            ->where(static fn ($builder) => $builder->whereNull('valid_from')->orWhereDate('valid_from', '<=', $query->date))
            ->where(static fn ($builder) => $builder->whereNull('valid_to')->orWhereDate('valid_to', '>=', $query->date))
            ->orderByDesc('min_quantity')
            ->first();

        return $item === null ? null : $this->convert((float) $item->price, (string) ($base->currency ?? $list->currency_code), $currency, $query->date);
    }

    private function convertSurcharge(GeographicRegionalPriceList $list, string $currency, string $date): float
    {
        // A percentage has no currency; a fixed amount is stated in the currency of the list.
        return $list->transport_zone_surcharge_type->value === 'Percentage'
            ? $list->transport_zone_surcharge_value
            : $this->convert($list->transport_zone_surcharge_value, $list->currency_code, $currency, $date);
    }

    /**
     * @return list<array{up_to_kg: float|int|string|null, amount: float|int|string}>
     */
    private function tiers(GeographicRegionalPriceList $list, string $currency, string $date): array
    {
        $tiers = [];

        foreach ($list->transport_zone_weight_tiers ?? [] as $tier) {
            $tiers[] = ['up_to_kg' => $tier['up_to_kg'] ?? null, 'amount' => $this->convert((float) $tier['amount'], $list->currency_code, $currency, $date)];
        }

        usort($tiers, static fn (array $a, array $b): int => ($a['up_to_kg'] === null ? PHP_FLOAT_MAX : (float) $a['up_to_kg']) <=> ($b['up_to_kg'] === null ? PHP_FLOAT_MAX : (float) $b['up_to_kg']));

        return $tiers;
    }

    private function convert(float $amount, string $from, string $to, string $date): float
    {
        return $this->converter->convert($amount, $from, $to, $date);
    }

    private function productWeight(string $productId): float
    {
        $product = Product::query()->find($productId);

        return (float) ($product->gross_weight_kg ?? $product->net_weight_kg ?? 0);
    }
}
