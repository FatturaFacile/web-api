<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Outcome of one SLA target (first response or resolution).
 */
enum TargetOutcome: string
{
    use HasValues;

    case PENDING = 'pending';
    case MET = 'met';
    case BREACHED = 'breached';
}
