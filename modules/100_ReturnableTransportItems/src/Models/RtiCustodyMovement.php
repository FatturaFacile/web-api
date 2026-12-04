<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\MovementType;

/**
 * Mod 234 (issue #480), table rti_custody_movements.
 *
 * @property string $movement_number
 * @property MovementType $movement_type
 * @property string $rti_container_type_id
 * @property string|null $rti_serialized_unit_id
 * @property float $quantity
 * @property CounterpartyType|null $counterparty_type
 * @property string|null $counterparty_id
 * @property string|null $warehouse_id
 * @property CarbonInterface $movement_date
 * @property int $free_days_applied
 * @property int $grace_days_applied
 * @property CarbonInterface|null $free_until_date
 * @property float $daily_demurrage_rate_applied
 * @property int|null $buyout_threshold_days_applied
 * @property float|null $replacement_unit_price_applied
 * @property string $currency
 * @property float $remaining_open_quantity
 * @property int $demurrage_billed_days
 * @property bool $is_fully_closed
 * @property list<string>|null $allergen_flags
 */
final class RtiCustodyMovement extends BaseEnterpriseModel
{
    protected $table = 'rti_custody_movements';

    protected function casts(): array
    {
        return [
            'movement_type' => MovementType::class,
            'counterparty_type' => CounterpartyType::class,
            'quantity' => 'float',
            'movement_date' => 'datetime',
            'free_days_applied' => 'integer',
            'grace_days_applied' => 'integer',
            'free_until_date' => 'date',
            'daily_demurrage_rate_applied' => 'float',
            'buyout_threshold_days_applied' => 'integer',
            'replacement_unit_price_applied' => 'float',
            'remaining_open_quantity' => 'float',
            'demurrage_billed_days' => 'integer',
            'is_fully_closed' => 'boolean',
            'allergen_flags' => 'array',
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
     * @return BelongsTo<RtiSerializedUnit, $this>
     */
    public function unit(): BelongsTo
    {
        return $this->belongsTo(RtiSerializedUnit::class, 'rti_serialized_unit_id');
    }

    /**
     * @return HasMany<RtiMovementAllocation, $this>
     */
    public function allocations(): HasMany
    {
        return $this->hasMany(RtiMovementAllocation::class, 'outbound_movement_id');
    }
}
