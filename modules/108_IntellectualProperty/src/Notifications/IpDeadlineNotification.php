<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Notifications;

use Illuminate\Bus\Queueable;
use Illuminate\Notifications\Notification;

/**
 * A statutory deadline alert (annuity or renewal due in 90 / 60 / 30 days) stored as a database notification.
 */
final class IpDeadlineNotification extends Notification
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
        return ['activity' => 'intellectual_property.'.$this->activity, ...$this->payload];
    }
}
