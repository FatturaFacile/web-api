<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Spare part of a work order: the quantity reserved in the MRO stock when the order is generated and the quantity consumed (the outbound stock movement).
 *
 * @property string $work_order_id
 * @property string $warehouse_item_id
 * @property string|null $warehouse_id
 * @property float $reserved_qty
 * @property float $consumed_qty
 * @property float $unit_cost
 * @property string|null $stock_movement_id
 */
final class EamWorkOrderPart extends BaseEnterpriseModel
{
    protected $table = 'ieam_work_order_spare_parts';

    protected function casts(): array
    {
        return ['reserved_qty' => 'float', 'consumed_qty' => 'float', 'unit_cost' => 'float'];
    }

    /**
     * @return BelongsTo<EamWorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(EamWorkOrder::class, 'work_order_id');
    }
}
