<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum WorkOrderPriority: string
{
    use HasValues;

    case Low = 'Low';
    case Medium = 'Medium';
    case High = 'High';
    case CriticalLineStop = 'CriticalLineStop';
}
