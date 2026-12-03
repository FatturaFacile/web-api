<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum AssetStatus: string
{
    use HasValues;

    case Operational = 'operational';
    case UnderMaintenance = 'under_maintenance';
    case BreakdownStopped = 'breakdown_stopped';
    case Decommissioned = 'decommissioned';
}
