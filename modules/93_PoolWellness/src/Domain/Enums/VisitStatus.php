<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Status of a service visit.
 */
enum VisitStatus: string
{
    use HasValues;

    case PLANNED = 'PLANNED';
    case COMPLETED = 'COMPLETED';
    case CANCELLED = 'CANCELLED';
}
