<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Enums;

/**
 * Kind of loading dock: hydraulic ramp (trucks), van bay, cold storage door, side forklift unloading.
 */
enum DockType: string
{
    case HydraulicRamp = 'hydraulic_ramp';
    case VanBay = 'van_bay';
    case ColdStorage = 'cold_storage';
    case SideForklift = 'side_forklift';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
