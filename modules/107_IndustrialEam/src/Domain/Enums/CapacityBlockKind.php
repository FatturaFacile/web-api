<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum CapacityBlockKind: string
{
    use HasValues;

    case PlannedMaintenance = 'planned_maintenance';
    case Breakdown = 'breakdown';
}
