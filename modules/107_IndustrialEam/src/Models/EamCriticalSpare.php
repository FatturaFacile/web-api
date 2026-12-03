<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * MRO critical spare part configuration of an asset: the minimum stock, the reorder quantity and the supplier lead time.
 *
 * @property string $asset_id
 * @property string $warehouse_item_id
 * @property float $min_stock_threshold
 * @property float $reorder_qty
 * @property int $lead_time_days
 * @property bool $is_critical_spare
 * @property CarbonInterface|null $last_alert_at
 */
final class EamCriticalSpare extends BaseEnterpriseModel
{
    protected $table = 'ieam_critical_spares';

    protected function casts(): array
    {
        return [
            'min_stock_threshold' => 'float',
            'reorder_qty' => 'float',
            'lead_time_days' => 'integer',
            'is_critical_spare' => 'boolean',
            'last_alert_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<EamAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(EamAsset::class, 'asset_id');
    }
}
