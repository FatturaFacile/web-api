<?php

declare(strict_types=1);

namespace Modules\Inventory\Support;

use Modules\Inventory\Contracts\KitExplosionResolver;

/**
 * Default resolver when no catalog module is bound: nothing is a kit, every product resolves to itself.
 */
final class PassThroughKitExplosionResolver implements KitExplosionResolver
{
    public function explode(string $productId, string $quantity): array
    {
        return [['product_id' => $productId, 'quantity' => $quantity, 'via_kits' => []]];
    }
}
