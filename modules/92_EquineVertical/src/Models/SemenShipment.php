<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\ShipmentStatus;

/**
 * Shipment of (cooled) semen to a recipient.
 *
 * @property string $straw_id
 * @property int $quantity
 * @property string $recipient_name
 * @property string|null $carrier
 * @property string|null $tracking_code
 * @property bool $cooled
 * @property ShipmentStatus $status
 * @property Carbon|null $dispatched_at
 */
final class SemenShipment extends BaseEnterpriseModel
{
    protected $table = 'equine_semen_shipments';

    protected function casts(): array
    {
        return [
            'quantity' => 'integer',
            'cooled' => 'boolean',
            'status' => ShipmentStatus::class,
            'dispatched_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<CryoStraw, $this>
     */
    public function straw(): BelongsTo
    {
        return $this->belongsTo(CryoStraw::class, 'straw_id');
    }
}
