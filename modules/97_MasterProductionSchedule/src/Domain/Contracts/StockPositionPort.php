<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Contracts;

/**
 * Stock on hand of the inventory module (Mod 051).
 */
interface StockPositionPort
{
    /**
     * Free stock (on hand minus reserved) of the item in the warehouse, or in every warehouse when none is given.
     */
    public function onHand(string $tenantId, string $mfgItemId, ?string $warehouseId): float;
}
