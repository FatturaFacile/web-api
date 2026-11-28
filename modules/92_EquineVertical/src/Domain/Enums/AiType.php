<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Type of artificial insemination.
 */
enum AiType: string
{
    use HasValues;

    case FRESH = 'FRESH';
    case COOLED = 'COOLED';
    case FROZEN = 'FROZEN';
}
