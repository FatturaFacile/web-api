<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Enums;

enum LinkedEntityType: string
{
    case Invoice = 'invoice';
    case Quote = 'quote';
    case Appointment = 'appointment';
    case SupportTicket = 'support_ticket';
    case SalesOrder = 'sales_order';
    case Contact = 'contact';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
