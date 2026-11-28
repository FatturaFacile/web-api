<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum ElementStatus: string
{
    case Operational = 'operational';
    case Fault = 'fault';
    case CurtailedDso = 'curtailed_dso';
    case Maintenance = 'maintenance';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
