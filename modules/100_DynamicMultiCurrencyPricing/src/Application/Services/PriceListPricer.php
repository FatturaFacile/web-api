<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\PriceListItem;
use App\Models\Product;
use Carbon\CarbonInterface;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PegSourceType;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\CommercialRoundingEngine;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\PriceCalculator;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\RoundingSpec;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;

/**
 * Prices a product in a currency price list: the base amount (the price in the base price list, or the purchase / standard cost converted into the
 * base currency), converted at the pegged FX rate, marked up, and rounded by the rounding profile.
 */
final class PriceListPricer
{
    public function __construct(
        private readonly PurchaseCostResolver $costs,
        private readonly FxSpotRateProvider $rates,
        private readonly PriceCalculator $calculator,
        private readonly CommercialRoundingEngine $engine,
    ) {}

    /**
     * The amount a product is priced from, in the base currency of the list; null when the product has no base (not in the base price list,
     * no cost, or no recent rate to bring the cost to the base currency).
     */
    public function baseAmount(CurrencyPriceList $list, Product $product, ?CarbonInterface $on = null): ?string
    {
        if ($list->peg_source_type === PegSourceType::BASE_PRICE_LIST) {
            if ($list->base_price_list_id === null) {
                return null;
            }

            $price = PriceListItem::query()
                ->where('price_list_id', $list->base_price_list_id)
                ->where('product_id', $product->id)
                ->orderBy('min_quantity')
                ->value('price');

            return $price !== null && Decimal::isPositive((string) $price) ? Decimal::of((string) $price, 4) : null;
        }

        $cost = $this->costs->resolve($product, $list->peg_source_type);

        if ($cost === null) {
            return null;
        }

        if ($cost['currency'] === $list->base_currency->value) {
            return $cost['cost'];
        }

        $rate = $this->rates->freshSpot($cost['currency'], $list->base_currency->value, null, $on);

        return $rate === null ? null : Decimal::round($this->calculator->convert($cost['cost'], $rate->rate), 4);
    }

    /**
     * @return array{base: string, raw: string, price: string}|null null when the product has no base amount
     */
    public function price(CurrencyPriceList $list, Product $product, string $fxRate, RoundingSpec $spec, ?CarbonInterface $on = null): ?array
    {
        $base = $this->baseAmount($list, $product, $on);

        if ($base === null) {
            return null;
        }

        $raw = $this->calculator->rawPrice($base, $fxRate, (string) $list->markup_percentage);

        return ['base' => $base, 'raw' => Decimal::round($raw, 4), 'price' => Decimal::of($this->engine->round($raw, $spec), 4)];
    }
}
