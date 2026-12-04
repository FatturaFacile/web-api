<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use App\Models\Product;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Spare part planned or consumed on a work order (the consumption is a stock movement).
 *
 * @property float $quantity_planned
 * @property float $quantity_consumed
 * @property float $unit_cost
 * @property CarbonInterface|null $consumed_at
 */
final class CmmsWorkOrderPart extends BaseEnterpriseModel
{
    protected $table = 'cmms_work_order_parts';

    protected function casts(): array
    {
        return [
            'quantity_planned' => 'float',
            'quantity_consumed' => 'float',
            'unit_cost' => 'float',
            'consumed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<CmmsWorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(CmmsWorkOrder::class, 'work_order_id');
    }

    /**
     * @return BelongsTo<Product, $this>
     */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }
}
