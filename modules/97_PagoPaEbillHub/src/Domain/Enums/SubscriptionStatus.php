<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum SubscriptionStatus: string
{
    case Active = 'active';
    case NotSubscribed = 'not_subscribed';
    case Blocked = 'blocked';
    case PendingConsent = 'pending_consent';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
