<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Kind of service visit.
 */
enum VisitType: string
{
    use HasValues;

    case OPENING = 'OPENING';
    case WEEKLY = 'WEEKLY';
    case BIWEEKLY = 'BIWEEKLY';
    case WINTERIZING = 'WINTERIZING';
    case SHOCK = 'SHOCK';
    case EXTRA = 'EXTRA';
}
