<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * State of one sales order inside a picking wave.
 */
enum WaveOrderStatus: string
{
    case Pending = 'pending';
    case Picking = 'picking';
    case Picked = 'picked';
    case Staged = 'staged';
    case Packed = 'packed';
    case ShortPicked = 'short_picked';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
