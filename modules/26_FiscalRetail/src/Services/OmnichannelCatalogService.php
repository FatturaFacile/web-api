<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Services;

use App\Models\PosTerminal;
use App\Models\PriceListItem;
use App\Models\Product;
use App\Models\ProductCategory;
use Modules\FiscalRetail\Models\RetailPromotion;

/**
 * The catalogue as every channel sees it: the same price (from the price list of the till or of the shop, else the
 * product price), the same VAT rate, the active promotions that touch the product and the quantity that can still be
 * sold, so a shop and a till never show different figures for the same product.
 */
final class OmnichannelCatalogService
{
    public function __construct(
        private readonly StockReservationService $reservations,
        private readonly PromotionEngine $promotions,
    ) {}

    /**
     * Unit price of a product on a price list: the entry valid today with the lowest minimum quantity, else the product
     * price.
     */
    public function unitPrice(Product $product, ?string $priceListId): string
    {
        if ($priceListId !== null) {
            $today = now()->toDateString();

            $entry = PriceListItem::query()
                ->where('price_list_id', $priceListId)
                ->where('product_id', $product->id)
                ->where(fn ($query) => $query->whereNull('valid_from')->orWhere('valid_from', '<=', $today))
                ->where(fn ($query) => $query->whereNull('valid_to')->orWhere('valid_to', '>=', $today))
                ->orderBy('min_quantity')
                ->first();

            if ($entry !== null) {
                return bcadd((string) $entry->price, '0', 4);
            }
        }

        return bcadd((string) $product->sale_price, '0', 4);
    }

    /**
     * @return array{data: list<array<string, mixed>>, meta: array<string, mixed>}
     */
    public function catalog(?PosTerminal $terminal, ?string $search, ?string $categoryId, ?string $priceListId, ?string $warehouseId, int $limit, ?string $updatedSince = null): array
    {
        $priceListId ??= $terminal?->price_list_id !== null ? (string) $terminal->price_list_id : null;
        $warehouseId ??= $terminal?->warehouse_id !== null ? (string) $terminal->warehouse_id : null;

        $products = Product::query()
            ->where('is_active', true)
            ->when($categoryId !== null, fn ($query) => $query->where('category_id', $categoryId))
            ->when($updatedSince !== null, fn ($query) => $query->where('updated_at', '>=', $updatedSince))
            ->when($search !== null && $search !== '', function ($query) use ($search): void {
                $needle = '%'.mb_strtolower($search).'%';
                $query->where(fn ($inner) => $inner
                    ->whereRaw('LOWER(sku) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(barcode) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(name) LIKE ?', [$needle]));
            })
            ->orderBy('name')
            ->limit($limit)
            ->get();

        $promotions = RetailPromotion::query()->where('is_active', true)->get()
            ->filter(fn (RetailPromotion $promotion): bool => $this->promotions->isActiveAt($promotion, now()));

        $data = $products->map(function (Product $product) use ($priceListId, $warehouseId, $promotions): array {
            $tracked = (bool) $product->track_inventory;

            return [
                'id' => (string) $product->id,
                'sku' => $product->sku,
                'barcode' => $product->barcode,
                'name' => $product->name,
                'category_id' => $product->category_id,
                'unit_price' => $this->unitPrice($product, $priceListId),
                'tax_rate' => bcadd((string) $product->tax_rate, '0', 2),
                'tracks_stock' => $tracked,
                'available' => $tracked ? $this->reservations->available((string) $product->id, $warehouseId) : null,
                'promotions' => $promotions
                    ->filter(fn (RetailPromotion $promotion): bool => $promotion->product_id === null || (string) $promotion->product_id === (string) $product->id)
                    ->map(fn (RetailPromotion $promotion): array => ['code' => $promotion->code, 'name' => $promotion->name, 'type' => $promotion->type])
                    ->values()
                    ->all(),
                'updated_at' => $product->updated_at?->toIso8601String(),
            ];
        })->values()->all();

        $categories = ProductCategory::query()->whereIn('id', $products->pluck('category_id')->filter()->unique()->all())->get()
            ->map(static fn (ProductCategory $category): array => ['id' => (string) $category->id, 'name' => (string) $category->name])
            ->sortBy('name')->values()->all();

        return ['data' => $data, 'meta' => [
            'price_list_id' => $priceListId,
            'warehouse_id' => $warehouseId,
            'generated_at' => now()->toIso8601String(),
            'categories' => $categories,
        ]];
    }
}
