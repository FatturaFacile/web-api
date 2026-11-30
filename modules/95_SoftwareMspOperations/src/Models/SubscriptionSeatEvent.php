<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\SeatEventStatus;
use Modules\SoftwareMspOperations\Domain\Enums\SeatEventType;

/**
 * Mid-period seat / GB / license change of a cloud subscription with its daily pro-rata.
 *
 * @property SeatEventType $event_type
 * @property SeatEventStatus $status
 * @property string $delta_quantity
 * @property string $quantity_before
 * @property string $quantity_after
 * @property Carbon $effective_date
 * @property string $unit_price
 * @property Carbon|null $period_start
 * @property Carbon|null $period_end
 * @property int $period_days
 * @property int $active_days
 * @property string $prorata_ratio
 * @property string $prorata_amount
 * @property Carbon|null $decided_at
 */
final class SubscriptionSeatEvent extends BaseEnterpriseModel
{
    protected $table = 'subscription_seat_events';

    protected function casts(): array
    {
        return [
            'event_type' => SeatEventType::class,
            'status' => SeatEventStatus::class,
            'delta_quantity' => 'decimal:2',
            'quantity_before' => 'decimal:2',
            'quantity_after' => 'decimal:2',
            'effective_date' => 'date',
            'unit_price' => 'decimal:4',
            'period_start' => 'date',
            'period_end' => 'date',
            'period_days' => 'integer',
            'active_days' => 'integer',
            'prorata_ratio' => 'decimal:6',
            'prorata_amount' => 'decimal:2',
            'decided_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<MspCloudSubscription, $this>
     */
    public function subscription(): BelongsTo
    {
        return $this->belongsTo(MspCloudSubscription::class, 'cloud_subscription_id');
    }
}
