<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Enums;

use Modules\CuttingOptimizer\Domain\Enums\Concerns\HasValues;

enum GrainDirection: string
{
    use HasValues;

    case NONE = 'None';
    case HORIZONTAL = 'Horizontal';
    case VERTICAL = 'Vertical';
}
