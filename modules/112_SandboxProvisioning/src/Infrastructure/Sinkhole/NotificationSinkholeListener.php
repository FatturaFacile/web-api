<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Infrastructure\Sinkhole;

use App\Contracts\Sandbox\SandboxGuard;
use Illuminate\Notifications\Events\NotificationSending;

/**
 * Cancels the notifications that would leave the platform (mail, SMS, chat, push) while a sandbox tenant is active. The in-app channels (database, broadcast)
 * stay, they never leave the application.
 */
final class NotificationSinkholeListener
{
    private const array INTERNAL_CHANNELS = ['database', 'broadcast'];

    private const array SMS_CHANNELS = ['vonage', 'nexmo', 'twilio', 'sms'];

    public function __construct(private readonly SandboxGuard $guard) {}

    public function handle(NotificationSending $event): ?bool
    {
        if (in_array($event->channel, self::INTERNAL_CHANNELS, true) || ! $this->guard->isActive()) {
            return null;
        }

        $destination = null;

        if (method_exists($event->notifiable, 'routeNotificationFor')) {
            $route = $event->notifiable->routeNotificationFor($event->channel, $event->notification);
            $destination = is_scalar($route) ? (string) $route : null;
        }

        $this->guard->capture(
            in_array($event->channel, self::SMS_CHANNELS, true) ? 'sms' : 'notification',
            $destination,
            class_basename($event->notification),
            ['channel' => $event->channel, 'notification' => $event->notification::class],
        );

        return false;
    }
}
