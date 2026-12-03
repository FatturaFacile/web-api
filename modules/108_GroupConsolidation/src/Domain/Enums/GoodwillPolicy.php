<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Subsequent measurement of the first consolidation difference.
 */
enum GoodwillPolicy: string
{
    use ListsValues;

    case Amortize = 'amortize';
    case ImpairmentOnly = 'impairment_only';

}
