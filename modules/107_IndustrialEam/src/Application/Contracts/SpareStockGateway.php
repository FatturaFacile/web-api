<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Contracts;

use Illuminate\Database\Eloquent\Model;

/**
 * What the EAM needs from the inventory (MRO warehouse): the description and standard cost of a spare part, its stock on hand and the outbound movement when
 * a work order consumes it.
 */
interface SpareStockGateway
{
    /**
     * @param  list<string>  $itemIds
     * @return array<string, array{sku: string, name: string, unit_cost: float}> item id => description
     */
    public function describe(array $itemIds): array;

    /**
     * On hand quantity per item, over all the warehouses or in one of them.
     *
     * @param  list<string>  $itemIds
     * @return array<string, float> item id => on hand
     */
    public function onHand(array $itemIds, ?string $warehouseId = null): array;

    /**
     * Books the consumption as an outbound movement of the stock ledger; returns the id of the movement (null when nothing was moved).
     */
    public function issue(string $itemId, float $quantity, ?string $warehouseId, Model $reference, float $unitCost, string $note): ?string;
}
