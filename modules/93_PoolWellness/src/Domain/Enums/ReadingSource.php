<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Where the water readings come from.
 */
enum ReadingSource: string
{
    use HasValues;

    case MANUAL = 'MANUAL';
    case PHOTOMETER = 'PHOTOMETER';
    case TELEMETRY = 'TELEMETRY';
}
