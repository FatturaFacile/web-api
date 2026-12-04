<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\PluginMarketplace\Application\Commands\InstallTenantPluginCommand;
use Modules\PluginMarketplace\Application\Services\PluginLocalizationRegistrar;
use Modules\PluginMarketplace\Application\Services\PluginMigrationRunner;
use Modules\PluginMarketplace\Application\Services\PluginPackageGuard;
use Modules\PluginMarketplace\Application\Services\PluginSettingsService;
use Modules\PluginMarketplace\Domain\Enums\CircuitState;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * InstallTenantPluginCommand: verifies manifest, checksum, signature and core compatibility, checks the consent, validates the initial settings, then in one
 * transaction runs the plugin migrations, registers its localization bundle and stores the installation with the settings encrypted at rest.
 */
final class InstallTenantPluginHandler
{
    public function __construct(
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly TenantInstalledPluginRepository $installed,
        private readonly PluginPackageGuard $guard,
        private readonly PluginSettingsService $settings,
        private readonly PluginMigrationRunner $migrations,
        private readonly PluginLocalizationRegistrar $localization,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @throws PluginDomainException
     */
    public function handle(InstallTenantPluginCommand $command): TenantInstalledPlugin
    {
        $manifest = $this->catalog->findByPluginId($command->pluginId)
            ?? throw PluginDomainException::because('plugin_not_found', ['plugin_id' => $command->pluginId], 404);

        if ($this->installed->findByPluginId($command->pluginId) !== null) {
            throw PluginDomainException::because('already_installed', ['plugin_id' => $command->pluginId], 409);
        }

        $data = $this->guard->assertInstallable($manifest);
        $this->guard->assertConsent($data, $command->acceptedPermissions, $command->acceptedDomains);
        $settings = $this->settings->prepare($manifest, $command->settings);
        $tenantId = (string) $this->tenantContext->getTenantId();

        return DB::transaction(function () use ($manifest, $command, $data, $settings, $tenantId): TenantInstalledPlugin {
            $this->migrations->apply($manifest);
            $this->localization->register($tenantId, $manifest);

            return $this->installed->save(new TenantInstalledPlugin([
                'plugin_id' => $manifest->plugin_id,
                'installed_version' => $manifest->version,
                'encrypted_settings_json' => $settings,
                'is_enabled' => true,
                'circuit_breaker_state' => CircuitState::Closed,
                'consecutive_failures' => 0,
                'installed_by_user_id' => $command->userId,
                'granted_permissions' => $data->permissionValues(),
                'installed_at' => now(),
            ]));
        });
    }
}
