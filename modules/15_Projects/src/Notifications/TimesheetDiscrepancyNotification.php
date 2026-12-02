<?php

declare(strict_types=1);

namespace Modules\Projects\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * The hours of a week logged on projects differ from the clocked attendance (Mod 080 against Mod 072). Stored as a
 * database notification that carries the translation key of the message (`PROJECT_TIMESHEETS.DISCREPANCY_ALERT`,
 * seeded in every locale) and the figures, so every client renders it in the locale of the reader.
 */
final class TimesheetDiscrepancyNotification extends Notification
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
