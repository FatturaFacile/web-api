<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Enums;

/**
 * Life cycle of a request to a lift: queued here, dispatched to the gateway, in progress at the bay, then closed.
 */
enum VlmRequestStatus: string
{
    case Queued = 'queued';
    case Dispatched = 'dispatched';
    case InProgress = 'in_progress';
    case Completed = 'completed';
    case Failed = 'failed';
    case Cancelled = 'cancelled';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function isTerminal(): bool
    {
        return in_array($this, [self::Completed, self::Failed, self::Cancelled], true);
    }

    /**
     * Statuses a request can still leave.
     *
     * @return list<string>
     */
    public static function open(): array
    {
        return [self::Queued->value, self::Dispatched->value, self::InProgress->value];
    }
}
