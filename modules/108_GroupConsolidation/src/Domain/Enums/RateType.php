<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Exchange rate of the translation, as units of the presentation currency for one unit of the functional currency.
 */
enum RateType: string
{
    use ListsValues;

    case Closing = 'closing';
    case Average = 'average';
    case Historical = 'historical';
    case Opening = 'opening';

}
