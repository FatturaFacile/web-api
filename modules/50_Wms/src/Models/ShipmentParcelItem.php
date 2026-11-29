<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A sales order line (and lot) packed in a parcel.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $shipment_parcel_id
 * @property string $sales_order_line_id
 * @property string|null $product_id
 * @property string|null $lot_id
 * @property string $quantity
 */
final class ShipmentParcelItem extends BaseEnterpriseModel
{
    protected $table = 'shipment_parcel_items';

    protected function casts(): array
    {
        return ['quantity' => 'decimal:4'];
    }

    /**
     * @return BelongsTo<ShipmentParcel, $this>
     */
    public function parcel(): BelongsTo
    {
        return $this->belongsTo(ShipmentParcel::class, 'shipment_parcel_id');
    }
}
