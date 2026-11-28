<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;
use Modules\ElectronicsRepair\Domain\Enums\ReminderStatus;

/**
 * One reminder of the unclaimed-device ladder sent on one channel (15 / 30 / 60 / 90 / 180 days).
 *
 * @property string $ticket_id
 * @property int $days_threshold
 * @property NotifyChannel $channel
 * @property ReminderStatus $status
 * @property Carbon|null $sent_at
 * @property string|null $error
 */
final class UnclaimedReminder extends BaseEnterpriseModel
{
    protected $table = 'erepair_unclaimed_reminders';

    protected function casts(): array
    {
        return [
            'days_threshold' => 'integer',
            'channel' => NotifyChannel::class,
            'status' => ReminderStatus::class,
            'sent_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<RepairTicket, $this>
     */
    public function ticket(): BelongsTo
    {
        return $this->belongsTo(RepairTicket::class, 'ticket_id');
    }
}
