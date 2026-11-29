<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Sex of the horse.
 */
enum Sex: string
{
    use HasValues;

    case STALLION = 'STALLION';
    case MARE = 'MARE';
    case GELDING = 'GELDING';
}
