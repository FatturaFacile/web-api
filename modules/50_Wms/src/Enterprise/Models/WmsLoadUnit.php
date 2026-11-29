<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;

/**
 * A handling unit: a pallet, carton, tote... identified by an internal LPN and a GS1 SSCC-18, that may contain stock and
 * other (child) load units and sits in one bin.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string|null $bin_id
 * @property string|null $parent_load_unit_id
 * @property string $lpn
 * @property string|null $sscc
 * @property string $container_type
 * @property string $status
 * @property string $tare_weight_kg
 * @property string|null $max_weight_kg
 * @property string|null $length_cm
 * @property string|null $width_cm
 * @property string|null $height_cm
 * @property string|null $seal_number
 * @property bool $is_hazmat
 * @property string|null $notes
 * @property Carbon|null $sealed_at
 * @property Carbon|null $shipped_at
 */
final class WmsLoadUnit extends BaseEnterpriseModel
{
    protected $table = 'wms_load_units';

    protected function casts(): array
    {
        return [
            'tare_weight_kg' => 'decimal:3',
            'max_weight_kg' => 'decimal:3',
            'length_cm' => 'decimal:2',
            'width_cm' => 'decimal:2',
            'height_cm' => 'decimal:2',
            'is_hazmat' => 'boolean',
            'sealed_at' => 'datetime',
            'shipped_at' => 'datetime',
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
     * @return BelongsTo<WarehouseBin, $this>
     */
    public function bin(): BelongsTo
    {
        return $this->belongsTo(WarehouseBin::class, 'bin_id');
    }

    /**
     * @return BelongsTo<self, $this>
     */
    public function parent(): BelongsTo
    {
        return $this->belongsTo(self::class, 'parent_load_unit_id');
    }

    /**
     * @return HasMany<self, $this>
     */
    public function children(): HasMany
    {
        return $this->hasMany(self::class, 'parent_load_unit_id')->orderBy('lpn');
    }

    /**
     * @return HasMany<WmsLoadUnitItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(WmsLoadUnitItem::class, 'load_unit_id');
    }
}
