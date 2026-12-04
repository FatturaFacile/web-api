<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Events;

use Illuminate\Broadcasting\InteractsWithSockets;
use Illuminate\Broadcasting\PrivateChannel;
use Illuminate\Contracts\Broadcasting\ShouldBroadcast;
use Illuminate\Foundation\Events\Dispatchable;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * Pushed on the private channel of the company whenever a message changes status (sent, delivered, read, failed, replied, fallback), so the ticks of
 * the bubbles update live.
 */
final class OmnichannelDeliveryStatusUpdatedEvent implements ShouldBroadcast
{
    use Dispatchable, InteractsWithSockets;

    public function __construct(
        public readonly string $tenantId,
        public readonly string $threadId,
        public readonly string $messageId,
        public readonly string $deliveryStatus,
        public readonly ?string $deliveredAt,
        public readonly ?string $readAt,
        public readonly ?string $failureReason,
    ) {}

    public static function for(MessageDeliveryLog $log): self
    {
        return new self(
            (string) $log->tenant_id,
            $log->thread_id,
            $log->id,
            $log->delivery_status->value,
            $log->delivered_at?->toIso8601String(),
            $log->read_at?->toIso8601String(),
            $log->failure_reason,
        );
    }

    public function broadcastOn(): PrivateChannel
    {
        return new PrivateChannel("tenant.{$this->tenantId}.omnichannel");
    }

    public function broadcastAs(): string
    {
        return 'omnichannel.delivery.updated';
    }

    /**
     * @return array<string, mixed>
     */
    public function broadcastWith(): array
    {
        return [
            'thread_id' => $this->threadId,
            'message_id' => $this->messageId,
            'delivery_status' => $this->deliveryStatus,
            'delivered_at' => $this->deliveredAt,
            'read_at' => $this->readAt,
            'failure_reason' => $this->failureReason,
        ];
    }
}
