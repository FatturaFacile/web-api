<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use Modules\PluginMarketplace\Application\Commands\ResetPluginCircuitBreakerCommand;
use Modules\PluginMarketplace\Application\Services\PluginCircuitBreaker;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * ResetPluginCircuitBreakerCommand: lets the tenant administrator close a tripped circuit breaker.
 */
final class ResetPluginCircuitBreakerHandler
{
    public function __construct(
        private readonly TenantInstalledPluginRepository $installed,
        private readonly PluginCircuitBreaker $breaker,
    ) {}

    /**
     * @throws PluginDomainException
     */
    public function handle(ResetPluginCircuitBreakerCommand $command): TenantInstalledPlugin
    {
        $installed = $this->installed->find($command->installedId)
            ?? throw PluginDomainException::because('not_installed', [], 404);

        $this->breaker->reset($installed);

        return $installed;
    }
}
