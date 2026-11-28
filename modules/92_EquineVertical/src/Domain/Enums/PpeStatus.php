<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * State of a pre-purchase examination.
 */
enum PpeStatus: string
{
    use HasValues;

    case DRAFT = 'DRAFT';
    case COMPLETED = 'COMPLETED';
}
