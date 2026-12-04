<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum WorkOrderPriority: string
{
    use HasValues;

    case Low = 'low';
    case Normal = 'normal';
    case High = 'high';
    case Emergency = 'emergency';
}
