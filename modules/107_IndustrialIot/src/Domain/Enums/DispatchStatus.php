<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Enums;

use Modules\IndustrialIot\Domain\Enums\Concerns\HasValues;

/**
 * Life of a downlink command: queued in the outbox, acknowledged by the machine or failed.
 */
enum DispatchStatus: string
{
    use HasValues;

    case QUEUED = 'QUEUED';
    case ACKNOWLEDGED = 'ACKNOWLEDGED';
    case FAILED = 'FAILED';
}
