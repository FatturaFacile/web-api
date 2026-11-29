<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Enums;

use Modules\CuttingOptimizer\Domain\Enums\Concerns\HasValues;

enum ExecutionStatus: string
{
    use HasValues;

    case PENDING = 'Pending';
    case IN_PROGRESS = 'InProgress';
    case EXECUTED = 'Executed';
}
