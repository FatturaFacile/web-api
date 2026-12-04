<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use App\Models\SalesOrder;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One parcel on a built pallet, with the layer it sits in (1 is the bottom one).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $pallet_build_id
 * @property string $shipment_parcel_id
 * @property string $sales_order_id
 * @property int $layer_number
 * @property int $position
 * @property string $weight_kg
 * @property string $volume_m3
 * @property bool $is_stackable
 */
final class WmsPalletBuildParcel extends BaseEnterpriseModel
{
    protected $table = 'wms_pallet_build_parcels';

    protected function casts(): array
    {
        return [
            'layer_number' => 'integer',
            'position' => 'integer',
            'weight_kg' => 'decimal:3',
            'volume_m3' => 'decimal:5',
            'is_stackable' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<ShipmentParcel, $this>
     */
    public function parcel(): BelongsTo
    {
        return $this->belongsTo(ShipmentParcel::class, 'shipment_parcel_id');
    }

    /**
     * @return BelongsTo<SalesOrder, $this>
     */
    public function salesOrder(): BelongsTo
    {
        return $this->belongsTo(SalesOrder::class, 'sales_order_id');
    }

    /**
     * @return BelongsTo<WmsPalletBuild, $this>
     */
    public function build(): BelongsTo
    {
        return $this->belongsTo(WmsPalletBuild::class, 'pallet_build_id');
    }
}
