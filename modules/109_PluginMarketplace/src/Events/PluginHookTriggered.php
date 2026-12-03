<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Events;

use Illuminate\Foundation\Events\Dispatchable;
use Modules\PluginMarketplace\Domain\Enums\PluginHook;

/**
 * Raised by a core module after a business event (an invoice issued, a payroll run closed...) to let the installed plugins react. Dispatching it can never
 * fail the caller: the listener runs every plugin in the sandbox.
 */
final readonly class PluginHookTriggered
{
    use Dispatchable;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function __construct(public PluginHook $hook, public array $payload) {}
}
