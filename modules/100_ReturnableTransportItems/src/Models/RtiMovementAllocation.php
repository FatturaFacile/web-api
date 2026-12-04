<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Mod 234 (issue #480), table rti_movement_allocations.
 *
 * @property string $outbound_movement_id
 * @property string $return_movement_id
 * @property string $rti_container_type_id
 * @property float $quantity
 * @property CarbonInterface $outbound_at
 * @property CarbonInterface $returned_at
 * @property int $days_held
 * @property int $already_billed_days
 * @property string|null $billing_id
 */
final class RtiMovementAllocation extends BaseEnterpriseModel
{
    protected $table = 'rti_movement_allocations';

    protected function casts(): array
    {
        return [
            'quantity' => 'float',
            'outbound_at' => 'datetime',
            'returned_at' => 'datetime',
            'days_held' => 'integer',
            'already_billed_days' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<RtiCustodyMovement, $this>
     */
    public function outbound(): BelongsTo
    {
        return $this->belongsTo(RtiCustodyMovement::class, 'outbound_movement_id');
    }

    /**
     * @return BelongsTo<RtiCustodyMovement, $this>
     */
    public function returnMovement(): BelongsTo
    {
        return $this->belongsTo(RtiCustodyMovement::class, 'return_movement_id');
    }
}
