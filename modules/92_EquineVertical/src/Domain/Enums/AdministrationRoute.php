<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Route of administration of a medication.
 */
enum AdministrationRoute: string
{
    use HasValues;

    case INTRA_ARTICULAR = 'INTRA_ARTICULAR';
    case INTRAVENOUS = 'INTRAVENOUS';
    case INTRAMUSCULAR = 'INTRAMUSCULAR';
    case ORAL = 'ORAL';
    case TOPICAL = 'TOPICAL';
}
