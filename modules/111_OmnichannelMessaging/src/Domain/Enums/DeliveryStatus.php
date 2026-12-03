<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Enums;

enum DeliveryStatus: string
{
    case Queued = 'queued';
    case Sent = 'sent';
    case Delivered = 'delivered';
    case Read = 'read';
    case Replied = 'replied';
    case Failed = 'failed';
    case FallbackTriggered = 'fallback_triggered';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /**
     * Order of the receipts: a status never moves back (a late "sent" receipt does not undo "delivered"). Failed and fallback sit between
     * sent and delivered because a late delivery receipt still wins over them.
     */
    public function rank(): int
    {
        return match ($this) {
            self::Queued => 0,
            self::Sent => 1,
            self::Failed, self::FallbackTriggered => 2,
            self::Delivered => 3,
            self::Read => 4,
            self::Replied => 5,
        };
    }

    public function isDeliveredOrBeyond(): bool
    {
        return $this->rank() >= self::Delivered->rank();
    }
}
