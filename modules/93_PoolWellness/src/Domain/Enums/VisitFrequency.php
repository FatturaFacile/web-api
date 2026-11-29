<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Frequency of the maintenance visits of a contract.
 */
enum VisitFrequency: string
{
    use HasValues;

    case WEEKLY = 'WEEKLY';
    case BIWEEKLY = 'BIWEEKLY';
}
