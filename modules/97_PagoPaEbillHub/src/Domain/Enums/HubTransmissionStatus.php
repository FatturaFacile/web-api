<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum HubTransmissionStatus: string
{
    case Queued = 'queued';
    case Submitted = 'submitted';
    case DeliveredToEbanking = 'delivered_to_ebanking';
    case Viewed = 'viewed';
    case ApprovedForPayment = 'approved_for_payment';
    case Paid = 'paid';
    case Rejected = 'rejected';
    case FallbackTriggered = 'fallback_triggered';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
