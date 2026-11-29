<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Enums;

use Modules\CuttingOptimizer\Domain\Enums\Concerns\HasValues;

enum StockKind: string
{
    use HasValues;

    case LINEAR = 'LINEAR';
    case SHEET = 'SHEET';
}
