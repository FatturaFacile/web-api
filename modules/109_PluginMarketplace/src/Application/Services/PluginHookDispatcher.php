<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Modules\PluginMarketplace\Domain\Contracts\PluginHookHandler;
use Modules\PluginMarketplace\Domain\Enums\PluginHook;
use Modules\PluginMarketplace\Domain\Exceptions\PluginSandboxViolation;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;

/**
 * Delivers a core event to the plugins of the active company that subscribed to its hook. Every delivery goes through the sandbox, so a plugin that throws,
 * hangs or misbehaves is audited and eventually cut off while the core operation that raised the event is untouched.
 */
final class PluginHookDispatcher
{
    public function __construct(
        private readonly TenantInstalledPluginRepository $installed,
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly PluginSandboxExecutor $executor,
    ) {}

    /**
     * @param  array<string, mixed>  $payload
     * @return list<PluginExecutionResult>
     */
    public function dispatch(PluginHook $hook, array $payload): array
    {
        $results = [];

        foreach ($this->installed->enabled() as $installed) {
            $manifest = $this->catalog->findByPluginId($installed->plugin_id);

            if ($manifest === null) {
                continue;
            }

            foreach ((array) ($manifest->entry_points_json['hooks'] ?? []) as $declared) {
                if (! is_array($declared) || ($declared['event'] ?? null) !== $hook->value || ! is_string($declared['handler'] ?? null)) {
                    continue;
                }

                $results[] = $this->executor->execute(
                    $installed,
                    $manifest,
                    $declared['handler'],
                    $hook->value,
                    static function (object $handler, PluginRuntime $runtime) use ($hook, $payload): null {
                        if (! $handler instanceof PluginHookHandler) {
                            throw PluginSandboxViolation::because('contract_not_implemented', 'The handler does not implement '.PluginHookHandler::class.'.');
                        }

                        $handler->handle($runtime, $hook->value, $payload);

                        return null;
                    },
                );
            }
        }

        return $results;
    }
}
