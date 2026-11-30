<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Run state of the SLA timers of a ticket.
 */
enum SlaPhase: string
{
    use HasValues;

    case RUNNING = 'running';
    case PAUSED = 'paused';
    case COMPLETED = 'completed';
}
