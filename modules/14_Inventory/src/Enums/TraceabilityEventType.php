<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

enum TraceabilityEventType: string
{
    case Inbound = 'inbound';
    case Internal = 'internal';
    case Transformation = 'transformation';
    case Outbound = 'outbound';
    case Return = 'return';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
