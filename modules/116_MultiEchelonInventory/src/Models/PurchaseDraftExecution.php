<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;

/**
 * The "buy" decision on the suggested purchase quantity of an item in a warehouse: the purchase requisition draft created from it (one per calculation).
 *
 * @property string $safety_stock_calculation_id
 * @property string $stock_item_id
 * @property string $warehouse_id
 * @property float $quantity
 * @property float $estimated_unit_price
 * @property string $purchase_requisition_id
 * @property string|null $purchase_requisition_number
 * @property string|null $executed_by
 */
final class PurchaseDraftExecution extends BaseEnterpriseModel
{
    protected $table = 'purchase_draft_executions';

    protected function casts(): array
    {
        return ['quantity' => 'float', 'estimated_unit_price' => 'float'];
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }
}
