<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\TransferOrder;
use Modules\Inventory\Models\Warehouse;

/**
 * A suggestion to cover the need of a warehouse with the excess stock of another one instead of buying (transfer vs. buy).
 *
 * @property string $stock_item_id
 * @property string $source_warehouse_id
 * @property string $destination_warehouse_id
 * @property float $suggested_qty
 * @property float $source_available_qty
 * @property float $source_excess_qty
 * @property float $destination_current_qty
 * @property float $destination_rop
 * @property float $estimated_transfer_cost
 * @property float $estimated_po_savings
 * @property string $status
 * @property string|null $generated_transfer_order_id
 * @property string|null $approved_by
 * @property Carbon|null $approved_at
 * @property string|null $rejected_by
 * @property Carbon|null $rejected_at
 * @property string|null $rejection_reason
 * @property Carbon $calculation_date
 */
final class InterBranchTransferSuggestion extends BaseEnterpriseModel
{
    protected $table = 'inter_branch_transfer_suggestions';

    protected function casts(): array
    {
        return [
            'suggested_qty' => 'float',
            'source_available_qty' => 'float',
            'source_excess_qty' => 'float',
            'destination_current_qty' => 'float',
            'destination_rop' => 'float',
            'estimated_transfer_cost' => 'float',
            'estimated_po_savings' => 'float',
            'approved_at' => 'datetime',
            'rejected_at' => 'datetime',
            'calculation_date' => 'date',
        ];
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
    public function sourceWarehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'source_warehouse_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function destinationWarehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'destination_warehouse_id');
    }

    /**
     * @return BelongsTo<TransferOrder, $this>
     */
    public function transferOrder(): BelongsTo
    {
        return $this->belongsTo(TransferOrder::class, 'generated_transfer_order_id');
    }
}
