<?php

declare(strict_types=1);

namespace Modules\Platform\Jobs;

use App\Models\User;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Str;
use Modules\Platform\Models\NotificationDelivery;
use Modules\Platform\Services\EmailTemplateRenderer;
use Modules\Platform\Services\MobilePushService;
use Modules\Platform\Services\WebhookDispatcherService;

/**
 * Queued channel delivery job with exponential backoff retries and full delivery-log audit trail.
 */
final class DispatchNotificationChannelJob implements ShouldQueue
{
    use Dispatchable;
    use InteractsWithQueue;
    use Queueable;
    use SerializesModels;

    public int $tries = 4;

    /**
     * @param  array<string, mixed>  $variables
     */
    public function __construct(
        public readonly string $deliveryId,
        public readonly string $userId,
        public readonly ?string $tenantId,
        public readonly string $eventKey,
        public readonly string $category,
        public readonly string $channel,
        public readonly string $title,
        public readonly ?string $body = null,
        public readonly ?string $deepLink = null,
        public readonly array $variables = [],
    ) {
        $this->onQueue('notifications');
    }

    /**
     * @return list<int>
     */
    public function backoff(): array
    {
        return [10, 60, 300];
    }

    public function handle(
        EmailTemplateRenderer $emailRenderer,
        MobilePushService $pushService,
        WebhookDispatcherService $webhookService,
    ): void {
        $delivery = NotificationDelivery::query()->find($this->deliveryId);
        $user = User::query()->find($this->userId);

        if ($delivery === null || $user === null) {
            return;
        }

        $attempts = $this->attempts();
        if ($attempts > 1) {
            $delivery->forceFill([
                'status' => NotificationDelivery::RETRYING,
                'attempt_count' => $attempts,
            ])->save();
        }

        $providerId = null;

        if ($this->channel === 'mail' || $this->channel === 'email') {
            $locale = $user->locale ?? app()->getLocale();
            $rendered = $emailRenderer->render(
                $this->eventKey,
                $locale,
                $this->tenantId,
                array_merge($this->variables, [
                    'title' => $this->title,
                    'message' => $this->body ?? $this->title,
                    'deep_link' => $this->deepLink ?? '',
                    'user_name' => $user->name ?? $user->email,
                ])
            );

            Mail::html($rendered['html'], function ($message) use ($user, $rendered): void {
                $message->to($user->email)->subject($rendered['subject']);
                if ($rendered['sender_email'] !== null && $rendered['sender_email'] !== '') {
                    $message->from($rendered['sender_email'], $rendered['sender_name'] ?? 'FatturaFacile');
                }
            });

            $providerId = 'mail_'.Str::uuid()->toString();
        } elseif ($this->channel === 'push') {
            $result = $pushService->sendToUser($user, $this->title, $this->body, $this->deepLink, [
                'event_key' => $this->eventKey,
                'category' => $this->category,
            ]);
            $providerId = $result['provider_id'];
        } elseif ($this->channel === 'webhook') {
            $result = $webhookService->dispatch($this->tenantId, $this->userId, $this->eventKey, [
                'category' => $this->category,
                'title' => $this->title,
                'body' => $this->body,
                'deep_link' => $this->deepLink,
                'variables' => $this->variables,
            ]);

            if ($result['failed'] > 0 && $result['dispatched'] === 0) {
                throw new \RuntimeException($result['error'] ?? 'Webhook delivery failed');
            }
            $providerId = 'wh_'.Str::uuid()->toString();
        }

        $delivery->forceFill([
            'status' => NotificationDelivery::DELIVERED,
            'provider_id' => $providerId,
            'attempt_count' => $attempts,
            'sent_at' => $delivery->sent_at ?? now(),
            'delivered_at' => now(),
            'error' => null,
        ])->save();
    }

    public function failed(\Throwable $exception): void
    {
        NotificationDelivery::query()->where('id', $this->deliveryId)->update([
            'status' => NotificationDelivery::FAILED,
            'attempt_count' => $this->attempts(),
            'error' => mb_substr($exception->getMessage(), 0, 2000),
            'failed_at' => now(),
        ]);
    }
}
