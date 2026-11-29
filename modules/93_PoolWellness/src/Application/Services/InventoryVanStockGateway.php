<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use App\Models\Warehouse;
use App\Services\Inventory\StockService;
use Illuminate\Database\Eloquent\Model;
use Modules\PoolWellness\Application\Contracts\VanStockGateway;

/**
 * Books the consumption of a visit as an outbound movement of the ERP stock ledger (the inventory module's double entry movements): the stock of the
 * van warehouse goes down, a shortfall is kept open when the van had less than used, like for every other outbound document.
 */
final class InventoryVanStockGateway implements VanStockGateway
{
    public function __construct(private readonly StockService $stock) {}

    public function deduct(string $productId, float $quantity, string $warehouseId, Model $reference, float $unitCost, string $note): bool
    {
        $warehouse = Warehouse::query()->find($warehouseId);

        if ($warehouse === null || $quantity <= 0) {
            return false;
        }

        return $this->stock->record($productId, 'out', $quantity, $reference, $warehouse, $unitCost, $note) !== null;
    }
}
