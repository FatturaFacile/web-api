<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\WarehouseBin;

/**
 * One stop of a pick route: what to take from which bin, in which sequence, and for which order (or, in batch mode,
 * for which orders through its allocations).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $picking_task_id
 * @property string $picking_wave_id
 * @property string|null $sales_order_id
 * @property string|null $sales_order_item_id
 * @property string|null $product_id
 * @property string|null $stock_item_id
 * @property string|null $variant_id
 * @property string|null $kit_product_id
 * @property string|null $lot_id
 * @property string|null $serial_number
 * @property string|null $source_location_id
 * @property string|null $target_cart_slot_id
 * @property int $route_sequence
 * @property string $step_distance_meters
 * @property string $quantity_requested
 * @property string $quantity_picked
 * @property string $quantity_short
 * @property string|null $short_reason
 * @property string $status
 * @property string|null $picked_by_user_id
 * @property Carbon|null $picked_at
 * @property string|null $adjustment_reference
 * @property string|null $stock_movement_id
 */
final class PickingTaskLine extends BaseEnterpriseModel
{
    protected $table = 'picking_task_lines';

    protected function casts(): array
    {
        return [
            'route_sequence' => 'integer',
            'step_distance_meters' => 'decimal:2',
            'quantity_requested' => 'decimal:4',
            'quantity_picked' => 'decimal:4',
            'quantity_short' => 'decimal:4',
            'picked_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<PickingTask, $this>
     */
    public function task(): BelongsTo
    {
        return $this->belongsTo(PickingTask::class, 'picking_task_id');
    }

    /**
     * @return BelongsTo<WarehouseBin, $this>
     */
    public function sourceLocation(): BelongsTo
    {
        return $this->belongsTo(WarehouseBin::class, 'source_location_id');
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function stockItem(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<PickingCartSlot, $this>
     */
    public function targetSlot(): BelongsTo
    {
        return $this->belongsTo(PickingCartSlot::class, 'target_cart_slot_id');
    }

    /**
     * @return HasMany<PickingTaskLineAllocation, $this>
     */
    public function allocations(): HasMany
    {
        return $this->hasMany(PickingTaskLineAllocation::class, 'picking_task_line_id');
    }
}
