<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Events;

use Illuminate\Broadcasting\InteractsWithSockets;
use Illuminate\Broadcasting\PrivateChannel;
use Illuminate\Contracts\Broadcasting\ShouldBroadcast;
use Illuminate\Foundation\Events\Dispatchable;
use Modules\OmnichannelMessaging\Http\Resources\MessageResource;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * Pushed on the private channel of the company when a customer writes or taps a button, so the inbox shows the message and the unread counter without
 * reloading.
 */
final class OmnichannelMessageReceivedEvent implements ShouldBroadcast
{
    use Dispatchable, InteractsWithSockets;

    /**
     * @param  array<string, mixed>  $message  the MessageResource of the new message
     */
    public function __construct(public readonly string $tenantId, public readonly string $threadId, public readonly array $message, public readonly int $unreadCount) {}

    public static function for(MessageDeliveryLog $log, int $unreadCount): self
    {
        return new self((string) $log->tenant_id, $log->thread_id, MessageResource::make($log)->resolve(), $unreadCount);
    }

    public function broadcastOn(): PrivateChannel
    {
        return new PrivateChannel("tenant.{$this->tenantId}.omnichannel");
    }

    public function broadcastAs(): string
    {
        return 'omnichannel.message.received';
    }

    /**
     * @return array<string, mixed>
     */
    public function broadcastWith(): array
    {
        return ['thread_id' => $this->threadId, 'message' => $this->message, 'unread_count' => $this->unreadCount];
    }
}
