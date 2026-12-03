<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Carbon\CarbonInterface;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Events\OmnichannelDeliveryStatusUpdatedEvent;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * Applies a delivery receipt to a message: statuses only move forward (a late "sent" never undoes "read"), the matching timestamps are stamped and the
 * change is broadcast to the open inboxes.
 */
final class DeliveryStatusUpdater
{
    public function apply(MessageDeliveryLog $log, DeliveryStatus $status, ?CarbonInterface $at = null, ?string $failureReason = null): bool
    {
        $current = $log->delivery_status;

        if ($status === $current || $status->rank() < $current->rank()) {
            return false;
        }

        $at ??= now();
        $attributes = ['delivery_status' => $status->value];

        if ($status === DeliveryStatus::Failed || $status === DeliveryStatus::FallbackTriggered) {
            $attributes['failure_reason'] = $failureReason === null ? $log->failure_reason : mb_substr($failureReason, 0, 1000);
        } else {
            $attributes['failure_reason'] = null;
        }

        match ($status) {
            DeliveryStatus::Sent => $attributes['sent_at'] = $log->sent_at ?? $at,
            DeliveryStatus::Delivered => $attributes += ['sent_at' => $log->sent_at ?? $at, 'delivered_at' => $log->delivered_at ?? $at],
            DeliveryStatus::Read => $attributes += ['sent_at' => $log->sent_at ?? $at, 'delivered_at' => $log->delivered_at ?? $at, 'read_at' => $log->read_at ?? $at],
            DeliveryStatus::Replied => $attributes += ['replied_at' => $log->replied_at ?? $at],
            default => null,
        };

        $log->forceFill($attributes)->save();

        event(OmnichannelDeliveryStatusUpdatedEvent::for($log));

        return true;
    }
}
