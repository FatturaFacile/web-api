<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Contracts;

use Illuminate\Database\Eloquent\Model;

/**
 * What the CMMS needs from the inventory: the stock of a spare part and the outbound movement when a work order consumes it.
 */
interface StockGateway
{
    /**
     * On hand quantity per product, over all the warehouses or in one of them.
     *
     * @param  list<string>  $productIds
     * @return array<string, float> product id => on hand
     */
    public function onHand(array $productIds, ?string $warehouseId = null): array;

    /**
     * Books the consumption as an outbound movement of the stock ledger; returns the id of the movement (null when nothing was moved).
     */
    public function issue(string $productId, float $quantity, ?string $warehouseId, Model $reference, float $unitCost, string $note): ?string;

    /** Standard cost of a product, used to cost the parts of a work order. */
    public function unitCost(string $productId): float;
}
