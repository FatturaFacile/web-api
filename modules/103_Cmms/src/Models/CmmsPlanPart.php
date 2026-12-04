<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use App\Models\Product;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Spare part needed by a maintenance plan.
 *
 * @property float $quantity
 */
final class CmmsPlanPart extends BaseEnterpriseModel
{
    protected $table = 'cmms_plan_parts';

    protected function casts(): array
    {
        return [
            'quantity' => 'float',
        ];
    }

    /**
     * @return BelongsTo<CmmsMaintenancePlan, $this>
     */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(CmmsMaintenancePlan::class, 'plan_id');
    }

    /**
     * @return BelongsTo<Product, $this>
     */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }
}
