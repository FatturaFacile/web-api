<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum ReorderTrigger: string
{
    use HasValues;

    case WorkOrder = 'work_order';
    case Threshold = 'threshold';
    case Manual = 'manual';
}
