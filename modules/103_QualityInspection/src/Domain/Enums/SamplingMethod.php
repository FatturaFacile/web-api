<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * How many units of a lot are inspected: every unit, one every N, or an ISO 2859-1 AQL single sampling plan.
 */
enum SamplingMethod: string
{
    use HasValues;

    case EVERY_UNIT = 'every_unit';
    case PERIODIC_EVERY_N = 'periodic_every_n';
    case ISO2859_AQL = 'iso2859_aql';
}
