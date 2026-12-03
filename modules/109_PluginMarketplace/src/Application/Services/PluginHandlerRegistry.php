<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Closure;
use Modules\PluginMarketplace\Domain\Exceptions\PluginSandboxViolation;

/**
 * Code side of a plugin: a manifest names handlers by key, the PHP side binds each key to a class or factory (from a service provider). A manifest can never
 * make the application instantiate an arbitrary class: only bound handlers resolve, and an unbound key is a failure of that plugin alone.
 */
final class PluginHandlerRegistry
{
    /** @var array<string, class-string|Closure(): object> */
    private array $handlers = [];

    /**
     * @param  class-string|Closure(): object  $handler
     */
    public function register(string $pluginId, string $handlerKey, string|Closure $handler): void
    {
        $this->handlers[$this->key($pluginId, $handlerKey)] = $handler;
    }

    public function has(string $pluginId, string $handlerKey): bool
    {
        return isset($this->handlers[$this->key($pluginId, $handlerKey)]);
    }

    public function forget(string $pluginId, ?string $handlerKey = null): void
    {
        if ($handlerKey !== null) {
            unset($this->handlers[$this->key($pluginId, $handlerKey)]);

            return;
        }

        foreach (array_keys($this->handlers) as $key) {
            if (str_starts_with($key, $pluginId.'#')) {
                unset($this->handlers[$key]);
            }
        }
    }

    /**
     * @throws PluginSandboxViolation handler_unbound
     */
    public function resolve(string $pluginId, string $handlerKey): object
    {
        $handler = $this->handlers[$this->key($pluginId, $handlerKey)] ?? null;

        if ($handler === null) {
            throw PluginSandboxViolation::because('handler_unbound', 'No handler "'.$handlerKey.'" is registered for the plugin '.$pluginId.'.');
        }

        return $handler instanceof Closure ? $handler() : app()->make($handler);
    }

    private function key(string $pluginId, string $handlerKey): string
    {
        return $pluginId.'#'.$handlerKey;
    }
}
