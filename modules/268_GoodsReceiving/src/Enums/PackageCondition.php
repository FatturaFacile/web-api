<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Enums;

/**
 * Visible condition of the packages at the dock.
 */
enum PackageCondition: string
{
    case Intact = 'intact';
    case Damaged = 'damaged';
    case PartiallyDamaged = 'partially_damaged';
    case Wet = 'wet';
    case Tampered = 'tampered';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
