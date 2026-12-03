<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * Advance shipping notice: what a supplier ships against one or more confirmed purchase orders, with carrier data,
 * packages and, per line, the shipped quantity with batch and expiry. Once submitted it is the document the warehouse
 * receives the goods against.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $asn_number
 * @property string $status
 * @property string|null $carrier_name
 * @property string|null $tracking_number
 * @property string|null $waybill_number
 * @property Carbon|null $shipped_at
 * @property Carbon|null $estimated_arrival_date
 * @property int|null $package_count
 * @property string|null $gross_weight_kg
 * @property string|null $net_weight_kg
 * @property string|null $volume_m3
 * @property string|null $length_cm
 * @property string|null $width_cm
 * @property string|null $height_cm
 * @property string|null $notes
 * @property Carbon|null $submitted_at
 * @property Carbon|null $received_at
 * @property string|null $received_by
 */
final class SupplierAsn extends BaseEnterpriseModel
{
    public const string Draft = 'draft';

    public const string Submitted = 'submitted';

    public const string Received = 'received';

    public const string Cancelled = 'cancelled';

    public const array Statuses = [self::Draft, self::Submitted, self::Received, self::Cancelled];

    protected $table = 'sp_asns';

    protected function casts(): array
    {
        return [
            'shipped_at' => 'date',
            'estimated_arrival_date' => 'date',
            'submitted_at' => 'datetime',
            'received_at' => 'datetime',
            'package_count' => 'integer',
        ];
    }

    /**
     * @return HasMany<SupplierAsnOrder, $this>
     */
    public function orders(): HasMany
    {
        return $this->hasMany(SupplierAsnOrder::class, 'asn_id');
    }

    /**
     * @return HasMany<SupplierAsnLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(SupplierAsnLine::class, 'asn_id');
    }
}
