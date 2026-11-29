<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Inventory\Models\Warehouse;

/**
 * A multi-compartment pick-to-cart trolley with a barcode and one scannable compartment per order of a cluster wave.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string $code
 * @property string $barcode
 * @property int $slot_count
 * @property string $status
 * @property string|null $notes
 */
final class PickingCart extends BaseEnterpriseModel
{
    protected $table = 'picking_carts';

    protected function casts(): array
    {
        return ['slot_count' => 'integer'];
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }

    /**
     * @return HasMany<PickingCartSlot, $this>
     */
    public function slots(): HasMany
    {
        return $this->hasMany(PickingCartSlot::class, 'picking_cart_id')->orderBy('slot_number');
    }
}
