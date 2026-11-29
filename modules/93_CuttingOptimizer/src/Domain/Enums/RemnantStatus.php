<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Enums;

use Modules\CuttingOptimizer\Domain\Enums\Concerns\HasValues;

enum RemnantStatus: string
{
    use HasValues;

    case AVAILABLE = 'Available';
    case RESERVED = 'Reserved';
    case CONSUMED = 'Consumed';
    case SCRAPPED = 'Scrapped';
}
