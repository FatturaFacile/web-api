<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Models\Product;
use Modules\Inventory\Contracts\KitExplosionResolver;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\StockItem;

/**
 * Turns what a commercial line sells into what the warehouse handles: a phantom kit becomes its stocked components
 * (multi-level, quantities multiplied, see KitExplosionResolver), anything else stays one leg. Only legs of products
 * with inventory tracking are returned, each with the stock item that holds its stock.
 */
final readonly class KitStockExpander
{
    public function __construct(
        private KitExplosionResolver $kits,
        private ProductStockItemResolver $stockItems,
    ) {}

    /**
     * @return list<array{product: Product, stock_item: StockItem, quantity: string, via_kits: list<string>}>
     *
     * @throws StockRuleViolation when a kit cannot be exploded
     */
    public function forProduct(Product $product, string $quantity): array
    {
        $legs = [];

        foreach ($this->kits->explode((string) $product->id, $quantity) as $leaf) {
            $leafProduct = $leaf['product_id'] === (string) $product->id
                ? $product
                : Product::query()->find($leaf['product_id']);

            if ($leafProduct === null || ! $leafProduct->track_inventory) {
                continue;
            }

            $legs[] = [
                'product' => $leafProduct,
                'stock_item' => $this->stockItems->resolve($leafProduct),
                'quantity' => $leaf['quantity'],
                'via_kits' => $leaf['via_kits'],
            ];
        }

        return $legs;
    }

    /**
     * The same for a stock item: an item not linked to a product is not a kit and stays as it is.
     *
     * @return list<array{stock_item: StockItem, quantity: string, via_kits: list<string>}>
     *
     * @throws StockRuleViolation when a kit cannot be exploded
     */
    public function forStockItem(StockItem $item, string $quantity): array
    {
        $product = $item->product_id !== null ? Product::query()->find($item->product_id) : null;

        if ($product === null) {
            return [['stock_item' => $item, 'quantity' => $quantity, 'via_kits' => []]];
        }

        $legs = [];

        foreach ($this->kits->explode((string) $product->id, $quantity) as $leaf) {
            if ($leaf['product_id'] === (string) $product->id) {
                $legs[] = ['stock_item' => $item, 'quantity' => $leaf['quantity'], 'via_kits' => []];

                continue;
            }

            $leafProduct = Product::query()->find($leaf['product_id']);

            if ($leafProduct === null || ! $leafProduct->track_inventory) {
                continue;
            }

            $legs[] = ['stock_item' => $this->stockItems->resolve($leafProduct), 'quantity' => $leaf['quantity'], 'via_kits' => $leaf['via_kits']];
        }

        return $legs;
    }
}
