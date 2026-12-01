<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Enums;

/**
 * UBL 2.1 documents of the NSO ordering cycle.
 */
enum NsoDocumentKind: string
{
    case Order = 'order';
    case OrderResponse = 'order_response';
    case OrderChange = 'order_change';
    case OrderCancellation = 'order_cancellation';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
