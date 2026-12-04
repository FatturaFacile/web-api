<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;

/**
 * Monthly snapshot of the ABC x XYZ classification of an item, over the whole company (warehouse_id null) or inside one warehouse. The demand
 * statistics are per month (the series the CV is computed on); the Croston rate is per day.
 *
 * @property string $stock_item_id
 * @property string|null $warehouse_id
 * @property int $period_year
 * @property int $period_month
 * @property string $abc_class
 * @property string $xyz_class
 * @property string $combined_quadrant
 * @property float $metric_value
 * @property float $cumulative_share_pct
 * @property float $mean_demand
 * @property float $std_dev_demand
 * @property float $coefficient_of_variation
 * @property bool $is_intermittent_croston
 * @property float|null $croston_demand_rate
 * @property float $target_service_level_pct
 * @property float $z_score
 * @property float $stock_value
 */
final class AbcXyzClassification extends BaseEnterpriseModel
{
    protected $table = 'abc_xyz_classifications';

    protected function casts(): array
    {
        return [
            'period_year' => 'integer',
            'period_month' => 'integer',
            'metric_value' => 'float',
            'cumulative_share_pct' => 'float',
            'mean_demand' => 'float',
            'std_dev_demand' => 'float',
            'coefficient_of_variation' => 'float',
            'is_intermittent_croston' => 'boolean',
            'croston_demand_rate' => 'float',
            'target_service_level_pct' => 'float',
            'z_score' => 'float',
            'stock_value' => 'float',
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
