<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use App\Models\Product;
use App\Models\Warehouse;
use App\Services\Inventory\StockService;
use Illuminate\Database\Eloquent\Model;
use Modules\IndustrialEam\Application\Contracts\SpareStockGateway;
use Modules\Inventory\Services\ProductStockLedger;

/**
 * Reads the stock from the ledger of the inventory module and books the consumption of a work order as an outbound movement of the ERP stock ledger (the
 * same double entry movement every outbound document produces), so stock, valuation and cost layers stay consistent.
 */
final class InventoryStockGateway implements SpareStockGateway
{
    public function __construct(private readonly StockService $stock, private readonly ProductStockLedger $ledger) {}

    public function describe(array $itemIds): array
    {
        if ($itemIds === []) {
            return [];
        }

        $result = [];

        foreach (Product::withTrashed()->whereIn('id', $itemIds)->get(['id', 'sku', 'name', 'cost_price']) as $product) {
            $result[(string) $product->id] = ['sku' => (string) $product->sku, 'name' => (string) $product->name, 'unit_cost' => (float) $product->cost_price];
        }

        return $result;
    }

    public function onHand(array $itemIds, ?string $warehouseId = null): array
    {
        $result = array_fill_keys($itemIds, 0.0);

        if ($itemIds === []) {
            return $result;
        }

        foreach ($this->ledger->levels($warehouseId, array_values(array_unique($itemIds))) as $row) {
            $result[(string) $row['product_id']] = (float) $row['on_hand'];
        }

        return $result;
    }

    public function issue(string $itemId, float $quantity, ?string $warehouseId, Model $reference, float $unitCost, string $note): ?string
    {
        $warehouse = $warehouseId !== null ? Warehouse::query()->find($warehouseId) : null;
        $movement = $this->stock->record($itemId, 'out', $quantity, $reference, $warehouse, $unitCost, $note);

        return $movement?->id !== null ? (string) $movement->id : null;
    }
}
