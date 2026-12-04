<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * @property string $ticket_number
 * @property string $direction
 * @property string $status
 * @property string $weighbridge_vehicle_id
 * @property string|null $contact_id
 * @property string|null $stock_item_id
 * @property string $first_weight_kg
 * @property Carbon $first_weighed_at
 * @property string|null $second_weight_kg
 * @property Carbon|null $second_weighed_at
 * @property bool $used_stored_tare
 * @property string|null $gross_kg
 * @property string|null $tare_kg
 * @property string|null $net_kg
 * @property string|null $delivery_note_item_id
 * @property string|null $billing_uom
 * @property string|null $density_kg_m3
 * @property string|null $billed_quantity
 * @property string|null $created_by
 */
final class WeighbridgeTicket extends BaseEnterpriseModel
{
    protected $table = 'weighbridge_tickets';

    /**
     * The table is shared with ScrapMetalTrading: delivery weighing tickets are the ones tied to a vehicle card.
     */
    protected static function booted(): void
    {
        self::addGlobalScope('vehicle_card', static fn (Builder $query) => $query->whereNotNull($query->qualifyColumn('weighbridge_vehicle_id')));
    }

    protected function casts(): array
    {
        return [
            'first_weight_kg' => 'decimal:3',
            'first_weighed_at' => 'datetime',
            'second_weight_kg' => 'decimal:3',
            'second_weighed_at' => 'datetime',
            'used_stored_tare' => 'boolean',
            'gross_kg' => 'decimal:3',
            'tare_kg' => 'decimal:3',
            'net_kg' => 'decimal:3',
            'density_kg_m3' => 'decimal:3',
            'billed_quantity' => 'decimal:4',
        ];
    }

    /**
     * @return BelongsTo<WeighbridgeVehicle, $this>
     */
    public function vehicle(): BelongsTo
    {
        return $this->belongsTo(WeighbridgeVehicle::class, 'weighbridge_vehicle_id');
    }
}
