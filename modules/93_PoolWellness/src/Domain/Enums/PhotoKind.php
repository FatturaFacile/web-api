<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Moment a visit photo documents.
 */
enum PhotoKind: string
{
    use HasValues;

    case BEFORE = 'BEFORE';
    case AFTER = 'AFTER';
}
