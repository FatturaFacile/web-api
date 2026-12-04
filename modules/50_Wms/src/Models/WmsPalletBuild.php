<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;

/**
 * A pallet built from the closed parcels of several orders going to the same destination with the same carrier. The
 * pallet itself is a load unit (LPN and SSCC); this record keeps what it was built for and the parcels it holds.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string $load_unit_id
 * @property string $destination_key
 * @property string|null $destination_country
 * @property string|null $destination_postal_code
 * @property string|null $carrier
 * @property int $parcels_count
 * @property int $orders_count
 * @property string $parcels_weight_kg
 * @property string $gross_weight_kg
 * @property string $volume_m3
 * @property string $stack_height_cm
 * @property string $status
 */
final class WmsPalletBuild extends BaseEnterpriseModel
{
    public const string Built = 'built';

    public const string Dissolved = 'dissolved';

    protected $table = 'wms_pallet_builds';

    protected function casts(): array
    {
        return [
            'parcels_count' => 'integer',
            'orders_count' => 'integer',
            'parcels_weight_kg' => 'decimal:3',
            'gross_weight_kg' => 'decimal:3',
            'volume_m3' => 'decimal:5',
            'stack_height_cm' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<WmsLoadUnit, $this>
     */
    public function loadUnit(): BelongsTo
    {
        return $this->belongsTo(WmsLoadUnit::class, 'load_unit_id');
    }

    /**
     * @return HasMany<WmsPalletBuildParcel, $this>
     */
    public function parcels(): HasMany
    {
        return $this->hasMany(WmsPalletBuildParcel::class, 'pallet_build_id')->orderBy('layer_number')->orderBy('position');
    }
}
