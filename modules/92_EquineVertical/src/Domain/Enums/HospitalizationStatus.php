<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Hospitalization state of a visit.
 */
enum HospitalizationStatus: string
{
    use HasValues;

    case NONE = 'NONE';
    case ADMITTED = 'ADMITTED';
    case DISCHARGED = 'DISCHARGED';
}
