<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\PriceListItem;
use App\Models\Product;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PegSourceType;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;

/**
 * Items of a currency price list: the generation from the base list or the cost, the inline edit that turns a price into a manual override, the
 * reset of an override back to the calculated price, and the live margin of every item at today's spot rate.
 */
final class CurrencyPriceListItemService
{
    /** Products priced in one generation run (a larger catalog is generated in several runs by product id). */
    private const int GENERATION_LIMIT = 5000;

    public function __construct(
        private readonly PriceListPricer $pricer,
        private readonly RoundingProfileService $profiles,
        private readonly MarginProtectionGuardService $guard,
        private readonly PriceListPublisher $publisher,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  `search`, `overrides_only`
     * @return LengthAwarePaginator<int, CurrencyPriceListItem>
     */
    public function paginate(CurrencyPriceList $list, array $filters, int $perPage): LengthAwarePaginator
    {
        return CurrencyPriceListItem::query()
            ->with('product')
            ->where('currency_price_list_id', $list->id)
            ->when(! empty($filters['overrides_only']), static fn ($query) => $query->where('is_manual_override', true))
            ->when(! empty($filters['search']), static function ($query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->whereHas('product', static fn ($product) => $product->where(static fn ($inner) => $inner->whereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(sku) LIKE ?', [$term])));
            })
            ->orderBy('created_at')
            ->paginate($perPage);
    }

    public function find(CurrencyPriceList $list, string $itemId): CurrencyPriceListItem
    {
        return CurrencyPriceListItem::query()->with('product')->where('currency_price_list_id', $list->id)->findOrFail($itemId);
    }

    /**
     * Live margin of an item at today's spot rate (the cost converted into the currency of the list), for the grid.
     *
     * @return array<string, mixed>
     */
    public function margin(CurrencyPriceList $list, CurrencyPriceListItem $item): array
    {
        return $this->guard->evaluateLine(
            $item->product,
            $list->target_currency->value,
            (string) $item->unit_price,
            '0',
            (string) $list->id,
        )->toArray();
    }

    /**
     * Price the products of the list: the given ones, else every product of the base price list (or, for a cost based list, every active product
     * with a cost). Manual overrides are kept unless `$overwriteOverrides`.
     *
     * @param  list<string>|null  $productIds
     * @return array{created: int, updated: int, skipped_overrides: int, without_base: int}
     */
    public function generate(CurrencyPriceList $list, ?array $productIds = null, bool $overwriteOverrides = false): array
    {
        $spec = $this->profiles->specFor($list);
        $rate = (string) $list->pegged_fx_rate;
        $summary = ['created' => 0, 'updated' => 0, 'skipped_overrides' => 0, 'without_base' => 0];

        $products = Product::query()
            ->where('is_active', true)
            ->when($productIds !== null, static fn ($query) => $query->whereIn('id', $productIds))
            ->when($productIds === null && $list->peg_source_type === PegSourceType::BASE_PRICE_LIST, static fn ($query) => $query->whereIn('id', PriceListItem::query()->where('price_list_id', $list->base_price_list_id)->select('product_id')))
            ->limit(self::GENERATION_LIMIT)
            ->get();

        DB::transaction(function () use ($list, $products, $spec, $rate, $overwriteOverrides, &$summary): void {
            foreach ($products as $product) {
                $priced = $this->pricer->price($list, $product, $rate, $spec);

                if ($priced === null) {
                    $summary['without_base']++;

                    continue;
                }

                $item = CurrencyPriceListItem::withTrashed()->where('currency_price_list_id', $list->id)->where('product_id', $product->id)->first();

                if ($item !== null && $item->trashed()) {
                    $item->restore();
                }

                if ($item !== null && $item->is_manual_override && ! $overwriteOverrides) {
                    $item->update(['calculated_raw_price' => $priced['raw'], 'last_synced_fx_rate' => $rate, 'last_synced_at' => now()]);
                    $summary['skipped_overrides']++;

                    continue;
                }

                $values = [
                    'unit_price' => $priced['price'],
                    'calculated_raw_price' => $priced['raw'],
                    'is_manual_override' => false,
                    'last_synced_fx_rate' => $rate,
                    'last_synced_at' => now(),
                ];

                if ($item === null) {
                    CurrencyPriceListItem::query()->create($values + ['currency_price_list_id' => $list->id, 'product_id' => $product->id]);
                    $summary['created']++;
                } else {
                    $item->update($values);
                    $summary['updated']++;
                }
            }
        });

        $this->publisher->sync($list);

        return $summary;
    }

    /**
     * Inline edit: a changed price is a manual override (kept out of the automatic repricing); the minimum margin of the item can be set apart.
     *
     * @param  array<string, mixed>  $data  `unit_price`, `min_margin_override_pct`
     */
    public function update(CurrencyPriceList $list, string $itemId, array $data): CurrencyPriceListItem
    {
        $item = $this->find($list, $itemId);
        $values = [];

        if (array_key_exists('unit_price', $data) && $data['unit_price'] !== null) {
            $price = Decimal::of((string) $data['unit_price'], 4);

            if (! Decimal::isPositive($price)) {
                throw FxPricingException::because('price_invalid');
            }

            $values['unit_price'] = $price;
            $values['is_manual_override'] = Decimal::cmp($price, (string) $item->unit_price, 4) !== 0 ? true : (bool) $item->is_manual_override;
        }

        if (array_key_exists('min_margin_override_pct', $data)) {
            $values['min_margin_override_pct'] = $data['min_margin_override_pct'] === null || $data['min_margin_override_pct'] === '' ? null : Decimal::of((string) $data['min_margin_override_pct'], 4);
        }

        $item->update($values);
        $this->publisher->syncItem($list, $item);

        return $this->find($list, $itemId);
    }

    /**
     * Add one product at a manual price.
     *
     * @param  array<string, mixed>  $data  `product_id`, `unit_price`, `min_margin_override_pct`
     */
    public function addManual(CurrencyPriceList $list, array $data): CurrencyPriceListItem
    {
        $price = Decimal::of((string) $data['unit_price'], 4);

        if (! Decimal::isPositive($price)) {
            throw FxPricingException::because('price_invalid');
        }

        $item = CurrencyPriceListItem::withTrashed()->where('currency_price_list_id', $list->id)->where('product_id', $data['product_id'])->first();

        if ($item !== null && ! $item->trashed()) {
            throw FxPricingException::because('item_exists');
        }

        $product = Product::query()->findOrFail($data['product_id']);
        $calculated = $this->pricer->price($list, $product, (string) $list->pegged_fx_rate, $this->profiles->specFor($list));
        $values = [
            'unit_price' => $price,
            'calculated_raw_price' => $calculated['raw'] ?? null,
            'is_manual_override' => true,
            'min_margin_override_pct' => isset($data['min_margin_override_pct']) && $data['min_margin_override_pct'] !== '' ? Decimal::of((string) $data['min_margin_override_pct'], 4) : null,
            'last_synced_fx_rate' => $list->pegged_fx_rate,
            'last_synced_at' => now(),
        ];

        if ($item !== null) {
            $item->restore();
            $item->update($values);
        } else {
            $item = CurrencyPriceListItem::query()->create($values + ['currency_price_list_id' => $list->id, 'product_id' => $product->id]);
        }

        $this->publisher->syncItem($list, $item);

        return $this->find($list, (string) $item->id);
    }

    /**
     * Drop the manual override of an item: it takes the calculated price again.
     */
    public function resetOverride(CurrencyPriceList $list, string $itemId): CurrencyPriceListItem
    {
        $item = $this->find($list, $itemId);
        $priced = $this->pricer->price($list, $item->product, (string) $list->pegged_fx_rate, $this->profiles->specFor($list));

        if ($priced === null) {
            throw FxPricingException::because('no_base_amount');
        }

        $item->update([
            'unit_price' => $priced['price'],
            'calculated_raw_price' => $priced['raw'],
            'is_manual_override' => false,
            'last_synced_fx_rate' => $list->pegged_fx_rate,
            'last_synced_at' => now(),
        ]);
        $this->publisher->syncItem($list, $item);

        return $this->find($list, $itemId);
    }

    public function delete(CurrencyPriceList $list, string $itemId): void
    {
        $item = $this->find($list, $itemId);
        $item->delete();
        $this->publisher->removeItem($list, (string) $item->product_id);
    }
}
