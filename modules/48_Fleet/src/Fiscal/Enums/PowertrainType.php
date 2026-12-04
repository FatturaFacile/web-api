<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Enums;

/**
 * Powertrain of a company vehicle: the Italian fringe benefit of the assignments from 2025 depends on it (BEV 10%, PHEV 20%, ICE and mild hybrid 50%).
 */
enum PowertrainType: string
{
    case BatteryElectric = 'bev';
    case PlugInHybrid = 'phev';
    case Ice = 'ice';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
