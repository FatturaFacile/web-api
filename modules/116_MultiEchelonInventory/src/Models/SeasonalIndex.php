<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;

/**
 * Seasonal demand index of an item (and warehouse) for a calendar month, normalized around 1.0 (the twelve indices add up to 12).
 *
 * @property string $stock_item_id
 * @property string|null $category_id
 * @property string|null $warehouse_id
 * @property int $month
 * @property float $seasonality_index
 * @property float $historical_avg_demand
 * @property float $de_seasonalized_demand
 * @property bool $is_default
 * @property Carbon|null $calculated_at
 */
final class SeasonalIndex extends BaseEnterpriseModel
{
    protected $table = 'seasonal_indices';

    protected function casts(): array
    {
        return [
            'month' => 'integer',
            'seasonality_index' => 'float',
            'historical_avg_demand' => 'float',
            'de_seasonalized_demand' => 'float',
            'is_default' => 'boolean',
            'calculated_at' => 'datetime',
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
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }
}
