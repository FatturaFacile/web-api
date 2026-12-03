<?php

declare(strict_types=1);

namespace Modules\Platform\Services;

use App\Models\User;
use Modules\Platform\Jobs\DispatchNotificationChannelJob;
use Modules\Platform\Models\NotificationDelivery;
use Modules\Platform\Models\NotificationDigestItem;
use Modules\Platform\Models\NotificationEventDefinition;
use Modules\Platform\Notifications\PlatformNotification;

/**
 * Entry point to notify a user: applies their matrix (channel on/off, immediate or digest) and do-not-disturb settings.
 * Mandatory events bypass opt-out. Immediate channels are dispatched (in-app synchronously, external channels via
 * dedicated queued jobs with exponential backoff); digest channels are queued for the digest aggregator.
 */
final class NotificationDispatcher
{
    public function __construct(private readonly NotificationPreferenceService $preferences) {}

    public function send(User $user, string $category, string $title, ?string $body = null, ?string $url = null): void
    {
        $this->dispatchEvent($user, $category, $category, $title, $body, $url);
    }

    /**
     * @param  array<string, mixed>  $variables
     */
    public function dispatchEvent(
        User $user,
        string $eventKey,
        string $category,
        string $title,
        ?string $body = null,
        ?string $url = null,
        array $variables = [],
        string $priority = 'normal',
        bool $isMandatory = false,
        ?string $tenantId = null,
    ): void {
        $definition = NotificationEventDefinition::query()
            ->where('event_key', $eventKey)
            ->where('is_active', true)
            ->first();

        if ($definition !== null) {
            $isMandatory = $isMandatory || $definition->is_mandatory;
            $priority = $definition->priority ?: $priority;
        }

        /** @var list<string> $all */
        $all = config('platform.notification_channels', ['database', 'mail', 'push', 'webhook']);
        if (! in_array('webhook', $all, true)) {
            $all[] = 'webhook';
        }

        $tenantId ??= $user->tenant_id ?? null;

        if ($isMandatory) {
            $enabled = $all;
            $immediate = $all;
        } else {
            $plan = $this->preferences->deliveryFor($user, $category, $all);
            $enabled = $this->preferences->channelsFor($user, $category, $all);
            $immediate = $plan['immediate'];

            $disabled = array_values(array_diff($all, $enabled));
            foreach ($disabled as $skippedChannel) {
                NotificationDelivery::query()->create([
                    'tenant_id' => $tenantId,
                    'user_id' => $user->id,
                    'event_key' => $eventKey,
                    'category' => $category,
                    'channel' => $skippedChannel,
                    'priority' => $priority,
                    'title' => $title,
                    'deep_link' => $url,
                    'status' => NotificationDelivery::SKIPPED_BY_PREFERENCE,
                ]);
            }
        }

        $held = array_values(array_diff($enabled, $immediate));

        // The in-app channel is cheap and silent: it is always delivered at once.
        if (in_array('database', $held, true)) {
            $immediate[] = 'database';
            $held = array_values(array_diff($held, ['database']));
        }

        foreach ($held as $channel) {
            NotificationDigestItem::query()->create([
                'user_id' => $user->id,
                'channel' => $channel,
                'category' => $category,
                'title' => $title,
                'body' => $body,
                'deep_link' => $url,
            ]);
            NotificationDelivery::query()->create([
                'tenant_id' => $tenantId,
                'user_id' => $user->id,
                'event_key' => $eventKey,
                'category' => $category,
                'channel' => $channel,
                'priority' => $priority,
                'title' => $title,
                'deep_link' => $url,
                'status' => NotificationDelivery::QUEUED,
            ]);
        }

        $immediate = array_values(array_unique($immediate));

        if (in_array('database', $immediate, true)) {
            $user->notify(new PlatformNotification($category, $title, $body, $url, ['database']));
        }

        foreach ($immediate as $channel) {
            if ($channel === 'database') {
                continue;
            }

            $delivery = NotificationDelivery::query()->create([
                'tenant_id' => $tenantId,
                'user_id' => $user->id,
                'event_key' => $eventKey,
                'category' => $category,
                'channel' => $channel,
                'priority' => $priority,
                'title' => $title,
                'deep_link' => $url,
                'status' => NotificationDelivery::QUEUED,
                'attempt_count' => 1,
            ]);

            DispatchNotificationChannelJob::dispatch(
                deliveryId: $delivery->id,
                userId: (string) $user->id,
                tenantId: $tenantId !== null ? (string) $tenantId : null,
                eventKey: $eventKey,
                category: $category,
                channel: $channel,
                title: $title,
                body: $body,
                deepLink: $url,
                variables: $variables,
            );
        }
    }
}
