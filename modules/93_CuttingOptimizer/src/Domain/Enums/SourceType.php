<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Enums;

use Modules\CuttingOptimizer\Domain\Enums\Concerns\HasValues;

enum SourceType: string
{
    use HasValues;

    case STANDALONE = 'Standalone';
    case PRODUCTION_ORDER = 'ProductionOrder';
    case QUOTE = 'Quote';
}
