<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Final suitability assessment of a pre-purchase examination.
 */
enum PpeSuitability: string
{
    use HasValues;

    case SUITABLE = 'SUITABLE';
    case SUITABLE_WITH_RESERVATIONS = 'SUITABLE_WITH_RESERVATIONS';
    case NOT_SUITABLE = 'NOT_SUITABLE';
}
