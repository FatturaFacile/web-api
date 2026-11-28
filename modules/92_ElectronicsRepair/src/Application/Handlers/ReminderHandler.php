<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Application\Services\CustomerNotifier;
use Modules\ElectronicsRepair\Domain\Enums\NotifyChannel;
use Modules\ElectronicsRepair\Domain\Enums\ReminderStatus;
use Modules\ElectronicsRepair\Domain\Enums\TicketStatus;
use Modules\ElectronicsRepair\Domain\Services\UnclaimedReminderPolicy;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\UnclaimedReminder;

/**
 * The unclaimed-device ladder: devices that stay ready for pickup get a reminder after 15, 30, 60, 90 and 180 days, on the channel of the
 * customer and by e-mail when an address is known. Only the latest step reached is sent (a device found at day 100 gets the 90 day notice,
 * not five at once). The last step announces the disposal (RAEE) and the recovery of the storage cost. Idempotent per ticket, step and channel.
 */
final class ReminderHandler
{
    public function __construct(private readonly CustomerNotifier $notifier) {}

    /**
     * @return array{sent: int, failed: int}
     */
    public function processDue(?Carbon $now = null): array
    {
        $now ??= Carbon::now();
        $policy = new UnclaimedReminderPolicy(array_map('intval', (array) config('erepair.unclaimed_reminder_days')));
        $sent = 0;
        $failed = 0;

        $tickets = RepairTicket::query()->where('status', TicketStatus::READY_FOR_PICKUP->value)->whereNotNull('ready_at')->get();

        foreach ($tickets as $ticket) {
            $steps = $policy->reachedSteps($ticket->ready_at, $now);
            $step = $steps === [] ? null : max($steps);

            if ($step === null) {
                continue;
            }

            foreach ($this->channels($ticket) as $channel) {
                $reminder = UnclaimedReminder::query()->firstOrNew(['ticket_id' => $ticket->id, 'days_threshold' => $step, 'channel' => $channel->value]);

                if ($reminder->exists && $reminder->status === ReminderStatus::SENT) {
                    continue;
                }

                $ok = $this->notifier->send($ticket, $policy->isFinalStep($step) ? 'unclaimed_final' : 'unclaimed', [
                    'days' => $step,
                    'balance' => $ticket->totalDue(),
                    'currency' => $ticket->currency,
                    'hours' => (string) config('erepair.store_hours'),
                ], $channel);
                $reminder->forceFill([
                    'status' => ($ok ? ReminderStatus::SENT : ReminderStatus::FAILED)->value,
                    'sent_at' => $ok ? $now : null,
                    'error' => $ok ? null : 'delivery_failed',
                ])->save();
                $ok ? $sent++ : $failed++;
            }
        }

        return ['sent' => $sent, 'failed' => $failed];
    }

    /**
     * @return list<NotifyChannel>
     */
    private function channels(RepairTicket $ticket): array
    {
        $channels = [$ticket->notify_channel];

        if ($ticket->notify_channel !== NotifyChannel::EMAIL && $ticket->customer_email !== null && $ticket->customer_email !== '') {
            $channels[] = NotifyChannel::EMAIL;
        }

        return $channels;
    }
}
