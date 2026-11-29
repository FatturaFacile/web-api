<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Limb of the horse (left/right, fore/hind).
 */
enum Limb: string
{
    use HasValues;

    case LF = 'LF';
    case RF = 'RF';
    case LH = 'LH';
    case RH = 'RH';
}
