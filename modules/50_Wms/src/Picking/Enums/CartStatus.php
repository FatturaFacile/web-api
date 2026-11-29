<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * Availability of a multi-compartment picking cart.
 */
enum CartStatus: string
{
    case Available = 'available';
    case InUse = 'in_use';
    case Maintenance = 'maintenance';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
