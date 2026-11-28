<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Regulatory channel of the medication record.
 */
enum RevChannel: string
{
    use HasValues;

    case REV = 'REV';
    case OMEDV = 'OMEDV';
}
