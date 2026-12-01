<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use Carbon\CarbonInterface;
use Illuminate\Support\Str;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;

/**
 * Finds the currency price list that applies to a sales document: the list the document points to when it is a currency price list of the
 * company, else the active list valid on the document date whose target currency is the document currency (the one valid from the latest date).
 */
final class PriceListLocator
{
    public function forDocument(?string $priceListId, string $currency, ?CarbonInterface $on = null): ?CurrencyPriceList
    {
        $on ??= now();
        $currency = strtoupper($currency);

        if ($priceListId !== null && Str::isUuid($priceListId)) {
            // A document points to the standard price list the pegged prices are published to (or, from the API, to the pegged list itself).
            $explicit = CurrencyPriceList::query()->where(static fn ($query) => $query->whereKey($priceListId)->orWhere('published_price_list_id', $priceListId))->first();

            if ($explicit !== null) {
                return $explicit;
            }
        }

        return CurrencyPriceList::query()
            ->where('is_active', true)
            ->where('target_currency', $currency)
            ->where(static fn ($query) => $query->whereNull('valid_from')->orWhere('valid_from', '<=', $on->toDateString()))
            ->where(static fn ($query) => $query->whereNull('valid_to')->orWhere('valid_to', '>=', $on->toDateString()))
            ->orderByDesc('valid_from')
            ->orderByDesc('created_at')
            ->first();
    }
}
