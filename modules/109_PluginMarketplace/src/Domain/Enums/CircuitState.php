<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Enums;

/**
 * State of the circuit breaker of an installed plugin: CLOSED runs, OPEN is skipped, HALF_OPEN lets one probe through after the cool-down.
 */
enum CircuitState: string
{
    case Closed = 'CLOSED';
    case Open = 'OPEN';
    case HalfOpen = 'HALF_OPEN';
}
