<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Inventory\Models\Warehouse;

/**
 * A loading / unloading door of a warehouse: its type, the pallets per hour it can handle, the equipment at the door, the weekly operating hours with breaks and the rules that turn a load into minutes.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $warehouse_id
 * @property string $code
 * @property string $name
 * @property string $dock_type
 * @property int $hourly_capacity_pallets
 * @property float|null $max_vehicle_length_m
 * @property array<int, string>|null $required_equipment
 * @property array<string, mixed>|null $operating_hours
 * @property array<string, mixed>|null $slot_calculation_rules
 * @property bool $is_active
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 */
final class LoadingDock extends BaseEnterpriseModel
{
    protected $table = 'loading_docks';

    protected function casts(): array
    {
        return [
            'hourly_capacity_pallets' => 'integer',
            'max_vehicle_length_m' => 'float',
            'required_equipment' => 'array',
            'operating_hours' => 'array',
            'slot_calculation_rules' => 'array',
            'is_active' => 'boolean',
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
     * @return HasMany<DockAppointment, $this>
     */
    public function appointments(): HasMany
    {
        return $this->hasMany(DockAppointment::class, 'loading_dock_id');
    }
}
