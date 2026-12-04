<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\ReturnableTransportItems\Domain\Enums\HolderType;
use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;

/**
 * Mod 234 (issue #480), table rti_serialized_units.
 *
 * @property string $rti_container_type_id
 * @property string $serial_number
 * @property string|null $qr_code
 * @property string|null $rfid_epc
 * @property UnitStatus $status
 * @property HolderType $current_holder_type
 * @property string|null $current_holder_id
 * @property string|null $current_warehouse_id
 * @property string|null $last_contained_product_id
 * @property string|null $last_contained_hazard_class
 * @property list<string>|null $allergen_flags
 * @property int $total_cycles_count
 * @property int $cycles_since_last_sanitation
 * @property CarbonInterface|null $last_sanitized_at
 * @property CarbonInterface|null $next_sanitation_due_at
 * @property CarbonInterface|null $last_inspection_at
 * @property CarbonInterface|null $next_inspection_due_at
 * @property CarbonInterface|null $last_movement_at
 */
final class RtiSerializedUnit extends BaseEnterpriseModel
{
    protected $table = 'rti_serialized_units';

    protected function casts(): array
    {
        return [
            'status' => UnitStatus::class,
            'current_holder_type' => HolderType::class,
            'allergen_flags' => 'array',
            'total_cycles_count' => 'integer',
            'cycles_since_last_sanitation' => 'integer',
            'last_sanitized_at' => 'datetime',
            'next_sanitation_due_at' => 'datetime',
            'last_inspection_at' => 'datetime',
            'next_inspection_due_at' => 'date',
            'last_movement_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<RtiContainerType, $this>
     */
    public function type(): BelongsTo
    {
        return $this->belongsTo(RtiContainerType::class, 'rti_container_type_id');
    }

    /**
     * @return HasMany<RtiCustodyMovement, $this>
     */
    public function movements(): HasMany
    {
        return $this->hasMany(RtiCustodyMovement::class, 'rti_serialized_unit_id');
    }

    /**
     * @return HasMany<RtiSanitationCycle, $this>
     */
    public function cycles(): HasMany
    {
        return $this->hasMany(RtiSanitationCycle::class, 'rti_serialized_unit_id');
    }
}
