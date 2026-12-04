<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Enums;

/**
 * Direction of the goods at the dock.
 */
enum DockDirection: string
{
    case Inbound = 'inbound';
    case Outbound = 'outbound';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
