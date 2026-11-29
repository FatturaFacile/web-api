<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\Warehouse;
use Modules\Wms\Models\WmsDockDoor;

/**
 * An outbound shipment assembled from staged load units for one carrier service.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string $carrier_service_id
 * @property string|null $dock_door_id
 * @property string|null $manifest_id
 * @property string $shipment_number
 * @property string $status
 * @property array<string, mixed>|null $recipient
 * @property string|null $destination_country
 * @property string|null $rate_zone
 * @property string|null $tracking_number
 * @property int $parcels_count
 * @property int $pallets_count
 * @property string $gross_weight_kg
 * @property string $volumetric_weight_kg
 * @property string $chargeable_weight_kg
 * @property string|null $estimated_cost
 * @property array<string, mixed>|null $waybill_data
 * @property string|null $label_content
 * @property Carbon|null $planned_at
 * @property Carbon|null $dispatched_at
 */
final class WmsShipment extends BaseEnterpriseModel
{
    protected $table = 'wms_shipments';

    /** @var list<string> */
    protected $hidden = ['label_content'];

    protected function casts(): array
    {
        return [
            'recipient' => 'array',
            'waybill_data' => 'array',
            'parcels_count' => 'integer',
            'pallets_count' => 'integer',
            'gross_weight_kg' => 'decimal:3',
            'volumetric_weight_kg' => 'decimal:3',
            'chargeable_weight_kg' => 'decimal:3',
            'estimated_cost' => 'decimal:2',
            'planned_at' => 'datetime',
            'dispatched_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }

    /**
     * @return BelongsTo<WmsCarrierService, $this>
     */
    public function service(): BelongsTo
    {
        return $this->belongsTo(WmsCarrierService::class, 'carrier_service_id');
    }

    /**
     * @return BelongsTo<WmsDockDoor, $this>
     */
    public function dockDoor(): BelongsTo
    {
        return $this->belongsTo(WmsDockDoor::class, 'dock_door_id');
    }

    /**
     * @return BelongsTo<WmsCarrierManifest, $this>
     */
    public function manifest(): BelongsTo
    {
        return $this->belongsTo(WmsCarrierManifest::class, 'manifest_id');
    }

    /**
     * @return HasMany<WmsShipmentLoadUnit, $this>
     */
    public function packages(): HasMany
    {
        return $this->hasMany(WmsShipmentLoadUnit::class, 'shipment_id');
    }
}
