<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * Where the weight of a parcel comes from.
 */
enum WeightSource: string
{
    case Scale = 'scale';
    case Manual = 'manual';
    case Theoretical = 'theoretical';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
