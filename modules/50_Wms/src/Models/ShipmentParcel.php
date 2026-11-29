<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * One parcel ("collo n of N") of a packed order, with its content, dimensions, weight and carrier label.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $packing_session_id
 * @property string $sales_order_id
 * @property string|null $delivery_note_id
 * @property int $parcel_number
 * @property string|null $sscc_code
 * @property string|null $tracking_number
 * @property string|null $packaging_type_code
 * @property string|null $length_cm
 * @property string|null $width_cm
 * @property string|null $height_cm
 * @property string $theoretical_weight_kg
 * @property string|null $actual_weight_kg
 * @property string $weight_source
 * @property string|null $carrier_label_format
 * @property string|null $carrier_label_payload
 * @property string $status
 * @property Carbon|null $packed_at
 */
final class ShipmentParcel extends BaseEnterpriseModel
{
    public const string Open = 'open';

    public const string Closed = 'closed';

    protected $table = 'shipment_parcels';

    protected function casts(): array
    {
        return [
            'parcel_number' => 'integer',
            'length_cm' => 'decimal:2',
            'width_cm' => 'decimal:2',
            'height_cm' => 'decimal:2',
            'theoretical_weight_kg' => 'decimal:3',
            'actual_weight_kg' => 'decimal:3',
            'packed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<PackingSession, $this>
     */
    public function session(): BelongsTo
    {
        return $this->belongsTo(PackingSession::class, 'packing_session_id');
    }

    /**
     * @return HasMany<ShipmentParcelItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(ShipmentParcelItem::class, 'shipment_parcel_id');
    }
}
