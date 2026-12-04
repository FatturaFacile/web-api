<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Services;

/**
 * Picks the supplier price break that applies to a consolidated quantity: the break with the largest minimum quantity not above it. A break of the item
 * wins over a break valid for every item (item_sku null).
 */
final class ConsortiumPriceBreakResolver
{
    /**
     * @param  list<array{item_sku: string|null, min_quantity: float, unit_price: float}>  $breaks
     * @return array{item_sku: string|null, min_quantity: float, unit_price: float}|null
     */
    public static function resolve(string $sku, float $quantity, array $breaks): ?array
    {
        foreach ([true, false] as $itemSpecific) {
            $best = null;
            foreach ($breaks as $break) {
                if (($break['item_sku'] !== null) !== $itemSpecific) {
                    continue;
                }
                if ($itemSpecific && $break['item_sku'] !== $sku) {
                    continue;
                }
                if ($break['min_quantity'] <= $quantity + 1e-9 && ($best === null || $break['min_quantity'] > $best['min_quantity'])) {
                    $best = $break;
                }
            }
            if ($best !== null) {
                return $best;
            }
        }

        return null;
    }
}
