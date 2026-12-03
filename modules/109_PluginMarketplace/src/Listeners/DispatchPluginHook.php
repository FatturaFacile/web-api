<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Listeners;

use Modules\PluginMarketplace\Application\Services\PluginHookDispatcher;
use Modules\PluginMarketplace\Events\PluginHookTriggered;
use Throwable;

/**
 * Hands a triggered hook to the dispatcher; anything unexpected is reported and swallowed so the core operation goes on.
 */
final class DispatchPluginHook
{
    public function __construct(private readonly PluginHookDispatcher $dispatcher) {}

    public function handle(PluginHookTriggered $event): void
    {
        try {
            $this->dispatcher->dispatch($event->hook, $event->payload);
        } catch (Throwable $error) {
            report($error);
        }
    }
}
