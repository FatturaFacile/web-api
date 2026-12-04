<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Enums;

/**
 * Level an incoming quality-control protocol applies to.
 */
enum QcScope: string
{
    case Item = 'item';
    case ItemCategory = 'item_category';
    case Supplier = 'supplier';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
