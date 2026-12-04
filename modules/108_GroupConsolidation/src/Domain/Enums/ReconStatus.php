<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Outcome of the reciprocal matching of one intercompany pair.
 */
enum ReconStatus: string
{
    use ListsValues;

    case Matched = 'matched';
    case WithinTolerance = 'within_tolerance';
    case InTransit = 'in_transit';
    case Variance = 'variance';

}
