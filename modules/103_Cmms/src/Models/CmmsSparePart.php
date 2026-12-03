<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use App\Models\Product;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Spare part of the bill of materials of an asset with its stock thresholds and reorder quantity.
 *
 * @property float $recommended_quantity
 * @property bool $is_critical
 * @property int $lead_time_days
 * @property float $reorder_point
 * @property float $min_stock
 * @property float $safety_stock
 * @property float $reorder_quantity
 */
final class CmmsSparePart extends BaseEnterpriseModel
{
    protected $table = 'cmms_spare_parts';

    protected function casts(): array
    {
        return [
            'recommended_quantity' => 'float',
            'is_critical' => 'boolean',
            'lead_time_days' => 'integer',
            'reorder_point' => 'float',
            'min_stock' => 'float',
            'safety_stock' => 'float',
            'reorder_quantity' => 'float',
        ];
    }

    /**
     * @return BelongsTo<CmmsAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(CmmsAsset::class, 'asset_id');
    }

    /**
     * @return BelongsTo<Product, $this>
     */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }
}
