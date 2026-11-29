<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use App\Models\SalesOrder;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * The packing of one sales order at a station: its parcels, and on closure the delivery note and packing list.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $picking_wave_id
 * @property string $sales_order_id
 * @property string $packing_station_id
 * @property string|null $operator_user_id
 * @property string $status
 * @property string|null $delivery_note_id
 * @property string|null $delivery_note_number
 * @property string|null $packing_list_payload
 * @property Carbon|null $started_at
 * @property Carbon|null $closed_at
 */
final class PackingSession extends BaseEnterpriseModel
{
    protected $table = 'packing_sessions';

    protected function casts(): array
    {
        return ['started_at' => 'datetime', 'closed_at' => 'datetime'];
    }

    /**
     * @return BelongsTo<PickingWave, $this>
     */
    public function wave(): BelongsTo
    {
        return $this->belongsTo(PickingWave::class, 'picking_wave_id');
    }

    /**
     * @return BelongsTo<SalesOrder, $this>
     */
    public function salesOrder(): BelongsTo
    {
        return $this->belongsTo(SalesOrder::class, 'sales_order_id');
    }

    /**
     * @return BelongsTo<PackingStation, $this>
     */
    public function station(): BelongsTo
    {
        return $this->belongsTo(PackingStation::class, 'packing_station_id');
    }

    /**
     * @return HasMany<ShipmentParcel, $this>
     */
    public function parcels(): HasMany
    {
        return $this->hasMany(ShipmentParcel::class, 'packing_session_id')->orderBy('parcel_number');
    }
}
