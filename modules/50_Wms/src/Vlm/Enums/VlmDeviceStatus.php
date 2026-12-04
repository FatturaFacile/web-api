<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Enums;

/**
 * What the last contact with the lift gateway said.
 */
enum VlmDeviceStatus: string
{
    case Offline = 'offline';
    case Idle = 'idle';
    case Busy = 'busy';
    case Error = 'error';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
