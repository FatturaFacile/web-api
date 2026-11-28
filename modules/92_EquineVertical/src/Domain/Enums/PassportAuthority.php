<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Issuer of the equine passport.
 */
enum PassportAuthority: string
{
    use HasValues;

    case FEI = 'FEI';
    case FISE = 'FISE';
    case FSSN = 'FSSN';
    case SWISS_EQUESTRIAN = 'SWISS_EQUESTRIAN';
    case AGATE_TVD = 'AGATE_TVD';
}
