<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use App\Models\Product;
use App\Models\Warehouse;
use App\Services\Inventory\StockService;
use Illuminate\Database\Eloquent\Model;
use Modules\Cmms\Application\Contracts\StockGateway;
use Modules\Inventory\Services\ProductStockLedger;

/**
 * Reads the stock from the quants of the inventory module and books the consumption of a work order as an outbound movement of the ERP stock ledger (the
 * same double entry movement every outbound document produces), so the stock, the valuation and the cost layers stay consistent.
 */
final class InventoryStockGateway implements StockGateway
{
    public function __construct(private readonly StockService $stock, private readonly ProductStockLedger $ledger) {}

    public function onHand(array $productIds, ?string $warehouseId = null): array
    {
        $result = array_fill_keys($productIds, 0.0);

        if ($productIds === []) {
            return $result;
        }

        foreach ($this->ledger->levels($warehouseId, array_values(array_unique($productIds))) as $row) {
            $result[(string) $row['product_id']] = (float) $row['on_hand'];
        }

        return $result;
    }

    public function issue(string $productId, float $quantity, ?string $warehouseId, Model $reference, float $unitCost, string $note): ?string
    {
        $warehouse = $warehouseId !== null ? Warehouse::query()->find($warehouseId) : null;
        $movement = $this->stock->record($productId, 'out', $quantity, $reference, $warehouse, $unitCost, $note);

        return $movement?->id !== null ? (string) $movement->id : null;
    }

    public function unitCost(string $productId): float
    {
        return (float) (Product::withTrashed()->whereKey($productId)->value('cost_price') ?? 0.0);
    }
}
