<?php

declare(strict_types=1);

namespace Modules\ProductCatalog\Services;

use App\Models\Product;
use Modules\Inventory\Contracts\KitExplosionResolver;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\ProductCatalog\Domain\Enums\KitType;
use Modules\ProductCatalog\Exceptions\CatalogException;

/**
 * Gives the warehouse flows of the inventory module the phantom kit explosion of the catalog (KitService): multi-level,
 * cycle-safe, quantities multiplied, optional components left out. A product that is not a phantom kit resolves to itself.
 */
final readonly class InventoryKitExplosionAdapter implements KitExplosionResolver
{
    public function __construct(private KitService $kits) {}

    public function explode(string $productId, string $quantity): array
    {
        $product = Product::query()->find($productId);

        if ($product === null || $product->kit_type !== KitType::Phantom->value) {
            return [['product_id' => $productId, 'quantity' => $quantity, 'via_kits' => []]];
        }

        try {
            $leaves = $this->kits->explode($product, $quantity);
        } catch (CatalogException $exception) {
            throw new StockRuleViolation("Kit [{$product->sku}] cannot be exploded into components: {$exception->errorCode()}.", 0, $exception);
        }

        return array_map(static fn (array $leaf): array => [
            'product_id' => $leaf['product_id'],
            'quantity' => $leaf['quantity'],
            'via_kits' => $leaf['via_kits'],
        ], $leaves);
    }
}
