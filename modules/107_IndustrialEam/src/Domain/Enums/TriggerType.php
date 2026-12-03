<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum TriggerType: string
{
    use HasValues;

    case CalendarDays = 'CalendarDays';
    case RunningHoursInterval = 'RunningHoursInterval';
    case ProductionStrokesInterval = 'ProductionStrokesInterval';
    case IotThreshold = 'IoTThreshold_Mod163';
}
