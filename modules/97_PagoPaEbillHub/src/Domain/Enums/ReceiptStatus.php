<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum ReceiptStatus: string
{
    case Pending = 'pending';
    case Matched = 'matched';
    case Discrepancy = 'discrepancy';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
