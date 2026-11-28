<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum CleaningMethod: string
{
    case RoWaterRotatingBrushes = 'ro_water_rotating_brushes';
    case AutonomousRobot = 'autonomous_robot';
    case ManualOsmosis = 'manual_osmosis';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
