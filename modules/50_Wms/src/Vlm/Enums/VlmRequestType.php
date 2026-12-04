<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Enums;

/**
 * What the lift is asked to do with a tray: bring it to the bay for a pick, for a put-away, or for a count.
 */
enum VlmRequestType: string
{
    case Pick = 'pick';
    case PutAway = 'put_away';
    case Inventory = 'inventory';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
