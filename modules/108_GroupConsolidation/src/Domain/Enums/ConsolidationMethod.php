<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * How a subsidiary enters the group statements.
 */
enum ConsolidationMethod: string
{
    use ListsValues;

    case Full = 'full_100';
    case Proportional = 'proportional';
    case EquityMethod = 'equity_method';

}
