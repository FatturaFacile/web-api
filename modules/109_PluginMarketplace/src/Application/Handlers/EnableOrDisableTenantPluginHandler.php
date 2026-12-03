<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use Modules\PluginMarketplace\Application\Commands\EnableOrDisableTenantPluginCommand;
use Modules\PluginMarketplace\Application\Services\PluginCircuitBreaker;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * EnableOrDisableTenantPluginCommand: toggles is_enabled; an explicit re-enable closes a tripped circuit breaker.
 */
final class EnableOrDisableTenantPluginHandler
{
    public function __construct(
        private readonly TenantInstalledPluginRepository $installed,
        private readonly PluginCircuitBreaker $breaker,
    ) {}

    /**
     * @throws PluginDomainException
     */
    public function handle(EnableOrDisableTenantPluginCommand $command): TenantInstalledPlugin
    {
        $installed = $this->installed->find($command->installedId)
            ?? throw PluginDomainException::because('not_installed', [], 404);

        $installed->is_enabled = $command->enabled;
        $this->installed->save($installed);

        if ($command->enabled) {
            $this->breaker->reset($installed);
        }

        return $installed;
    }
}
