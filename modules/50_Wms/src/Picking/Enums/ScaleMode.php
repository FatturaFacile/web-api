<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * How a packing station learns the weight of a parcel.
 */
enum ScaleMode: string
{
    case Manual = 'manual';
    case SerialBridge = 'serial_bridge';
    case NetworkTcp = 'network_tcp';
    case Theoretical = 'theoretical';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
