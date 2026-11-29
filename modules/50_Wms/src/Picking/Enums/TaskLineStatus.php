<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * State of one routed pick line.
 */
enum TaskLineStatus: string
{
    case Pending = 'pending';
    case Picked = 'picked';
    case ShortPicked = 'short_picked';
    case Skipped = 'skipped';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
