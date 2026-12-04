<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Mod 234 (issue #480), table rti_demurrage_billing_lines.
 *
 * @property string $billing_id
 * @property string|null $movement_id
 * @property string|null $allocation_id
 * @property string|null $rti_serialized_unit_id
 * @property string $rti_container_type_id
 * @property string $description
 * @property int $days_held
 * @property int $free_days_deducted
 * @property int $billable_days
 * @property float $daily_rate
 * @property float $quantity
 * @property float $line_total
 */
final class RtiDemurrageBillingLine extends BaseEnterpriseModel
{
    protected $table = 'rti_demurrage_billing_lines';

    protected function casts(): array
    {
        return [
            'days_held' => 'integer',
            'free_days_deducted' => 'integer',
            'billable_days' => 'integer',
            'daily_rate' => 'float',
            'quantity' => 'float',
            'line_total' => 'float',
        ];
    }

    /**
     * @return BelongsTo<RtiDemurrageBilling, $this>
     */
    public function billing(): BelongsTo
    {
        return $this->belongsTo(RtiDemurrageBilling::class, 'billing_id');
    }
}
