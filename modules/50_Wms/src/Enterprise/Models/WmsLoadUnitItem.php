<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;

/**
 * Stock (item, optional lot, quantity) packed into a load unit. The stock itself stays in the quants of the bin of the
 * unit: the line says which part of that bin stock belongs to the unit, so moving the unit moves exactly these quantities.
 *
 * @property string $id
 * @property string $load_unit_id
 * @property string $stock_item_id
 * @property string|null $lot_id
 * @property string $quantity
 */
final class WmsLoadUnitItem extends BaseEnterpriseModel
{
    protected $table = 'wms_load_unit_items';

    protected function casts(): array
    {
        return ['quantity' => 'decimal:4'];
    }

    /**
     * @return BelongsTo<WmsLoadUnit, $this>
     */
    public function loadUnit(): BelongsTo
    {
        return $this->belongsTo(WmsLoadUnit::class, 'load_unit_id');
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<StockLot, $this>
     */
    public function lot(): BelongsTo
    {
        return $this->belongsTo(StockLot::class, 'lot_id');
    }
}
