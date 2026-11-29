<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * The share of an aggregated (batch) pick line that belongs to one sales order line, for the put-wall ventilation.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $picking_task_line_id
 * @property string $sales_order_id
 * @property string $sales_order_line_id
 * @property string|null $picking_wave_order_id
 * @property string|null $target_cart_slot_id
 * @property string $quantity
 * @property string $quantity_picked
 */
final class PickingTaskLineAllocation extends BaseEnterpriseModel
{
    protected $table = 'picking_task_line_allocations';

    protected function casts(): array
    {
        return ['quantity' => 'decimal:4', 'quantity_picked' => 'decimal:4'];
    }

    /**
     * @return BelongsTo<PickingTaskLine, $this>
     */
    public function line(): BelongsTo
    {
        return $this->belongsTo(PickingTaskLine::class, 'picking_task_line_id');
    }
}
