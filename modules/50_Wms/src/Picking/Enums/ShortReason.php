<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * Why a pick line was closed with less than requested.
 */
enum ShortReason: string
{
    case OutOfStock = 'out_of_stock';
    case Damaged = 'damaged';
    case MissingLocation = 'missing_location';
    case Other = 'other';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
