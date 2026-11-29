<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * Delivery priority filter of a wave rule.
 */
enum DeliveryPriority: string
{
    case All = 'all';
    case Express = 'express';
    case Standard = 'standard';
    case Economy = 'economy';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
