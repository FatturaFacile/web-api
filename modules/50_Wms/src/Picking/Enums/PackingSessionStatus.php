<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * State of the packing session of one order.
 */
enum PackingSessionStatus: string
{
    case Open = 'open';
    case Weighing = 'weighing';
    case Closed = 'closed';
    case Cancelled = 'cancelled';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
