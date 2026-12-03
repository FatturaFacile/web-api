<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

/**
 * Handler of a plugin for the event hooks it subscribed to.
 */
interface PluginHookHandler
{
    /**
     * @param  array<string, mixed>  $payload
     */
    public function handle(PluginRuntimeContext $context, string $hook, array $payload): void;
}
