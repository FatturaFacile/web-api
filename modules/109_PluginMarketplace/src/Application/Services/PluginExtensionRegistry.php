<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Closure;
use Modules\PluginMarketplace\Domain\Enums\PluginExtensionPoint;
use Modules\PluginMarketplace\Domain\Exceptions\PluginSandboxViolation;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;

/**
 * Resolves the plugins that implement a typed extension point for the active company (enabled, circuit not open) and calls them through the sandbox. The
 * core asks the registry, never a plugin class: a plugin of another company is invisible because the installed plugins are tenant scoped.
 */
final class PluginExtensionRegistry
{
    public function __construct(
        private readonly TenantInstalledPluginRepository $installed,
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly PluginCircuitBreaker $breaker,
        private readonly PluginSandboxExecutor $executor,
    ) {}

    /**
     * @return list<ResolvedExtension>
     */
    public function resolve(PluginExtensionPoint $point): array
    {
        $resolved = [];

        foreach ($this->installed->enabled() as $installed) {
            if (! $this->breaker->isAvailable($installed)) {
                continue;
            }

            $manifest = $this->catalog->findByPluginId($installed->plugin_id);

            if ($manifest === null) {
                continue;
            }

            foreach ((array) ($manifest->entry_points_json['extension_points'] ?? []) as $declared) {
                if (is_array($declared) && ($declared['point'] ?? null) === $point->value && is_string($declared['handler'] ?? null)) {
                    $resolved[] = new ResolvedExtension($point, $declared['handler'], $installed, $manifest);
                }
            }
        }

        return $resolved;
    }

    /**
     * Calls every plugin of the extension point through the sandbox. The handler is checked against the contract of the point before it is called.
     *
     * @param  Closure(object, PluginRuntime): mixed  $call
     * @return list<PluginExecutionResult>
     */
    public function invokeAll(PluginExtensionPoint $point, Closure $call, ?string $operation = null): array
    {
        $results = [];

        foreach ($this->resolve($point) as $extension) {
            $results[] = $this->executor->execute(
                $extension->installed,
                $extension->manifest,
                $extension->handlerKey,
                $operation ?? 'extension.'.$point->value,
                static function (object $handler, PluginRuntime $runtime) use ($point, $call): mixed {
                    $contract = $point->contract();

                    if (! $handler instanceof $contract) {
                        throw PluginSandboxViolation::because('contract_not_implemented', 'The handler does not implement '.$contract.'.');
                    }

                    return $call($handler, $runtime);
                },
                $point->value,
            );
        }

        return $results;
    }
}
