<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Contracts;

use Illuminate\Database\Eloquent\Model;

/**
 * Port to the warehouse of the ERP: takes the chemicals and spare parts a technician used out of the stock of the service van. The vertical stays
 * usable when the inventory module is not installed (the NullVanStockGateway records nothing).
 */
interface VanStockGateway
{
    /**
     * Take the quantity (in the stock unit of the product: kg, l or pieces) out of the warehouse. Returns false when nothing was booked.
     */
    public function deduct(string $productId, float $quantity, string $warehouseId, Model $reference, float $unitCost, string $note): bool;
}
