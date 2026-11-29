<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * Life cycle of a picking wave.
 */
enum WaveStatus: string
{
    case Draft = 'draft';
    case Released = 'released';
    case InProgress = 'in_progress';
    case PartiallyPicked = 'partially_picked';
    case Picked = 'picked';
    case Packing = 'packing';
    case Completed = 'completed';
    case Cancelled = 'cancelled';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
