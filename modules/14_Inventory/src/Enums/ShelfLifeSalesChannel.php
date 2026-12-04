<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

enum ShelfLifeSalesChannel: string
{
    case Gdo = 'GDO';
    case Pharma = 'PHARMA';
    case Horeca = 'HORECA';
    case B2b = 'B2B';
    case Retail = 'RETAIL';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
