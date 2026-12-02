<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\PriceList;
use App\Models\PriceListItem;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;

/**
 * Publishes a currency price list to a standard price list of the same company (`price_lists` / `price_list_items`, in the target currency), so
 * the quotes and sales orders of the invoicing module price their lines from the pegged prices through the regular pricing engine. The standard list
 * is created on the first publication and kept in step: one price per product, removed products dropped, the validity and the active flag copied.
 */
final class PriceListPublisher
{
    /** Prefix of the code of the published standard list, so it is recognised in the price list screens. */
    public const string CODE_PREFIX = 'FXP-';

    /**
     * Publish every item of the list.
     */
    public function sync(CurrencyPriceList $list): PriceList
    {
        $published = $this->ensure($list);

        $items = CurrencyPriceListItem::query()->where('currency_price_list_id', $list->id)->get();

        foreach ($items as $item) {
            $this->write($published, $item);
        }

        // Products no longer in the pegged list leave the standard list too.
        PriceListItem::query()
            ->where('price_list_id', $published->id)
            ->whereNotIn('product_id', $items->pluck('product_id')->all())
            ->delete();

        return $published;
    }

    /**
     * Publish one item (the inline edit of a price).
     */
    public function syncItem(CurrencyPriceList $list, CurrencyPriceListItem $item): void
    {
        $this->write($this->ensure($list), $item);
    }

    /**
     * Remove one product from the published list.
     */
    public function removeItem(CurrencyPriceList $list, string $productId): void
    {
        if ($list->published_price_list_id === null) {
            return;
        }

        PriceListItem::query()->where('price_list_id', $list->published_price_list_id)->where('product_id', $productId)->delete();
    }

    /**
     * Take the published list down together with its pegged list.
     */
    public function unpublish(CurrencyPriceList $list): void
    {
        if ($list->published_price_list_id === null) {
            return;
        }

        PriceListItem::query()->where('price_list_id', $list->published_price_list_id)->delete();
        PriceList::query()->whereKey($list->published_price_list_id)->delete();
    }

    private function ensure(CurrencyPriceList $list): PriceList
    {
        $values = [
            'name' => $this->publishedName($list),
            'currency' => $list->target_currency->value,
            'is_active' => $list->is_active,
            'valid_from' => $list->valid_from?->toDateString(),
            'valid_to' => $list->valid_to?->toDateString(),
            'code' => self::CODE_PREFIX.$list->code,
        ];

        $published = $list->published_price_list_id === null ? null : PriceList::query()->find($list->published_price_list_id);

        if ($published === null) {
            $published = PriceList::query()->create($values + ['tenant_id' => $list->tenant_id, 'is_default' => false]);
            $list->forceFill(['published_price_list_id' => $published->id])->saveQuietly();

            return $published;
        }

        $published->update($values);

        return $published;
    }

    /**
     * The display name of the pegged list. The standard price lists of a company have a unique name, while two currency lists may share a label:
     * the code of the currency list tells them apart when the plain name is already taken by another standard list.
     */
    private function publishedName(CurrencyPriceList $list): string
    {
        $name = (string) ($list->name ?: $list->code);

        $taken = PriceList::query()
            ->where('name', $name)
            ->when($list->published_price_list_id !== null, fn ($query) => $query->whereKeyNot($list->published_price_list_id))
            ->exists();

        return $taken ? $name.' ('.$list->code.')' : $name;
    }

    private function write(PriceList $published, CurrencyPriceListItem $item): void
    {
        PriceListItem::query()->updateOrCreate(
            ['price_list_id' => $published->id, 'product_id' => $item->product_id, 'min_quantity' => '1'],
            ['price' => $item->unit_price],
        );
    }
}
