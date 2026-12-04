<?php

declare(strict_types=1);

namespace Modules\Inventory\Contracts;

use Modules\Inventory\Exceptions\StockRuleViolation;

/**
 * What the warehouse flows need from the product catalog without knowing how kits are kept: the physical goods a
 * quantity of a product stands for. A phantom kit resolves, through every nesting level, to its leaf components with
 * the quantities multiplied; anything else (a plain product, a physical kit that is stocked under its own SKU)
 * resolves to itself. The catalog module implements it; without one, every product resolves to itself.
 */
interface KitExplosionResolver
{
    /**
     * @return list<array{product_id: string, quantity: string, via_kits: list<string>}> the leaves; `via_kits` lists the
     *                                                                                   phantom kits (SKUs) the leaf came from
     *
     * @throws StockRuleViolation when the kit cannot be exploded (cycle, empty kit, nesting too deep)
     */
    public function explode(string $productId, string $quantity): array;
}
