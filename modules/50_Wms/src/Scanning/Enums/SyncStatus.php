<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Enums;

/**
 * State of an event a device sent from its offline queue.
 */
enum SyncStatus: string
{
    case Processed = 'processed';
    case Conflict = 'conflict';
    case Resolved = 'resolved';
    case Discarded = 'discarded';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
