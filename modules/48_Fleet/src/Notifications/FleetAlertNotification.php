<?php

declare(strict_types=1);

namespace Modules\Fleet\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * A fleet alert stored as a database notification: a compliance deadline at 60, 30 or 7 days (or overdue), or a lease mileage cap
 * that is projected to be exceeded or already is. It carries the translation key of the message (`FLEET_FISCAL.ALERT_*`, seeded in
 * it, de, fr and en) and the figures, so every client renders it in the locale of the reader.
 */
final class FleetAlertNotification extends Notification
{
    use Queueable;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function __construct(public readonly string $activity, public readonly array $payload) {}

    /**
     * @return list<string>
     */
    public function via(object $notifiable): array
    {
        return ['database'];
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(object $notifiable): array
    {
        return ['activity' => $this->activity, ...$this->payload];
    }
}
