<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

enum SerialLifecycleStatus: string
{
    case InStock = 'in_stock';
    case Reserved = 'reserved';
    case Shipped = 'shipped';
    case Delivered = 'delivered';
    case Returned = 'returned';
    case Scrapped = 'scrapped';
    case InRepair = 'in_repair';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
