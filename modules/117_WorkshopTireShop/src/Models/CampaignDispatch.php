<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\WorkshopTireShop\Domain\Enums\CampaignChannel;
use Modules\WorkshopTireShop\Domain\Enums\CampaignKind;
use Modules\WorkshopTireShop\Domain\Enums\DispatchStatus;

/**
 * One reminder to a customer about a vehicle: unique per vehicle, kind, window and occurrence (the due date or the season start).
 *
 * @property string|null $campaign_run_id
 * @property string $vehicle_id
 * @property string|null $deposit_id
 * @property string|null $customer_id
 * @property CampaignKind $kind
 * @property int $window_days
 * @property string $period
 * @property CampaignChannel|null $channel
 * @property DispatchStatus $status
 * @property CarbonInterface|null $sent_at
 * @property string|null $booking_link
 * @property string|null $error
 */
final class CampaignDispatch extends BaseEnterpriseModel
{
    protected $table = 'wts_campaign_dispatches';

    protected function casts(): array
    {
        return [
            'kind' => CampaignKind::class,
            'channel' => CampaignChannel::class,
            'status' => DispatchStatus::class,
            'window_days' => 'integer',
            'sent_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Vehicle, $this> */
    public function vehicle(): BelongsTo
    {
        return $this->belongsTo(Vehicle::class, 'vehicle_id');
    }
}
