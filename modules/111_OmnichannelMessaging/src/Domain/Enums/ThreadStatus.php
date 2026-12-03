<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Enums;

enum ThreadStatus: string
{
    case Open = 'open';
    case PendingCustomer = 'pending_customer';
    case Resolved = 'resolved';
    case Archived = 'archived';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
