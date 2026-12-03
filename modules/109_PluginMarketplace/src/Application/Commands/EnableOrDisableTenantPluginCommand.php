<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Commands;

/**
 * Turn an installed plugin on or off; turning it on explicitly also resets its circuit breaker.
 */
final readonly class EnableOrDisableTenantPluginCommand
{
    public function __construct(public string $installedId, public bool $enabled) {}
}
