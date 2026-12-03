<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum MaintenanceType: string
{
    use HasValues;

    case Preventive = 'Preventive';
    case Predictive = 'Predictive';
    case CorrectiveBreakdown = 'CorrectiveBreakdown';
    case SafetyInspection = 'SafetyInspection';
}
