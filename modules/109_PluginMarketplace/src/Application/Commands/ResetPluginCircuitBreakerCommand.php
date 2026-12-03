<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Commands;

/**
 * Close the circuit breaker of an installed plugin by hand.
 */
final readonly class ResetPluginCircuitBreakerCommand
{
    public function __construct(public string $installedId) {}
}
