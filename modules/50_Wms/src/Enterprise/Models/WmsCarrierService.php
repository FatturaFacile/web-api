<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * A service level of a carrier (PostPac Priority, DHL Express...): cut-off time, volumetric divisor, tracking URL and the
 * zone / weight rate card.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $shipping_carrier_id
 * @property string $code
 * @property string $name
 * @property string|null $cutoff_time
 * @property int $volumetric_divisor
 * @property string|null $max_weight_kg
 * @property int|null $transit_days
 * @property string|null $tracking_url_template
 * @property string $currency
 * @property list<array{zone: string, max_weight_kg: float|int|string, price: float|int|string}>|null $rate_card
 * @property bool $is_active
 */
final class WmsCarrierService extends BaseEnterpriseModel
{
    protected $table = 'wms_carrier_services';

    protected function casts(): array
    {
        return [
            'volumetric_divisor' => 'integer',
            'transit_days' => 'integer',
            'max_weight_kg' => 'decimal:3',
            'rate_card' => 'array',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<ShippingCarrier, $this>
     */
    public function carrier(): BelongsTo
    {
        return $this->belongsTo(ShippingCarrier::class, 'shipping_carrier_id');
    }
}
