<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Enums;

use Modules\EquineVertical\Domain\Enums\Concerns\HasValues;

/**
 * Transmission state of the veterinary medication record (REV in Italy, OMedV / Agate in Switzerland).
 */
enum RevStatus: string
{
    use HasValues;

    case NOT_REQUIRED = 'NOT_REQUIRED';
    case PENDING = 'PENDING';
    case TRANSMITTED = 'TRANSMITTED';
    case FAILED = 'FAILED';
}
