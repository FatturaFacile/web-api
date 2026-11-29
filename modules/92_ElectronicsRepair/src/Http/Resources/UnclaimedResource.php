<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\UnclaimedReminder;

/**
 * A device waiting at the counter for its owner, with the days it waits and the reminders already sent.
 *
 * @mixin RepairTicket
 */
final class UnclaimedResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $ladder = array_map('intval', (array) config('erepair.unclaimed_reminder_days'));
        $days = $this->ready_at === null ? 0 : (int) floor($this->ready_at->diffInDays(Carbon::now(), false));

        return [
            'id' => $this->id,
            'ticket_number' => $this->ticket_number,
            'customer_name' => $this->customer_name,
            'customer_phone' => $this->customer_phone,
            'device' => trim(($this->device_brand ?? '').' '.($this->device_model ?? '')),
            'ready_at' => $this->ready_at?->toIso8601String(),
            'days_waiting' => $days,
            'balance_due' => $this->totalDue(),
            'currency' => $this->currency,
            'next_step' => collect($ladder)->first(static fn (int $step): bool => $step > $days),
            'reminders' => $this->reminders->map(static fn (UnclaimedReminder $reminder): array => [
                'days_threshold' => $reminder->days_threshold,
                'channel' => $reminder->channel->value,
                'status' => $reminder->status->value,
                'sent_at' => $reminder->sent_at?->toIso8601String(),
            ])->values()->all(),
        ];
    }
}
