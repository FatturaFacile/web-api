<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\Product;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;
use Modules\Pricing\Models\MarginPolicy;

/**
 * The minimum margin that applies to a product, from the most specific level to the least:
 * line / product override (price list item, then product policy), product category policy, price list default, company default (global margin
 * policy of the pricing module) and, last, the system default of the configuration.
 */
final class MarginThresholdResolver
{
    public const string LINE_OVERRIDE = 'LINE_OVERRIDE';

    public const string PRODUCT_POLICY = 'PRODUCT_POLICY';

    public const string CATEGORY_POLICY = 'CATEGORY_POLICY';

    public const string PRICE_LIST = 'PRICE_LIST';

    public const string TENANT_DEFAULT = 'TENANT_DEFAULT';

    public const string SYSTEM_DEFAULT = 'SYSTEM_DEFAULT';

    /**
     * @return array{percent: string, source: string}
     */
    public function resolve(?CurrencyPriceList $priceList, ?Product $product, ?CurrencyPriceListItem $item = null): array
    {
        if ($item !== null && $item->min_margin_override_pct !== null) {
            return $this->result((string) $item->min_margin_override_pct, self::LINE_OVERRIDE);
        }

        if ($product !== null) {
            $productPolicy = $this->policy(MarginPolicy::Product, (string) $product->id);

            if ($productPolicy !== null) {
                return $this->result((string) $productPolicy->min_margin_percent, self::PRODUCT_POLICY);
            }

            $categoryPolicy = $product->category_id === null ? null : $this->policy(MarginPolicy::Category, (string) $product->category_id);

            if ($categoryPolicy !== null) {
                return $this->result((string) $categoryPolicy->min_margin_percent, self::CATEGORY_POLICY);
            }
        }

        if ($priceList !== null && $priceList->min_margin_percentage !== null) {
            return $this->result((string) $priceList->min_margin_percentage, self::PRICE_LIST);
        }

        $global = $this->policy(MarginPolicy::Global, null);

        if ($global !== null) {
            return $this->result((string) $global->min_margin_percent, self::TENANT_DEFAULT);
        }

        return $this->result((string) config('fx_pricing.default_min_margin_percentage', '10.0000'), self::SYSTEM_DEFAULT);
    }

    private function policy(string $scope, ?string $scopeId): ?MarginPolicy
    {
        return MarginPolicy::query()
            ->where('scope', $scope)
            ->when($scopeId !== null, static fn ($query) => $query->where('scope_id', $scopeId))
            ->first();
    }

    /**
     * @return array{percent: string, source: string}
     */
    private function result(string $percent, string $source): array
    {
        return ['percent' => Decimal::of($percent, 4), 'source' => $source];
    }
}
