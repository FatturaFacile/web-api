<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\WorkshopTireShop\Domain\Enums\TireCategory;

/**
 * Part line of a work order: an article (optionally stock tracked, reserved and issued through the stock gateway), quantity, price and VAT. A tire line
 * carries its weight and category for the regulatory contribution (PFU in Italy, vRG in Switzerland).
 *
 * @property string $work_order_id
 * @property string|null $product_id
 * @property string|null $sku
 * @property string $description
 * @property string $quantity
 * @property string $unit_price
 * @property string $vat_rate
 * @property bool $is_tire
 * @property bool $is_new_tire
 * @property string|null $tire_weight_kg
 * @property TireCategory|null $tire_category
 * @property string|null $batch_lot
 * @property string|null $stock_reservation_ref
 * @property string|null $stock_movement_ref
 * @property int $position
 */
final class WorkOrderPartLine extends BaseEnterpriseModel
{
    protected $table = 'wts_work_order_part_lines';

    protected function casts(): array
    {
        return [
            'quantity' => 'decimal:4',
            'unit_price' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'is_tire' => 'boolean',
            'is_new_tire' => 'boolean',
            'tire_weight_kg' => 'decimal:2',
            'tire_category' => TireCategory::class,
            'position' => 'integer',
        ];
    }

    /** @return BelongsTo<WorkOrder, $this> */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(WorkOrder::class, 'work_order_id');
    }
}
