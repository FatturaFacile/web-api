<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * The end-of-day carrier manifest (bordero): the shipments handed to one carrier on one day from one warehouse.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string $shipping_carrier_id
 * @property string $manifest_number
 * @property Carbon $manifest_date
 * @property string $status
 * @property int $shipments_count
 * @property int $parcels_count
 * @property string $total_weight_kg
 * @property Carbon|null $closed_at
 */
final class WmsCarrierManifest extends BaseEnterpriseModel
{
    protected $table = 'wms_carrier_manifests';

    protected function casts(): array
    {
        return [
            'manifest_date' => 'date',
            'shipments_count' => 'integer',
            'parcels_count' => 'integer',
            'total_weight_kg' => 'decimal:3',
            'closed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<ShippingCarrier, $this>
     */
    public function carrier(): BelongsTo
    {
        return $this->belongsTo(ShippingCarrier::class, 'shipping_carrier_id');
    }

    /**
     * @return HasMany<WmsShipment, $this>
     */
    public function shipments(): HasMany
    {
        return $this->hasMany(WmsShipment::class, 'manifest_id');
    }
}
