<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use App\Models\Product;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Cmms\Domain\Enums\ReorderStatus;
use Modules\Cmms\Domain\Enums\ReorderTrigger;

/**
 * Request to buy a spare part that fell under its threshold or was asked for by hand; approving it creates a draft purchase requisition.
 *
 * @property ReorderStatus $status
 * @property ReorderTrigger $trigger
 * @property float $quantity
 * @property CarbonInterface|null $decided_at
 */
final class CmmsReorderRequest extends BaseEnterpriseModel
{
    protected $table = 'cmms_reorder_requests';

    protected function casts(): array
    {
        return [
            'status' => ReorderStatus::class,
            'trigger' => ReorderTrigger::class,
            'quantity' => 'float',
            'decided_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<CmmsSparePart, $this>
     */
    public function sparePart(): BelongsTo
    {
        return $this->belongsTo(CmmsSparePart::class, 'spare_part_id');
    }

    /**
     * @return BelongsTo<Product, $this>
     */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }

    /**
     * @return BelongsTo<CmmsWorkOrder, $this>
     */
    public function workOrder(): BelongsTo
    {
        return $this->belongsTo(CmmsWorkOrder::class, 'work_order_id');
    }
}
