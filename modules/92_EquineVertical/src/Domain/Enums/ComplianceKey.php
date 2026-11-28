<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Health and compliance deadline tracked on a dossier.
 */
enum ComplianceKey: string
{
    use HasValues;

    case FEI_FLU = 'FEI_FLU';
    case EHV = 'EHV';
    case COGGINS = 'COGGINS';
    case DEWORMING = 'DEWORMING';
    case DENTISTRY = 'DENTISTRY';
    case FARRIER = 'FARRIER';
}
