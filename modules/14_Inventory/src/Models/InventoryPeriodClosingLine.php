<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * The valuation of one stock item in a period closing: quantity on hand in the warehouse at the unit cost of the
 * item's valuation method.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $inventory_period_closing_id
 * @property string $stock_item_id
 * @property string|null $snapshot_id
 * @property string $valuation_method
 * @property string $quantity_on_hand
 * @property string $unit_cost
 * @property string $total_valuation
 */
final class InventoryPeriodClosingLine extends BaseEnterpriseModel
{
    protected $table = 'inventory_period_closing_lines';

    protected function casts(): array
    {
        return [
            'quantity_on_hand' => 'decimal:4',
            'unit_cost' => 'decimal:4',
            'total_valuation' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }
}
