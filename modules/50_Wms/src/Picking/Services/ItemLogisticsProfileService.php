<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Wms\Models\WmsItemLogisticsProfile;

/**
 * The logistic profile (dimensions and stackability) of the stock items, as far as the catalogue does not know them.
 */
final class ItemLogisticsProfileService
{
    /**
     * The stock items of the company, each with its profile when one was entered.
     *
     * @return LengthAwarePaginator<int, array{item: StockItem, profile: WmsItemLogisticsProfile|null}>
     */
    public function paginate(string $tenantId, ?string $search, ?bool $missingOnly, int $perPage): LengthAwarePaginator
    {
        $page = StockItem::query()
            ->where('tenant_id', $tenantId)
            ->where('is_active', true)
            ->when($search !== null && $search !== '', static function ($query) use ($search): void {
                $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $search)).'%';
                $query->whereRaw("(LOWER(COALESCE(sku, '')) LIKE ? ESCAPE '!' OR LOWER(COALESCE(name, '')) LIKE ? ESCAPE '!')", [$term, $term]);
            })
            ->when($missingOnly === true, static fn ($query) => $query->whereNotIn('id', WmsItemLogisticsProfile::query()->where('tenant_id', $tenantId)->whereNotNull('length_cm')->whereNotNull('width_cm')->whereNotNull('height_cm')->select('stock_item_id')))
            ->orderBy('sku')
            ->paginate($perPage);

        $profiles = WmsItemLogisticsProfile::query()->where('tenant_id', $tenantId)->whereIn('stock_item_id', $page->getCollection()->modelKeys())->get()->keyBy('stock_item_id');

        return $page->through(static fn (StockItem $item): array => ['item' => $item, 'profile' => $profiles->get($item->id)]);
    }

    /**
     * Creates or replaces the profile of a stock item.
     *
     * @param  array{length_cm?: string|float|null, width_cm?: string|float|null, height_cm?: string|float|null, is_stackable?: bool}  $data
     */
    public function save(StockItem $item, array $data): WmsItemLogisticsProfile
    {
        return DB::transaction(function () use ($item, $data): WmsItemLogisticsProfile {
            $profile = WmsItemLogisticsProfile::query()->where('tenant_id', $item->tenant_id)->where('stock_item_id', $item->id)->lockForUpdate()->first()
                ?? new WmsItemLogisticsProfile(['tenant_id' => $item->tenant_id, 'stock_item_id' => $item->id]);
            $profile->fill([
                'length_cm' => $data['length_cm'] ?? null,
                'width_cm' => $data['width_cm'] ?? null,
                'height_cm' => $data['height_cm'] ?? null,
                'is_stackable' => $data['is_stackable'] ?? true,
            ])->save();

            return $profile->refresh();
        });
    }

    public function reset(StockItem $item): void
    {
        WmsItemLogisticsProfile::query()->where('tenant_id', $item->tenant_id)->where('stock_item_id', $item->id)->delete();
    }
}
