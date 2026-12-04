<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Inventory\Models\StockItem;

/**
 * The handling profile of a stock item for cartonization and pallet building: its dimensions (the catalogue only knows
 * weight and volume) and whether other goods may be stacked on it.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $stock_item_id
 * @property string|null $length_cm
 * @property string|null $width_cm
 * @property string|null $height_cm
 * @property bool $is_stackable
 */
final class WmsItemLogisticsProfile extends BaseEnterpriseModel
{
    protected $table = 'wms_item_logistics_profiles';

    protected function casts(): array
    {
        return [
            'length_cm' => 'decimal:2',
            'width_cm' => 'decimal:2',
            'height_cm' => 'decimal:2',
            'is_stackable' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }
}
